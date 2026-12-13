using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    /// <summary>
    /// 아이템 받침대. 프리팹 구조: 받침대(루트, 트리거) → Icon(떠 있는 아이템 그림) → Glow(빛).
    /// 아이콘 그림과 빛 색은 어떤 아이템인지에 따라 게임 중에 바뀐다.
    /// 올라서면 아이템 이름이 뜨고, ENTER / SPACE 를 눌러야 획득(상점 물건이면 구매)한다.
    /// </summary>
    public class ItemPickup : Interactable
    {
        public SpriteRenderer icon;
        public Light2D glow;
        [HideInInspector] public ItemDef item;
        /// <summary>0 이면 공짜, 0보다 크면 상점 물건 (엽전으로 구매).</summary>
        [HideInInspector] public int price;
        /// <summary>집어 갔을 때 알림 (보상 중 하나를 고르면 나머지를 없애는 데 사용).</summary>
        public System.Action<ItemPickup> onTaken;
        /// <summary>안내 창에 덧붙일 말 (예: "하나만 가져갈 수 있다").</summary>
        [HideInInspector] public string note;

        static readonly Color PriceOk = new Color(1f, 0.85f, 0.4f);
        static readonly Color PriceLow = new Color(0.75f, 0.45f, 0.4f);

        TextMesh priceLabel;

        public static ItemPickup Create(ItemDef item, Vector2 pos, Transform parent, int price = 0)
        {
            var p = Instantiate(GameAssets.Current.itemPickup, pos, Quaternion.identity, parent);
            p.item = item;
            p.price = price;
            if (p.icon != null) p.icon.sprite = item.Icon;
            if (p.glow != null) p.glow.color = item.color;
            if (price > 0) p.priceLabel = Spawn.Label(p.transform, $"{price}냥", new Vector2(0, -0.6f), PriceOk);
            return p;
        }

        void Update()
        {
            if (priceLabel == null) return;
            var player = GameManager.I.Player;
            priceLabel.color = player != null && player.coins >= price ? PriceOk : PriceLow;
        }

        // ---------- 안내 창 ----------

        public override string PromptTitle => item != null ? item.name : "";
        public override string PromptDesc => item == null ? "" : string.IsNullOrEmpty(note) ? item.desc : $"{item.desc}   ·   {note}";
        public override Sprite PromptIcon => item != null ? item.Icon : null;

        public override bool CanUse(Player p) => item != null && (price <= 0 || p.coins >= price);

        public override string PromptAction(Player p)
        {
            if (price <= 0) return "ENTER · SPACE  획득하기";
            return p.coins >= price
                ? $"ENTER · SPACE  {price}냥에 구매하기   (가진 돈 {p.coins}냥)"
                : $"엽전이 모자라다   ({price}냥 · 가진 돈 {p.coins}냥)";
        }

        public override void Use(Player player)
        {
            if (item == null) return;
            if (price > 0)
            {
                if (player.coins < price)
                {
                    Fx.Shake(0.05f);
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
