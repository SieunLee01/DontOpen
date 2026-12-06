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
        /// <summary>GameAssets 의 Item Icons 칸 (비어 있으면 코드로 그린 임시 아이콘).</summary>
        public Sprite Icon
        {
            get
            {
                var s = GameAssets.Current != null ? GameAssets.Current.ItemIcon(id) : null;
                return s != null ? s : Art.ItemIcon(id, color);
            }
        }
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
}
