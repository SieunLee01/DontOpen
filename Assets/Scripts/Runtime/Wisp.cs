using UnityEngine;

namespace DontOpen
{
    /// <summary>도깨비불: 흔들리며 플레이어를 쫓아온다.</summary>
    public class Wisp : Enemy
    {
        float phase;

        protected override void Start() { phase = Random.value * 10f; }

        protected override void Tick(float dt)
        {
            phase += dt;
            Vector2 d = ToPlayer.normalized;
            Vector2 side = new Vector2(-d.y, d.x) * Mathf.Sin(phase * 4f) * 0.8f;
            rb.linearVelocity = (d + side) * 2.3f;
        }
    }
}
