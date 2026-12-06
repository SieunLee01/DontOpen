using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 달걀귀신: 얼굴 없는 알. 벽에 부딪힐 때마다 튕기며 대각선으로 움직인다.
    /// 프리팹의 콜라이더에 Bouncy 물리 재질(Assets/Prefabs/Bouncy)이 붙어 있다.
    /// </summary>
    public class Dalgyal : Enemy
    {
        Vector2 dir;

        protected override void Start()
        {
            dir = new Vector2(Random.value < 0.5f ? -1 : 1, Random.value < 0.5f ? -1 : 1).normalized;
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
}
