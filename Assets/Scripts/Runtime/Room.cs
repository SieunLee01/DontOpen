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
            Color floorColor = type switch
            {
                RoomType.Boss => new Color(0.28f, 0.12f, 0.12f),
                RoomType.Treasure => new Color(0.3f, 0.25f, 0.14f),
                _ => new Color(0.22f, 0.17f, 0.16f)
            };
            var floor = Spawn.Sprite("Floor", Art.Floor(15, 9, floorColor, cell.GetHashCode()), Center, transform, -10);
            var floorSr = floor.GetComponent<SpriteRenderer>();
            Spawn.FitTo(floorSr, new Vector2(HalfX * 2, HalfY * 2)); // 바닥은 방 크기(15x9)에 꽉 차게
            if (Art.Overrides != null && Art.Overrides.floor != null)
                floorSr.color = type switch
                {
                    RoomType.Boss => new Color(1f, 0.7f, 0.7f),     // 보스방은 붉게
                    RoomType.Treasure => new Color(1f, 0.95f, 0.75f), // 신당은 금빛
                    _ => Color.white
                };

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
            int n = Random.Range(0, 4);
            for (int i = 0; i < n; i++)
            {
                // keep door lanes (centre cross) free
                float x = Random.Range(2f, 6f) * (Random.value < 0.5f ? -1 : 1);
                float y = Random.Range(1.8f, 3.5f) * (Random.value < 0.5f ? -1 : 1);
                var jar = Spawn.Sprite("Jar", Art.Jar, Center + new Vector2(x, y), transform, 8, 1f);
                jar.AddComponent<CircleCollider2D>().radius = 0.4f;
                jar.AddComponent<Solid>();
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
                GameManager.I.Hud.Banner("도깨비 대장", "이 집의 주인이 나타났다");
                yield break;
            }

            int count = Mathf.Clamp(2 + depth / 2 + Random.Range(0, 2), 2, 6);
            for (int i = 0; i < count; i++)
            {
                var kind = PickKind();
                AddEnemy(kind, RandomPointFar(player.transform.position, 3.5f));
            }
        }

        EnemyKind PickKind()
        {
            float r = Random.value;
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
            ItemPickup.Create(Items.Draw(), Center + Vector2.left * 2.5f, transform);
            ExitPortal.Create(Center + Vector2.right * 2.5f, transform);
        }

        void Clear()
        {
            combat = false;
            cleared = true;
            SetDoors(false);
            if (type == RoomType.Normal && Random.value < 0.4f) HealPickup.Create(Center, transform);
            GameManager.I.Hud.RefreshMap();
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
