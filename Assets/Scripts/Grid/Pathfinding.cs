using System.Collections.Generic;
using UnityEngine;

namespace TGS.Grid
{
    public static class Pathfinding
    {
        // 4-direction moves for simplicity (add diagonals later)
        static readonly (int dx, int dy)[] Neighbors4 = { (1,0), (-1,0), (0,1), (0,-1) };

        struct Node
        {
            public int x, y;
            public int g;  // cost from start
            public int f;  // g + heuristic
            public int parentIndex; // index in closed list for reconstruction
        }

        /// <summary>
        /// A* on the GridManager tile array. For prototype use only (open list scan).
        /// Works great for local paths; for huge maps + many units, upgrade to:
        /// - binary heap priority queue, AND/OR
        /// - chunk/macro routing (hierarchical pathfinding).
        /// </summary>
        public static bool FindPath(int sx, int sy, int tx, int ty, List<Vector2Int> outPath)
        {
            outPath.Clear();
            var grid = GridManager.I;
            if (grid == null) return false;

            if (!grid.InBounds(sx, sy) || !grid.InBounds(tx, ty)) return false;
            if (!grid.Get(tx, ty).Walkable) return false;

            int w = grid.width, h = grid.height;
            int[] bestG = new int[w * h];
            for (int i = 0; i < bestG.Length; i++) bestG[i] = int.MaxValue;

            List<Node> open = new List<Node>(256);
            List<Node> closed = new List<Node>(256);

            int h0 = Heuristic(sx, sy, tx, ty);
            open.Add(new Node { x = sx, y = sy, g = 0, f = h0, parentIndex = -1 });
            bestG[grid.Idx(sx, sy)] = 0;

            while (open.Count > 0)
            {
                // pick node with smallest f
                int bestIndex = 0;
                int bestF = open[0].f;
                for (int i = 1; i < open.Count; i++)
                {
                    if (open[i].f < bestF)
                    {
                        bestF = open[i].f;
                        bestIndex = i;
                    }
                }

                Node current = open[bestIndex];
                open.RemoveAt(bestIndex);

                int closedIndex = closed.Count;
                closed.Add(current);

                if (current.x == tx && current.y == ty)
                {
                    ReconstructPath(closed, closedIndex, outPath);
                    return true;
                }

                foreach (var (dx, dy) in Neighbors4)
                {
                    int nx = current.x + dx;
                    int ny = current.y + dy;
                    if (!grid.InBounds(nx, ny)) continue;

                    var tile = grid.Get(nx, ny);
                    if (!tile.Walkable) continue;

                    int stepCost = Mathf.Max(1, tile.MoveCost);
                    int ng = current.g + stepCost;

                    int idx = grid.Idx(nx, ny);
                    if (ng >= bestG[idx]) continue;

                    bestG[idx] = ng;
                    int nf = ng + Heuristic(nx, ny, tx, ty);

                    open.Add(new Node
                    {
                        x = nx,
                        y = ny,
                        g = ng,
                        f = nf,
                        parentIndex = closedIndex
                    });
                }
            }

            return false;
        }

        static int Heuristic(int x, int y, int tx, int ty)
        {
            // Manhattan distance
            return Mathf.Abs(tx - x) + Mathf.Abs(ty - y);
        }

        static void ReconstructPath(List<Node> closed, int endIndex, List<Vector2Int> outPath)
        {
            outPath.Clear();
            int cur = endIndex;
            while (cur >= 0)
            {
                var n = closed[cur];
                outPath.Add(new Vector2Int(n.x, n.y));
                cur = n.parentIndex;
            }
            outPath.Reverse();
        }
    }
}
