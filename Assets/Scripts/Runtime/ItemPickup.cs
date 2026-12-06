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

        public static ItemPickup Create(ItemDef item, Vector2 pos, Transform parent)
        {
            var p = Instantiate(GameAssets.Current.itemPickup, pos, Quaternion.identity, parent);
            p.item = item;
            if (p.icon != null) p.icon.sprite = item.Icon;
            if (p.glow != null) p.glow.color = item.color;
            return p;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<Player>();
            if (player == null || item == null) return;
            player.GiveItem(item);
            Fx.Burst(transform.position, item.color, 16, 0.3f, 6f);
            Destroy(gameObject);
        }
    }
}
