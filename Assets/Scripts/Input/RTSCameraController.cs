using UnityEngine;

namespace TGS.InputSystem
{
    /// <summary>
    /// Simple RTS camera: WASD/arrow pan + mouse wheel zoom.
    /// Keeps movement on XZ plane.
    /// </summary>
    public class RTSCameraController : MonoBehaviour
    {
        public float panSpeed = 30f;
        public float zoomSpeed = 200f;
        public float minHeight = 10f;
        public float maxHeight = 120f;

        void Update()
        {
            float h = UnityEngine.Input.GetAxisRaw("Horizontal");
            float v = UnityEngine.Input.GetAxisRaw("Vertical");

            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 pan = (right * h + forward * v) * (panSpeed * Time.deltaTime);
            transform.position += pan;

            float scroll = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                Vector3 pos = transform.position;
                pos.y -= scroll * zoomSpeed * Time.deltaTime;
                pos.y = Mathf.Clamp(pos.y, minHeight, maxHeight);
                transform.position = pos;
            }
        }
    }
}
