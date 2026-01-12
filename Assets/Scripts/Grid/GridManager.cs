using System;
using UnityEngine;

namespace TGS.Grid
{
    public enum TerrainType : byte
    {
        Plains = 0,
        Forest = 1,
        Mountain = 2,
        Desert = 3,
        Sea = 4
    }

    [Serializable]
    public struct TileData
    {
        public TerrainType Terrain;
        public byte Flags;         // roads/rivers/city bits later
        public bool Walkable;      // derived from terrain (sea = false for land units)
        public byte MoveCost;      // 1..255
    }

    /// <summary>
    /// Data-only grid manager. Stores tiles in a flat array and provides conversions between
    /// grid coords (x,y) and world coords (x,z).
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        public static GridManager I;

        [Header("Grid Size")]
        public int width = 200;
        public int height = 120;

        [Header("Tile Size (world units)")]
        [Min(0.01f)]
        public float tileSize = 1.0f;

        [Header("Origin (world)")]
        public Vector3 origin = Vector3.zero;

        [Header("Debug")]
        public bool drawDebugGizmos = true;
        public int gizmoStride = 4; // draw every Nth tile to reduce clutter

        [NonSerialized] public TileData[] tiles; // length = width * height

        private void Awake()
        {
            I = this;
            InitGrid();
        }

        public void InitGrid()
        {
            tiles = new TileData[width * height];

            // Simple demo generation:
            // - land everywhere
            // - top band is sea/blocked (useful to test pathing around impassable terrain)
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var t = new TileData
                {
                    Terrain = TerrainType.Plains,
                    Walkable = true,
                    MoveCost = 1,
                    Flags = 0
                };

                // Example: make top 15 rows sea
                if (y > height - 15)
                {
                    t.Terrain = TerrainType.Sea;
                    t.Walkable = false;
                    t.MoveCost = 255;
                }

                tiles[Idx(x, y)] = t;
            }
        }

        public int Idx(int x, int y) => y * width + x;

        public bool InBounds(int x, int y) => (uint)x < (uint)width && (uint)y < (uint)height;

        public TileData Get(int x, int y) => tiles[Idx(x, y)];

        public Vector3 GridToWorld(int x, int y)
        {
            // Center of tile on XZ plane
            return origin + new Vector3((x + 0.5f) * tileSize, 0f, (y + 0.5f) * tileSize);
        }

        public bool WorldToGrid(Vector3 world, out int x, out int y)
        {
            Vector3 p = world - origin;
            x = Mathf.FloorToInt(p.x / tileSize);
            y = Mathf.FloorToInt(p.z / tileSize);
            return InBounds(x, y);
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawDebugGizmos) return;
            if (tiles == null || tiles.Length != width * height) return;

            Gizmos.matrix = Matrix4x4.identity;

            int stride = Mathf.Max(1, gizmoStride);
            for (int y = 0; y < height; y += stride)
            for (int x = 0; x < width; x += stride)
            {
                var t = Get(x, y);
                if (!t.Walkable)
                    Gizmos.color = new Color(0.2f, 0.35f, 0.8f, 0.6f); // water-ish
                else
                    Gizmos.color = new Color(0.2f, 0.8f, 0.2f, 0.15f);

                Vector3 c = GridToWorld(x, y);
                Gizmos.DrawCube(c, new Vector3(tileSize, 0.02f, tileSize));
            }
        }
    }
}
