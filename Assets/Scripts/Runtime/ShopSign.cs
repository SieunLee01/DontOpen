using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 떠돌이 상인의 보따리. 보스방 보상이 하나뿐일 때 함께 나타난다.
    /// 올라서면 상점을 고른 것 — 공짜 보물은 사라지고, 엽전으로 살 수 있는 물건이 진열된다.
    /// (ShopSign 프리팹: SpriteRenderer + 트리거 CircleCollider2D + ShopSign)
    /// </summary>
    public class ShopSign : MonoBehaviour
    {
        [Tooltip("진열되는 물건 수")]
        public int itemCount = 3;
        [Tooltip("물건 하나 가격 (냥)")]
        public int price = 15;
        [Tooltip("물건 사이 간격 (칸)")]
        public float spacing = 3f;
        [Tooltip("진열대 줄의 위치 (방 가운데 기준, 칸)")]
        public float rowY = -2.5f;
        [Tooltip("보따리 위에 뜨는 글자")]
        public string label = "상점";

        /// <summary>상점을 골랐을 때 알림 (공짜 보물을 없애는 데 사용).</summary>
        public System.Action onChosen;
        float armedAt;

        public static ShopSign Create(Vector2 pos, Transform parent)
        {
            return Instantiate(GameAssets.Current.shopSign, pos, Quaternion.identity, parent);
        }

        void Start()
        {
            armedAt = Time.time + 0.5f;
            if (!string.IsNullOrEmpty(label)) Spawn.Label(transform, label, new Vector2(0, 0.75f), new Color(1f, 0.85f, 0.4f), 0.4f);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (Time.time < armedAt || other.GetComponent<Player>() == null) return;
            Open();
        }

        bool opened;

        void Open()
        {
            if (opened) return;
            opened = true;
            var room = GetComponentInParent<Room>();
            Vector2 center = room != null ? room.Center : (Vector2)transform.position;
            for (int i = 0; i < itemCount; i++)
            {
                float x = (i - (itemCount - 1) / 2f) * spacing;
                var pos = center + new Vector2(x, rowY);
                ItemPickup.Create(Items.Draw(), pos, transform.parent, price);
                Fx.Burst(pos, new Color(1f, 0.85f, 0.4f), 10, 0.25f);
            }
            GameManager.I.Hud.Banner("떠돌이 상인", $"물건 하나에 {price}냥 · 진열대에 올라서면 산다");
            Fx.Burst(transform.position, new Color(0.4f, 0.5f, 1f), 16, 0.3f, 5f);
            onChosen?.Invoke();
            Destroy(gameObject);
        }
    }
}
