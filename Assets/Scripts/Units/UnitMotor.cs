using System.Collections.Generic;
using TGS.Grid;
using UnityEngine;

namespace TGS.Units
{
    [RequireComponent(typeof(Collider))]
    public class UnitMotor : MonoBehaviour
    {
        public float moveSpeed = 6f;

        private readonly List<Vector2Int> path = new List<Vector2Int>(256);
        private int pathIndex = 0;

        public bool IsSelected { get; set; }

        public void MoveToWorld(Vector3 worldPos)
        {
            var grid = GridManager.I;
            if (grid == null) return;

            if (!grid.WorldToGrid(transform.position, out int sx, out int sy)) return;
            if (!grid.WorldToGrid(worldPos, out int tx, out int ty)) return;

            if (Pathfinding.FindPath(sx, sy, tx, ty, path))
            {
                pathIndex = 0;
            }
        }

        private void Update()
        {
            if (path.Count == 0 || pathIndex >= path.Count) return;

            var grid = GridManager.I;
            Vector3 target = grid.GridToWorld(path[pathIndex].x, path[pathIndex].y);

            Vector3 pos = transform.position;
            Vector3 dir = (target - pos);
            dir.y = 0f;

            float dist = dir.magnitude;
            if (dist < 0.05f)
            {
                pathIndex++;
                return;
            }

            Vector3 step = dir.normalized * (moveSpeed * Time.deltaTime);
            if (step.magnitude > dist) step = dir;

            transform.position = pos + step;

            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir);
        }

        private void OnDrawGizmos()
        {
            if (!IsSelected) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.1f, 0.6f);
        }
    }
}
