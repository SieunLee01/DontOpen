using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 야광귀: 설날 밤 신발을 훔쳐 가는 귀신. 여기서는 도적의 엽전을 노린다.
    ///  - 몰래 다가와 닿으면 가진 엽전의 일부를 훔친다 (엽전이 없으면 그냥 혼불 피해).
    ///  - 훔친 뒤에는 빨라져서 도망치고, 머리 위에 남은 시간이 뜬다.
    ///  - 시간 안에 잡으면 훔친 엽전 + 보너스를 떨어뜨리고, 놓치면 엽전과 함께 사라진다.
    /// </summary>
    public class Yagwanggwi : Enemy
    {
        [Tooltip("닿으면 훔쳐 가는 비율 (가진 엽전 기준, 최소 1냥)")]
        [Range(0f, 1f)] public float stealRatio = 0.3f;
        [Tooltip("훔친 뒤 사라지기까지의 시간 (초)")]
        public float escapeTime = 8f;
        [Tooltip("잡았을 때 훔친 엽전에 더해 주는 보너스 (냥)")]
        public int bonusCoins = 2;
        public float sneakSpeed = 3f;
        public float fleeSpeed = 4.3f;

        int stolen;
        float escapeLeft;
        TextMesh timerLabel;
        Vector2 wander;

        bool Fleeing => stolen > 0;

        protected override void Start()
        {
            timer = 0;
        }

        protected override void Tick(float dt)
        {
            timer -= dt;
            if (timer <= 0) { wander = Random.insideUnitCircle * 0.6f; timer = 0.4f; }

            if (!Fleeing)
            {
                // 살금살금, 갈지자로 다가온다
                rb.linearVelocity = (ToPlayer.normalized + wander).normalized * sneakSpeed;
                return;
            }

            // 플레이어 반대쪽으로 도망치되 벽에서는 비켜 간다
            Vector2 away = -ToPlayer.normalized;
            Vector2 local = rb.position - room.Center;
            Vector2 push = Vector2.zero;
            if (local.x > Room.HalfX - 1.5f) push.x -= 1;
            if (local.x < -Room.HalfX + 1.5f) push.x += 1;
            if (local.y > Room.HalfY - 1.5f) push.y -= 1;
            if (local.y < -Room.HalfY + 1.5f) push.y += 1;
            if (push != Vector2.zero) away += push * 1.4f + Vector2.Perpendicular(away) * 0.8f;
            rb.linearVelocity = (away.normalized + wander * 0.5f).normalized * fleeSpeed;
        }

        protected override void Update()
        {
            base.Update();
            if (!Fleeing || hp <= 0 || GameManager.I.State != GameState.Playing) return;

            escapeLeft -= Time.deltaTime;
            if (timerLabel != null)
                Spawn.SetLabel(timerLabel, Mathf.CeilToInt(Mathf.Max(0, escapeLeft)).ToString(),
                    escapeLeft > 3f ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 0.35f, 0.3f));
            if (escapeLeft <= 0)
            {
                GameManager.I.Hud.Banner("야광귀가 사라졌다…", $"엽전 {stolen}냥을 들고 달아났다");
                Vanish(new Color(0.5f, 0.4f, 1f));
            }
        }

        protected override void OnTouchPlayer(Player p)
        {
            if (Fleeing) return;            // 이미 훔쳤으면 더는 건드리지 않는다
            if (p.coins <= 0) { p.TakeDamage(1); return; }

            stolen = Mathf.Max(1, Mathf.RoundToInt(p.coins * stealRatio));
            stolen = Mathf.Min(stolen, p.coins);
            p.AddCoins(-stolen);
            escapeLeft = escapeTime;
            Fx.Burst(transform.position, new Color(1f, 0.85f, 0.3f), 12, 0.2f, 5f);
            timerLabel = Spawn.Label(transform, Mathf.CeilToInt(escapeTime).ToString(), new Vector2(0, 0.85f), new Color(1f, 0.85f, 0.4f), 0.45f);
            GameManager.I.Hud.Banner($"야광귀가 엽전 {stolen}냥을 훔쳤다!", $"{escapeTime:0}초 안에 잡아라");
        }

        protected override void Die()
        {
            if (stolen > 0)
            {
                int n = stolen + bonusCoins;
                stolen = 0;
                for (int i = 0; i < n; i++) CoinPickup.Create(transform.position, room.transform);
                GameManager.I.Hud.Banner("엽전을 되찾았다!", $"덤으로 {bonusCoins}냥까지");
            }
            base.Die();
        }
    }
}
