using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    public enum EnemyKind { Wisp, Mulgwisin, Cheonyeo, Dalgyal, Boss }

    public abstract class Enemy : MonoBehaviour
    {
        public float maxHp, hp;
        public Room room;
        protected Rigidbody2D rb;
        protected SpriteRenderer sr;
        protected float spawnTimer = 0.7f, flash, timer;
        protected Color tint = Color.white;
        protected Player P => GameManager.I.Player;
        protected Vector2 ToPlayer => P != null ? ((Vector2)P.transform.position - rb.position) : Vector2.zero;
        protected bool Active => spawnTimer <= 0 && GameManager.I.State == GameState.Playing;

        public static Enemy Create(EnemyKind kind, Vector2 pos, Room room)
        {
            Sprite s; float scale, hp, radius;
            System.Type type;
            switch (kind)
            {
                case EnemyKind.Wisp: s = Art.Wisp; scale = 0.8f; hp = 6; radius = 0.35f; type = typeof(Wisp); break;
                case EnemyKind.Mulgwisin: s = Art.Mulgwisin; scale = 1.0f; hp = 11; radius = 0.4f; type = typeof(Mulgwisin); break;
                case EnemyKind.Cheonyeo: s = Art.Cheonyeo; scale = 1.1f; hp = 9; radius = 0.35f; type = typeof(Cheonyeo); break;
                case EnemyKind.Dalgyal: s = Art.Dalgyal; scale = 0.9f; hp = 13; radius = 0.4f; type = typeof(Dalgyal); break;
                default: s = Art.Dokkaebi; scale = 2.6f; hp = 160; radius = 0.42f; type = typeof(DokkaebiBoss); break;
            }
            var go = Spawn.Sprite(kind.ToString(), s, pos, room.transform, 9, scale);
            var e = (Enemy)go.AddComponent(type);
            e.room = room;
            e.maxHp = e.hp = hp;
            e.rb = Spawn.Body(go, 4f);
            e.rb.mass = kind == EnemyKind.Boss ? 20f : 1f;
            e.sr = go.GetComponent<SpriteRenderer>();
            var c = go.AddComponent<CircleCollider2D>();
            c.radius = radius;
            e.Setup();
            return e;
        }

        protected virtual void Setup() { }

        protected virtual void Update()
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
                var c = tint; c.a = 1f - spawnTimer / 0.7f; sr.color = c;
                return;
            }
            flash -= Time.deltaTime;
            sr.color = flash > 0 ? new Color(1f, 0.45f, 0.45f, tint.a) : tint;
        }

        void FixedUpdate()
        {
            if (!Active) { rb.linearVelocity = Vector2.zero; return; }
            Tick(Time.fixedDeltaTime);
        }

        protected abstract void Tick(float dt);

        public virtual void Hit(float dmg, Vector2 dir)
        {
            if (spawnTimer > 0) return;
            hp -= dmg;
            flash = 0.08f;
            rb.AddForce(dir * 3f * rb.mass, ForceMode2D.Impulse);
            if (hp <= 0) Die();
        }

        /// <summary>즉시 처치 (디버그용). 등장 연출 중이어도 바로 죽는다.</summary>
        public void ForceKill() { if (this != null && hp > 0) { hp = 0; Die(); } }

        protected virtual void Die()
        {
            Fx.Burst(transform.position, new Color(0.7f, 0.8f, 1f), 14, 0.3f, 5f);
            Fx.Shake(0.12f);
            room.OnEnemyDied(this);
            Destroy(gameObject);
        }

        void OnCollisionStay2D(Collision2D c)
        {
            if (!Active) return;
            var p = c.collider.GetComponent<Player>();
            if (p != null) p.TakeDamage(1);
        }

        protected void Shoot(Vector2 dir, float speed = 5f, float life = 3f)
        {
            Spawn.Shot(Team.Enemy, rb.position + dir.normalized * 0.5f, dir.normalized * speed, 1, life, GameManager.I.RunRoot, 0.4f);
        }

        protected void Ring(int count, float speed, float offsetDeg = 0)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (offsetDeg + 360f * i / count) * Mathf.Deg2Rad;
                Shoot(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), speed, 4f);
            }
        }
    }

    /// <summary>도깨비불: drifts toward the player in a wobbling line.</summary>
    public class Wisp : Enemy
    {
        float phase;
        protected override void Setup()
        {
            phase = Random.value * 10f;
            Spawn.Light(transform, new Color(0.3f, 0.6f, 1f), 2.2f, 1f);
        }

        protected override void Tick(float dt)
        {
            phase += dt;
            Vector2 d = ToPlayer.normalized;
            Vector2 side = new Vector2(-d.y, d.x) * Mathf.Sin(phase * 4f) * 0.8f;
            rb.linearVelocity = (d + side) * 2.3f;
        }
    }

    /// <summary>물귀신: creeps slowly, shudders, then lunges.</summary>
    public class Mulgwisin : Enemy
    {
        enum S { Creep, Windup, Dash }
        S state;
        Vector2 dashDir;

        protected override void Setup() { timer = Random.Range(1.5f, 3f); }

        protected override void Tick(float dt)
        {
            timer -= dt;
            switch (state)
            {
                case S.Creep:
                    rb.linearVelocity = ToPlayer.normalized * 1.3f;
                    if (timer <= 0) { state = S.Windup; timer = 0.5f; }
                    break;
                case S.Windup:
                    rb.linearVelocity = Random.insideUnitCircle * 1.5f; // shudder telegraph
                    if (timer <= 0) { state = S.Dash; timer = 0.35f; dashDir = ToPlayer.normalized; }
                    break;
                case S.Dash:
                    rb.linearVelocity = dashDir * 9f;
                    if (timer <= 0) { state = S.Creep; timer = Random.Range(2f, 3.2f); }
                    break;
            }
        }
    }

    /// <summary>처녀귀신: fades out, reappears somewhere else, fires a fan of curses.</summary>
    public class Cheonyeo : Enemy
    {
        enum S { Idle, Fade, Appear }
        S state;
        Vector2 drift;

        protected override void Setup() { timer = Random.Range(1.5f, 2.5f); drift = Random.insideUnitCircle; }

        protected override void Tick(float dt)
        {
            timer -= dt;
            switch (state)
            {
                case S.Idle:
                    rb.linearVelocity = drift * 0.6f;
                    tint.a = 1f;
                    if (timer <= 0) { state = S.Fade; timer = 0.5f; }
                    break;
                case S.Fade:
                    rb.linearVelocity = Vector2.zero;
                    tint.a = Mathf.Clamp01(timer / 0.5f) * 0.8f + 0.2f;
                    if (timer <= 0)
                    {
                        rb.position = room.RandomPointFar(P.transform.position, 3.5f);
                        state = S.Appear; timer = 0.5f;
                    }
                    break;
                case S.Appear:
                    tint.a = 1f - Mathf.Clamp01(timer / 0.5f) * 0.8f;
                    if (timer <= 0)
                    {
                        Vector2 d = ToPlayer.normalized;
                        for (int i = -1; i <= 1; i++) Shoot(Quaternion.Euler(0, 0, i * 18f) * d, 4.5f);
                        state = S.Idle; timer = Random.Range(2f, 3f); drift = Random.insideUnitCircle;
                    }
                    break;
            }
        }
    }

    /// <summary>달걀귀신: bounces around the room like a screensaver. No face. No mercy.</summary>
    public class Dalgyal : Enemy
    {
        Vector2 dir;
        protected override void Setup()
        {
            dir = new Vector2(Random.value < 0.5f ? -1 : 1, Random.value < 0.5f ? -1 : 1).normalized;
            rb.linearDamping = 0;
            var mat = new PhysicsMaterial2D { bounciness = 1f, friction = 0f };
            GetComponent<CircleCollider2D>().sharedMaterial = mat;
        }

        protected override void Tick(float dt)
        {
            rb.linearVelocity = dir * 3.6f;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            var n = c.GetContact(0).normal;
            dir = Vector2.Reflect(dir, n).normalized;
        }
    }

    /// <summary>도깨비 대장 – the floor boss. Charges, fires rings, summons wisps. Angrier below half HP.</summary>
    public class DokkaebiBoss : Enemy
    {
        enum S { Idle, Windup, Charge, Burst, Spiral, Summon }
        S state;
        int step, burstCount;
        Vector2 chargeDir;
        float spiralAngle;
        bool Enraged => hp < maxHp * 0.5f;
        Light2D glow;

        protected override void Setup()
        {
            timer = 1.2f;
            glow = Spawn.Light(transform, new Color(1f, 0.3f, 0.2f), 4f, 0.9f);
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
                        Ring(Enraged ? 16 : 12, 4.5f, burstCount * 15f);
                        burstCount++;
                        timer = 0.45f;
                        if (burstCount >= 3) ToIdle(1f);
                    }
                    break;
                case S.Spiral:
                    rb.linearVelocity = Vector2.zero;
                    if (timer <= 0)
                    {
                        spiralAngle += 23f;
                        Ring(Enraged ? 3 : 2, 5f, spiralAngle);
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
            if (glow != null) glow.intensity = Enraged ? 1.2f + Mathf.Sin(Time.time * 10f) * 0.3f : 0.9f;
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

        void ToIdle(float t) { state = S.Idle; timer = (Enraged ? 0.6f : 1f) * t; }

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
