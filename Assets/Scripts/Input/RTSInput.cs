using TGS.Units;
using UnityEngine;

namespace TGS.InputSystem
{
    public class RTSInput : MonoBehaviour
    {
        [Header("Raycast Masks")]
        public LayerMask groundMask;   // set to Ground layer
        public LayerMask unitMask;     // set to Unit layer

        private UnitMotor selected;

        void Update()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
                HandleSelect();

            if (UnityEngine.Input.GetMouseButtonDown(1))
                HandleCommand();
        }

        void HandleSelect()
        {
            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 5000f, unitMask))
            {
                SetSelected(hit.collider.GetComponentInParent<UnitMotor>());
                return;
            }

            SetSelected(null);
        }

        void HandleCommand()
        {
            if (selected == null) return;

            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 5000f, groundMask))
            {
                selected.MoveToWorld(hit.point);
            }
        }

        void SetSelected(UnitMotor unit)
        {
            if (selected != null) selected.IsSelected = false;
            selected = unit;
            if (selected != null) selected.IsSelected = true;
        }
    }
}
