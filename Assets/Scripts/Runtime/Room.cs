using System.Collections.Generic;
using UnityEngine;

namespace DontOpen
{
    public enum RoomType { Start, Normal, Treasure, Boss }

    /// <summary>
    /// One screen of the dungeon. Rooms sit on a grid spaced exactly one room apart, so a door gap in two
    /// neighbouring walls forms the passage – no teleporting needed. Doors shut while ghosts are alive.
    /// </summary>
    public class Room : MonoBehaviour
    {
        public const float W = 17f, H = 11f;           // full cell size incl. walls
        public const float HalfX = 7.5f, HalfY = 4.5f;  // walkable half extents
        public static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        public Vector2Int cell;
        public RoomType type;
        public int depth;
        public bool visited, cleared;
        public readonly bool[] doors = new bool[4];

        readonly List<GameObject> doorBlocks = new List<GameObject>();
        readonly List<Enemy> alive = new List<Enemy>();
        bool combat;

        public Vector2 Center => transform.position;
        public int AliveCount => alive.Count;

        public static Vector2 CellToWorld(Vector2Int c) => new Vector2(c.x * W, c.y * H);
        public static Vector2Int WorldToCell(Vector2 p) => new Vector2Int(Mathf.RoundToInt(p.x / W), Mathf.RoundToInt(p.y / H));

        public void Build()
        {
            transform.position = CellToWorld(cell);
            // 바닥: 스테이지 전용 바닥 그림이 있으면 그것을, 없으면 Floor 그림에 스테이지 색을 입혀 방 크기(15x9칸)에 꽉 차게 깐다
            var assets = GameAssets.Current;
            var stage = GameManager.I.StageDef;
            var stageFloor = assets.StageFloor(GameManager.I.Stage);
            var floorSprite = stageFloor != null ? stageFloor
                : assets.floor != null ? assets.floor
                : Art.Floor(15, 9, new Color(0.22f, 0.17f, 0.16f), 0);
            var floorSr = Spawn.Sprite("Floor", floorSprite, Center, transform, -10).GetComponent<SpriteRenderer>();
            Spawn.FitTo(floorSr, new Vector2(HalfX * 2, HalfY * 2));
            var tint = stageFloor != null ? Color.white : stage.floorTint;
            floorSr.color = tint * (type switch
            {
                RoomType.Boss => new Color(1f, 0.6f, 0.6f),      // 보스방은 붉게
                RoomType.Treasure => new Color(1f, 0.95f, 0.7f), // 신당은 금빛
                _ => Color.white
            });

            // walls (upper/right/lower/left), each split around a door gap if there is a neighbour
            BuildWall(0, new Vector2(0, HalfY + 0.5f), true);
            BuildWall(1, new Vector2(HalfX + 0.5f, 0), false);
            BuildWall(2, new Vector2(0, -HalfY - 0.5f), true);
            BuildWall(3, new Vector2(-HalfX - 0.5f, 0), false);

            if (type == RoomType.Normal) PlaceJars();
            if (type == RoomType.Treasure) ItemPickup.Create(Items.Draw(), Center, transform);
        }

        void BuildWall(int dir, Vector2 offset, bool horizontal)
        {
            float len = horizontal ? W : H;
            Color wallColor = new Color(0.36f, 0.27f, 0.24f); // aged plaster
            if (!doors[dir])
            {
                Block("Wall", offset, horizontal ? new Vector2(len, 1) : new Vector2(1, len), wallColor);
                return;
            }
            float seg = (len - 2f) / 2f; // 1-unit gap each side of centre
            float c = 1f + seg / 2f;
            Vector2 along = horizontal ? Vector2.right : Vector2.up;
            Vector2 size = horizontal ? new Vector2(seg, 1) : new Vector2(1, seg);
            Block("Wall", offset + along * c, size, wallColor);
            Block("Wall", offset - along * c, size, wallColor);

            var door = Block("Door", offset, horizontal ? new Vector2(2, 1) : new Vector2(1, 2), new Color(0.45f, 0.12f, 0.1f));
            door.SetActive(false);
            doorBlocks.Add(door);

            // a little lantern beside each doorway
            Spawn.Light(Block("DoorPost", offset + along * 1.25f, Vector2.one * 0.5f, new Color(0.9f, 0.75f, 0.4f)).transform,
                new Color(1f, 0.7f, 0.4f), 2.5f, 0.6f);
        }

        GameObject Block(string name, Vector2 localPos, Vector2 size, Color c)
        {
            var go = Spawn.Sprite(name, Art.Pixel, Center + localPos, transform, -5);
            go.transform.localScale = new Vector3(size.x, size.y, 1);
            go.GetComponent<SpriteRenderer>().color = c;
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<Solid>();
            return go;
        }

        void PlaceJars()
        {
            int n = Random.Range(1, 4); // 방마다 1~3개
            for (int i = 0; i < n; i++)
            {
                // keep door lanes (centre cross) free
                float x = Random.Range(2f, 6f) * (Random.value < 0.5f ? -1 : 1);
                float y = Random.Range(1.8f, 3.5f) * (Random.value < 0.5f ? -1 : 1);
                Instantiate(GameAssets.Current.jar, Center + new Vector2(x, y), Quaternion.identity, transform);
            }
        }

        public void OnEnter(Player player)
        {
            visited = true;
            if (cleared) return;
            if (type == RoomType.Start || type == RoomType.Treasure) { cleared = true; return; }
            StartCoroutine(BeginCombat(player));
        }

        System.Collections.IEnumerator BeginCombat(Player player)
        {
            // wait until the player is fully inside so the doors don't shut on them
            while (player != null && (Mathf.Abs(player.transform.position.x - Center.x) > HalfX - 0.6f ||
                                      Mathf.Abs(player.transform.position.y - Center.y) > HalfY - 0.6f))
                yield return null;
            if (player == null) yield break;

            SetDoors(true);
            combat = true;
            if (type == RoomType.Boss)
            {
                AddEnemy(EnemyKind.Boss, Center + Vector2.up * 1.5f);
                int stageNo = GameManager.I.Stage;
                GameManager.I.Hud.Banner("도깨비 대장", stageNo == 1 ? "이 집의 주인이 나타났다"
                                                      : stageNo == Stages.Count ? "마지막이다. 분노한 도깨비 대장!"
                                                      : "도깨비 대장이 다시 막아선다");
                yield break;
            }

            int count = Mathf.Clamp(2 + depth / 2 + Random.Range(0, 2), 2, 6) + GameManager.I.StageDef.extraEnemies;
            // 2막부터: 방마다 35% 확률로 야광귀 1마리가 섞인다
            bool thief = GameManager.I.Stage >= 2 && Random.value < 0.35f;
            for (int i = 0; i < count; i++)
            {
                var kind = thief && i == 0 ? EnemyKind.Yagwanggwi : PickKind();
                AddEnemy(kind, RandomPointFar(player.transform.position, 3.5f));
            }
        }

        EnemyKind PickKind()
        {
            float r = Random.value;
            int depth = this.depth + GameManager.I.StageDef.toughness; // 뒤 스테이지일수록 강한 귀신이 잦다
            if (GameManager.I.Stage >= 2 && Random.value < 0.12f) return EnemyKind.Eodukssini; // 2막부터
            if (depth >= 5 && r < 0.15f) return Random.value < 0.5f ? EnemyKind.Cheonyeo : EnemyKind.Dalgyal;
            if (depth <= 1) return r < 0.6f ? EnemyKind.Wisp : EnemyKind.Mulgwisin;
            if (r < 0.3f) return EnemyKind.Wisp;
            if (r < 0.55f) return EnemyKind.Mulgwisin;
            if (r < 0.8f) return EnemyKind.Cheonyeo;
            return EnemyKind.Dalgyal;
        }

        public Enemy AddEnemy(EnemyKind kind, Vector2 pos)
        {
            var e = Enemy.Create(kind, pos, this);
            alive.Add(e);
            return e;
        }

        /// <summary>이 방의 귀신을 모두 처치 (디버그용). 보스가 있으면 보스 보상도 정상적으로 나온다.</summary>
        public void KillAll()
        {
            foreach (var e in alive.ToArray()) if (e != null) e.ForceKill();
        }

        public void OnEnemyDied(Enemy e)
        {
            alive.Remove(e);
            if (combat && alive.Count == 0) Clear();
        }

        public void OnBossDefeated(Vector2 at)
        {
            foreach (var e in alive.ToArray())
                if (e != null && !(e is DokkaebiBoss)) { alive.Remove(e); Fx.Burst(e.transform.position, Color.cyan, 8); Destroy(e.gameObject); }
            ExitPortal.Create(Center + Vector2.up * 2.5f, transform);
            StartCoroutine(BossReward());
        }

        /// <summary>
        /// 보스 보상: 보물이 1~2개.
        ///  - 2개: 둘 중 하나만 가져갈 수 있다.
        ///  - 1개: 떠돌이 상인이 함께 나타난다. 보물을 챙기거나, 상인(엽전으로 구매)을 고르거나.
        /// </summary>
        System.Collections.IEnumerator BossReward()
        {
            yield return new WaitForSeconds(0.8f);
            var left = Center + new Vector2(-2.5f, -0.5f);
            var right = Center + new Vector2(2.5f, -0.5f);

            if (Random.value < 0.5f)
            {
                var a = ItemPickup.Create(Items.Draw(), left, transform);
                var b = ItemPickup.Create(Items.Draw(), right, transform);
                a.onTaken = _ => Vanish(b);
                b.onTaken = _ => Vanish(a);
                a.note = b.note = "둘 중 하나만";
                Fx.Burst(left, Color.white, 12, 0.3f);
                Fx.Burst(right, Color.white, 12, 0.3f);
                GameManager.I.Hud.Banner("보물 두 점", "욕심은 금물, 하나만 챙길 수 있다");
            }
            else
            {
                var item = ItemPickup.Create(Items.Draw(), left, transform);
                var shop = ShopSign.Create(right, transform);
                item.onTaken = _ => Vanish(shop);
                item.note = "대신 상인은 떠난다";
                shop.onChosen = () => Vanish(item);
                Fx.Burst(left, Color.white, 12, 0.3f);
                Fx.Burst(right, new Color(0.4f, 0.5f, 1f), 12, 0.3f);
                GameManager.I.Hud.Banner("보물 한 점… 그리고 떠돌이 상인", "보물을 챙기거나, 모은 엽전으로 흥정하거나");
            }
        }

        static void Vanish(Component c)
        {
            if (c == null) return;
            Fx.Burst(c.transform.position, new Color(0.5f, 0.5f, 0.6f), 12, 0.3f, 4f);
            Destroy(c.gameObject);
        }

        void Clear()
        {
            combat = false;
            cleared = true;
            SetDoors(false);
            if (type == RoomType.Normal && Random.value < 0.4f) HealPickup.Create(Center, transform);
            GameManager.I.Hud.RefreshMap();
            // 처음으로 항아리가 있는 방을 정리하면 한 번 알려준다
            if (!GameManager.I.jarHintShown && GetComponentInChildren<Jar>() != null)
            {
                GameManager.I.jarHintShown = true;
                GameManager.I.Hud.Banner("항아리가 반짝인다", "부적으로 깨서 엽전을 털자");
            }
        }

        void SetDoors(bool closed)
        {
            foreach (var d in doorBlocks) d.SetActive(closed);
            if (closed) Fx.Shake(0.1f);
        }

        public Vector2 RandomPointFar(Vector2 from, float minDist)
        {
            for (int i = 0; i < 30; i++)
            {
                var p = Center + new Vector2(Random.Range(-HalfX + 1f, HalfX - 1f), Random.Range(-HalfY + 1f, HalfY - 1f));
                if (Vector2.Distance(p, from) >= minDist && Physics2D.OverlapCircle(p, 0.5f) == null) return p;
            }
            return Center;
        }
    }
}
