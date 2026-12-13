using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    /// <summary>
    /// 도깨비 대장 (보스). 돌진 → 원형 탄막 → 돌진 → 나선 탄막/도깨비불 소환을 반복한다.
    /// 체력 절반 이하에서 더 빠르고 탄이 많아진다. 붉은 빛은 프리팹 자식 Light2D.
    /// </summary>
    public class DokkaebiBoss : Enemy
    {
        enum S { Idle, Windup, Charge, Burst, Spiral, Summon }
        S state;
        int step, burstCount;
        Vector2 chargeDir;
        float spiralAngle;
        bool Enraged => hp < maxHp * 0.5f;
        Light2D glow;
        float glowBase;

        /// <summary>스테이지 보너스 (1스테이지 0, 2스테이지 1, 3스테이지 2): 탄이 늘고 쉬는 시간이 줄어든다.</summary>
        int tier;

        protected override void Start()
        {
            tier = Mathf.Max(0, GameManager.I.Stage - 1);
            timer = 1.2f;
            glow = GetComponentInChildren<Light2D>();
            if (glow != null) glowBase = glow.intensity;
        }

        protected override void Tick(float dt)
        {
            timer -= dt;
            float speedMul = Enraged ? 1.35f : 1f;
            switch (state)
            {
                case S.Idle:
                    rb.linearVelocity = ToPlayer.normalized * 1.2f * speedMul;
                    if (timer <= 0) NextPattern();
                    break;
                case S.Windup:
                    rb.linearVelocity = Random.insideUnitCircle * 2f;
                    if (timer <= 0) { state = S.Charge; timer = 0.7f; chargeDir = ToPlayer.normalized; Fx.Shake(0.2f); }
                    break;
                case S.Charge:
                    rb.linearVelocity = chargeDir * 10f * speedMul;
                    if (timer <= 0) ToIdle(0.8f);
                    break;
                case S.Burst:
                    rb.linearVelocity = Vector2.zero;
                    if (timer <= 0)
                    {
                        Ring((Enraged ? 16 : 12) + tier * 2, 4.5f + tier * 0.4f, burstCount * 15f);
                        burstCount++;
                        timer = 0.45f;
                        if (burstCount >= 3 + tier) ToIdle(1f);
                    }
                    break;
                case S.Spiral:
                    rb.linearVelocity = Vector2.zero;
                    if (timer <= 0)
                    {
                        spiralAngle += 23f;
                        Ring((Enraged ? 3 : 2) + (tier >= 2 ? 1 : 0), 5f, spiralAngle);
                        timer = 0.09f;
                        if (--burstCount <= 0) ToIdle(1f);
                    }
                    break;
                case S.Summon:
                    rb.linearVelocity = Vector2.zero;
                    if (timer <= 0)
                    {
                        if (room.AliveCount < 5)
                            for (int i = 0; i < 2; i++)
                                room.AddEnemy(EnemyKind.Wisp, rb.position + Random.insideUnitCircle.normalized * 2f);
                        ToIdle(1f);
                    }
                    break;
            }
            if (glow != null) glow.intensity = Enraged ? glowBase * 1.3f + Mathf.Sin(Time.time * 10f) * 0.3f : glowBase;
        }

        void NextPattern()
        {
            step++;
            switch (step % 4)
            {
                case 0: state = S.Windup; timer = 0.6f; break;
                case 1: state = S.Burst; timer = 0.3f; burstCount = 0; break;
                case 2: state = S.Windup; timer = 0.5f; break;
                case 3: state = Random.value < 0.5f ? S.Spiral : S.Summon; timer = 0.4f; burstCount = 30; break;
            }
        }

        void ToIdle(float t) { state = S.Idle; timer = (Enraged ? 0.6f : 1f) * (1f - tier * 0.12f) * t; }

        public override void Hit(float dmg, Vector2 dir)
        {
            base.Hit(dmg, dir * 0.2f);
            GameManager.I.Hud.SetBoss(this);
        }

        protected override void Die()
        {
            Fx.Burst(transform.position, new Color(1f, 0.4f, 0.2f), 40, 0.5f, 8f);
            Fx.Shake(0.8f);
            GameManager.I.Hud.SetBoss(null);
            room.OnBossDefeated(transform.position);
            base.Die();
        }

        protected override void Update()
        {
            base.Update();
            if (spawnTimer <= 0 && GameManager.I.Hud != null) GameManager.I.Hud.SetBoss(this);
        }
    }
}
