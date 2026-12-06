using UnityEngine;

namespace DontOpen
{
    /// <summary>물귀신: 천천히 다가오다가 몸을 떨고(예고) 돌진한다.</summary>
    public class Mulgwisin : Enemy
    {
        enum S { Creep, Windup, Dash }
        S state;
        Vector2 dashDir;

        protected override void Start() { timer = Random.Range(1.5f, 3f); }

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
                    rb.linearVelocity = Random.insideUnitCircle * 1.5f; // 몸 떨기 = 돌진 예고
                    if (timer <= 0) { state = S.Dash; timer = 0.35f; dashDir = ToPlayer.normalized; }
                    break;
                case S.Dash:
                    rb.linearVelocity = dashDir * 9f;
                    if (timer <= 0) { state = S.Creep; timer = Random.Range(2f, 3.2f); }
                    break;
            }
        }
    }
}
