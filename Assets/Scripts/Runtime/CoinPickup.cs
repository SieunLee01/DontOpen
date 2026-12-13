using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 엽전. 항아리에서 튀어나와 바닥에 흩어지고, 가까이 가면 플레이어에게 빨려 들어온다.
    /// (CoinPickup 프리팹: SpriteRenderer + 트리거 CircleCollider2D + CoinPickup)
    /// </summary>
    public class CoinPickup : MonoBehaviour
    {
        [Tooltip("엽전 하나의 값 (냥)")]
        public int value = 1;
        [Tooltip("이 거리 안에 들어오면 플레이어에게 끌려온다")]
        public float magnetRange = 2.2f;

        Vector2 velocity;
        float age;

        public static CoinPickup Create(Vector2 pos, Transform parent)
        {
            var c = Instantiate(GameAssets.Current.coinPickup, pos, Quaternion.identity, parent);
            c.velocity = Random.insideUnitCircle.normalized * Random.Range(2.5f, 4.5f);
            return c;
        }

        void Update()
        {
            age += Time.deltaTime;
            // 튀어나와서 미끄러지다 멈춤
            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity = Vector2.Lerp(velocity, Vector2.zero, 1f - Mathf.Exp(-6f * Time.deltaTime));

            var p = GameManager.I.Player;
            if (p == null || age < 0.4f) return;
            Vector2 to = p.transform.position - transform.position;
            if (to.magnitude < magnetRange)
                transform.position += (Vector3)(to.normalized * Mathf.Lerp(9f, 3f, to.magnitude / magnetRange) * Time.deltaTime);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (age < 0.4f) return;
            var p = other.GetComponent<Player>();
            if (p == null) return;
            p.AddCoins(value);
            Fx.Burst(transform.position, new Color(1f, 0.85f, 0.3f), 5, 0.15f);
            Destroy(gameObject);
        }
    }
}
