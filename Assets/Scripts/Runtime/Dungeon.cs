using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// Grid-based floor generator: grows rooms outward from the start cell, refusing cells that would
    /// touch more than one existing room (keeps the layout branchy instead of blobby). The farthest
    /// dead end becomes the boss room, another dead end the treasure room (신당).
    /// </summary>
    public static class Dungeon
    {
        public static Dictionary<Vector2Int, Room> Generate(Transform parent, int minRooms = 9, int maxRooms = 12)
        {
            for (int attempt = 0; attempt < 100; attempt++)
            {
                var cells = Grow(Random.Range(minRooms, maxRooms + 1));
                if (cells == null) continue;
                var depth = Bfs(cells);
                var deadEnds = cells.Where(c => c != Vector2Int.zero && Neighbours(c, cells) == 1)
                                    .OrderByDescending(c => depth[c]).ToList();
                if (deadEnds.Count < 2 || depth[deadEnds[0]] < 3) continue;

                var rooms = new Dictionary<Vector2Int, Room>();
                foreach (var c in cells)
                {
                    var go = new GameObject($"Room {c}");
                    go.transform.SetParent(parent, false);
                    var r = go.AddComponent<Room>();
                    r.cell = c;
                    r.depth = depth[c];
                    r.type = c == Vector2Int.zero ? RoomType.Start
                           : c == deadEnds[0] ? RoomType.Boss
                           : c == deadEnds[1] ? RoomType.Treasure
                           : RoomType.Normal;
                    for (int d = 0; d < 4; d++) r.doors[d] = cells.Contains(c + Room.Dirs[d]);
                    rooms[c] = r;
                }
                foreach (var r in rooms.Values) r.Build();
                return rooms;
            }
            throw new System.Exception("Dungeon generation failed");
        }

        static HashSet<Vector2Int> Grow(int target)
        {
            var cells = new HashSet<Vector2Int> { Vector2Int.zero };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(Vector2Int.zero);
            int guard = 0;
            while (cells.Count < target && guard++ < 500)
            {
                if (queue.Count == 0) queue.Enqueue(cells.ElementAt(Random.Range(0, cells.Count)));
                var cur = queue.Dequeue();
                foreach (var d in Room.Dirs.OrderBy(_ => Random.value))
                {
                    var n = cur + d;
                    if (cells.Contains(n) || Random.value < 0.5f) continue;
                    if (Neighbours(n, cells) > 1) continue;
                    cells.Add(n);
                    queue.Enqueue(n);
                    if (cells.Count >= target) break;
                }
            }
            return cells.Count >= target ? cells : null;
        }

        static int Neighbours(Vector2Int c, HashSet<Vector2Int> cells) => Room.Dirs.Count(d => cells.Contains(c + d));

        static Dictionary<Vector2Int, int> Bfs(HashSet<Vector2Int> cells)
        {
            var dist = new Dictionary<Vector2Int, int> { [Vector2Int.zero] = 0 };
            var q = new Queue<Vector2Int>();
            q.Enqueue(Vector2Int.zero);
            while (q.Count > 0)
            {
                var c = q.Dequeue();
                foreach (var d in Room.Dirs)
                {
                    var n = c + d;
                    if (cells.Contains(n) && !dist.ContainsKey(n)) { dist[n] = dist[c] + 1; q.Enqueue(n); }
                }
            }
            return dist;
        }
    }
}
