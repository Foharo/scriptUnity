using UnityEngine;

namespace TBOB
{
    public class InitializeCanvasCamera : MonoBehaviour
    {
        public SO_GameObject soCamera;
        public Canvas canvas;
        [Tooltip("this is based on the near clip plane of the camera")]
        public float offSetPlaneDistance = 0.2f;

        private void Start()
        {
            canvas.worldCamera = soCamera.gameObject.GetComponent<Camera>();
            canvas.planeDistance = soCamera.gameObject.GetComponent<Camera>().nearClipPlane + offSetPlaneDistance;
        }
    }
}