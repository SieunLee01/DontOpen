using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    /// <summary>
    /// 아이템 받침대. 프리팹 구조: 받침대(루트, 트리거) → Icon(떠 있는 아이템 그림) → Glow(빛).
    /// 아이콘 그림과 빛 색은 어떤 아이템인지에 따라 게임 중에 바뀐다.
    /// </summary>
    public class ItemPickup : MonoBehaviour
    {
        public SpriteRenderer icon;
        public Light2D glow;
        [HideInInspector] public ItemDef item;
        /// <summary>0 이면 공짜, 0보다 크면 상점 물건 (엽전으로 구매).</summary>
        [HideInInspector] public int price;
        /// <summary>집어 갔을 때 알림 (보상 중 하나를 고르면 나머지를 없애는 데 사용).</summary>
        public System.Action<ItemPickup> onTaken;

        static readonly Color PriceOk = new Color(1f, 0.85f, 0.4f);
        static readonly Color PriceLow = new Color(0.75f, 0.45f, 0.4f);

        TextMesh priceLabel;
        float armedAt, nagAt;

        public static ItemPickup Create(ItemDef item, Vector2 pos, Transform parent, int price = 0)
        {
            var p = Instantiate(GameAssets.Current.itemPickup, pos, Quaternion.identity, parent);
            p.item = item;
            p.price = price;
            if (p.icon != null) p.icon.sprite = item.Icon;
            if (p.glow != null) p.glow.color = item.color;
            if (price > 0) p.priceLabel = Spawn.Label(p.transform, $"{price}냥", new Vector2(0, -0.6f), PriceOk);
            p.armedAt = Time.time + 0.5f; // 생기자마자 발밑에서 집히지 않게
            return p;
        }

        void Update()
        {
            if (priceLabel == null) return;
            var player = GameManager.I.Player;
            priceLabel.color = player != null && player.coins >= price ? PriceOk : PriceLow;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (Time.time < armedAt) return;
            var player = other.GetComponent<Player>();
            if (player == null || item == null) return;
            if (price > 0)
            {
                if (player.coins < price)
                {
                    if (Time.time >= nagAt) GameManager.I.Hud.Banner("엽전이 모자라다", $"{item.name} · {price}냥 (가진 돈 {player.coins}냥)");
                    nagAt = Time.time + 2f;
                    return;
                }
                player.AddCoins(-price);
            }
            player.GiveItem(item);
            Fx.Burst(transform.position, item.color, 16, 0.3f, 6f);
            var cb = onTaken;
            item = null;
            Destroy(gameObject);
            cb?.Invoke(this);
        }
    }
}
