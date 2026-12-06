using System;
using System.Collections.Generic;
using UnityEngine;

namespace DontOpen
{
    /// <summary>Passive items rooted in Korean folk protections against ghosts.</summary>
    public class ItemDef
    {
        public int id;
        public string name, desc;
        public Color color;
        public Action<Player> apply;
        public Sprite Icon => Art.ItemIcon(id, color);
    }

    public static class Items
    {
        public static readonly List<ItemDef> All = new List<ItemDef>
        {
            new ItemDef { id = 0, name = "팥 주머니", desc = "공격력 +1 · 귀신은 붉은 팥을 싫어한다", color = new Color(0.7f, 0.1f, 0.15f), apply = p => p.damage += 1f },
            new ItemDef { id = 1, name = "엽전 꾸러미", desc = "연사 속도 증가", color = new Color(0.85f, 0.7f, 0.25f), apply = p => p.fireDelay *= 0.78f },
            new ItemDef { id = 2, name = "복숭아 나뭇가지", desc = "사거리 · 탄속 증가", color = new Color(1f, 0.6f, 0.65f), apply = p => { p.range += 2f; p.shotSpeed += 1.5f; } },
            new ItemDef { id = 3, name = "짚신", desc = "이동 속도 +1", color = new Color(0.8f, 0.7f, 0.45f), apply = p => p.moveSpeed += 1f },
            new ItemDef { id = 4, name = "무당 방울", desc = "부적이 세 갈래로", color = new Color(0.9f, 0.85f, 0.4f), apply = p => { p.multiShot = Mathf.Max(p.multiShot, 3); p.fireDelay *= 1.15f; } },
            new ItemDef { id = 5, name = "굵은 소금", desc = "부적이 적을 관통", color = new Color(0.95f, 0.95f, 1f), apply = p => p.pierce = true },
            new ItemDef { id = 6, name = "청동 거울", desc = "부적이 귀신을 쫓아간다", color = new Color(0.4f, 0.75f, 0.6f), apply = p => p.homing = true },
            new ItemDef { id = 7, name = "삼신 실타래", desc = "최대 혼불 +2", color = new Color(0.95f, 0.5f, 0.3f), apply = p => { p.maxHp += 2; p.hp += 2; } },
            new ItemDef { id = 8, name = "호랑이 발톱", desc = "공격력 ×1.3 · 부적이 커진다", color = new Color(1f, 0.55f, 0.1f), apply = p => { p.damage *= 1.3f; p.shotSize += 0.15f; } },
        };

        static readonly List<ItemDef> pool = new List<ItemDef>();

        public static void ResetPool() { pool.Clear(); pool.AddRange(All); }

        public static ItemDef Draw()
        {
            if (pool.Count == 0) ResetPool();
            var it = pool[UnityEngine.Random.Range(0, pool.Count)];
            pool.Remove(it);
            return it;
        }
    }

    public class ItemPickup : MonoBehaviour
    {
        public ItemDef item;

        public static ItemPickup Create(ItemDef item, Vector2 pos, Transform parent)
        {
            var root = Spawn.Sprite("Pedestal", Art.Pedestal, pos, parent, 1, 1.2f);
            var icon = Spawn.Sprite("Item", item.Icon, pos + Vector2.up * 0.35f, root.transform, 5, 0.6f);
            icon.AddComponent<Bob>();
            Spawn.Light(icon.transform, item.color, 2.5f, 0.8f);
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
            var p = root.AddComponent<ItemPickup>();
            p.item = item;
            return p;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<Player>();
            if (player == null) return;
            player.GiveItem(item);
            Fx.Burst(transform.position, item.color, 16, 0.3f, 6f);
            Destroy(gameObject);
        }
    }

    public class HealPickup : MonoBehaviour
    {
        public static void Create(Vector2 pos, Transform parent)
        {
            var go = Spawn.Sprite("Soul", Art.Soul, pos, parent, 5, 0.6f);
            go.AddComponent<Bob>();
            Spawn.Light(go.transform, new Color(1f, 0.6f, 0.25f), 2f, 0.9f);
            var c = go.AddComponent<CircleCollider2D>();
            c.isTrigger = true;
            c.radius = 0.5f;
            go.AddComponent<HealPickup>();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponent<Player>();
            if (p == null || p.hp >= p.maxHp) return;
            p.Heal(1);
            Fx.Burst(transform.position, new Color(1f, 0.6f, 0.25f), 10, 0.25f);
            Destroy(gameObject);
        }
    }

    /// <summary>저승 문 – appears after the boss. Walk in to finish the run.</summary>
    public class ExitPortal : MonoBehaviour
    {
        public static void Create(Vector2 pos, Transform parent)
        {
            var go = Spawn.Sprite("Portal", Art.Portal, pos, parent, 1, 2.2f);
            go.AddComponent<Bob>().spin = -60f;
            go.GetComponent<Bob>().amp = 0;
            Spawn.Light(go.transform, new Color(0.6f, 0.3f, 1f), 3.5f, 1.2f);
            var c = go.AddComponent<CircleCollider2D>();
            c.isTrigger = true;
            c.radius = 0.3f;
            go.AddComponent<ExitPortal>();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Player>() != null) GameManager.I.Win();
        }
    }
}
