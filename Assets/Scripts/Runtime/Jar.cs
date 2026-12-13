using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 장독. 방의 귀신을 모두 물리치기 전에는 부적이 튕겨 나가고,
    /// 방을 정리한 뒤에는 부적으로 깨서 안에 든 엽전을 털 수 있다.
    /// (Jar 프리팹: SpriteRenderer + CircleCollider2D + Solid + Jar)
    /// </summary>
    public class Jar : MonoBehaviour
    {
        [Tooltip("깨면 나오는 엽전 최소 개수 (1개 = 1냥)")]
        public int minCoins = 1;
        [Tooltip("깨면 나오는 엽전 최대 개수")]
        public int maxCoins = 5;
        [Tooltip("깨질 때 튀는 조각 색")]
        public Color shardColor = new Color(0.55f, 0.32f, 0.18f);

        Room room;
        SpriteRenderer sr;
        Color baseColor;
        float wobble;

        void Start()
        {
            room = GetComponentInParent<Room>();
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) baseColor = sr.color;
        }

        bool Breakable => room == null || room.cleared;

        void Update()
        {
            if (sr == null) return;
            // 깰 수 있게 되면 은은하게 금빛으로 반짝인다
            if (Breakable)
            {
                float glint = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f + transform.position.x);
                sr.color = Color.Lerp(baseColor, new Color(1f, 0.88f, 0.5f), glint * 0.45f);
            }
            if (wobble > 0)
            {
                wobble -= Time.deltaTime;
                transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(wobble * 60f) * 8f * wobble / 0.25f);
            }
        }

        /// <summary>플레이어의 부적에 맞았을 때.</summary>
        public void Hit()
        {
            if (!Breakable)
            {
                wobble = 0.25f; // 아직은 꿈쩍도 안 한다
                return;
            }
            Break();
        }

        void Break()
        {
            Fx.Burst(transform.position, shardColor, 14, 0.25f, 5f);
            Fx.Shake(0.08f);
            int n = Random.Range(minCoins, maxCoins + 1);
            for (int i = 0; i < n; i++) CoinPickup.Create(transform.position, transform.parent);
            Destroy(gameObject);
        }
    }
}
