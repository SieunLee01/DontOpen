using UnityEngine;

namespace DontOpen
{
    /// <summary>혼불: 닿으면 체력 1 회복. 체력이 가득이면 그대로 남는다.</summary>
    public class HealPickup : MonoBehaviour
    {
        public int amount = 1;

        public static void Create(Vector2 pos, Transform parent)
        {
            Instantiate(GameAssets.Current.healPickup, pos, Quaternion.identity, parent);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponent<Player>();
            if (p == null || p.hp >= p.maxHp) return;
            p.Heal(amount);
            Fx.Burst(transform.position, new Color(1f, 0.6f, 0.25f), 10, 0.25f);
            Destroy(gameObject);
        }
    }
}
