using UnityEngine;

namespace DontOpen
{
    /// <summary>처녀귀신: 사라졌다가 다른 곳에 나타나 부채꼴로 저주 탄을 쏜다.</summary>
    public class Cheonyeo : Enemy
    {
        enum S { Idle, Fade, Appear }
        S state;
        Vector2 drift;

        protected override void Start() { timer = Random.Range(1.5f, 2.5f); drift = Random.insideUnitCircle; }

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
}
