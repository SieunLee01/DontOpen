using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 어둑시니: 바라볼수록 커진다는 어둠 귀신을 뒤집어, "내버려 둘수록" 커지게 했다.
    ///  - 부적에 맞지 않는 동안 점점 커지고 빨라진다.
    ///  - 부적에 맞을 때마다 줄어든다. 계속 쏘아 붙여서 작게 만들자.
    /// </summary>
    public class Eodukssini : Enemy
    {
        [Tooltip("시작 크기 배율")]
        public float startSize = 1f;
        [Tooltip("최대 크기 배율")]
        public float maxSize = 2.4f;
        [Tooltip("최소 크기 배율")]
        public float minSize = 0.7f;
        [Tooltip("맞지 않을 때 1초에 커지는 양")]
        public float growPerSecond = 0.12f;
        [Tooltip("부적 한 번에 줄어드는 양")]
        public float shrinkPerHit = 0.1f;
        [Tooltip("마지막으로 맞은 뒤 다시 커지기 시작할 때까지 (초)")]
        public float regrowDelay = 0.8f;
        [Tooltip("크기 1일 때 이동 속도 (커질수록 빨라짐)")]
        public float baseSpeed = 1f;

        float size, sinceHit, baseMass;
        Vector3 baseScale;

        protected override void Awake()
        {
            base.Awake();
            baseScale = transform.localScale;
            baseMass = rb.mass;
        }

        protected override void Start()
        {
            size = startSize;
            sinceHit = regrowDelay;
            Apply();
        }

        protected override void Tick(float dt)
        {
            rb.linearVelocity = ToPlayer.normalized * baseSpeed * size;
        }

        protected override void Update()
        {
            base.Update();
            if (!Active) return;
            sinceHit += Time.deltaTime;
            if (sinceHit >= regrowDelay && size < maxSize)
            {
                size = Mathf.Min(maxSize, size + growPerSecond * Time.deltaTime);
                Apply();
            }
        }

        public override void Hit(float dmg, Vector2 dir)
        {
            base.Hit(dmg, dir);
            if (hp <= 0) return;
            sinceHit = 0;
            size = Mathf.Max(minSize, size - shrinkPerHit);
            Apply();
        }

        void Apply()
        {
            // 일렁이는 느낌을 조금 섞어서 크기 적용
            float wobble = 1f + Mathf.Sin(Time.time * 5f) * 0.03f;
            transform.localScale = baseScale * size * wobble;
            rb.mass = baseMass * size * size;
        }
    }
}
