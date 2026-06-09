using SharpnessOfLight.Client.Config;
using SharpnessOfLight.Client.Input;
using UnityEngine;

namespace SharpnessOfLight.Client.Camera
{
    public class IsometricCameraController : MonoBehaviour
    {
        [SerializeField] private VerticalSliceConfig config;
        [SerializeField] private ClientInputRouter inputRouter;
        [SerializeField] private Transform target;

        private UnityEngine.Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            ApplyConfig();
        }

        private void LateUpdate()
        {
            HandleZoom();
            FollowTarget();
        }

        public void Configure(
            VerticalSliceConfig newConfig,
            ClientInputRouter newInputRouter,
            Transform newTarget)
        {
            config = newConfig;
            inputRouter = newInputRouter;
            target = newTarget;
            ApplyConfig();
        }

        private void ApplyConfig()
        {
            if (_camera == null)
            {
                _camera = GetComponent<UnityEngine.Camera>();
            }

            if (_camera != null && config != null)
            {
                _camera.orthographic = true;
                _camera.orthographicSize = config.DefaultZoom;
            }

            if (config != null)
            {
                transform.rotation = config.CameraRotation;
            }
        }

        private void HandleZoom()
        {
            if (_camera == null || config == null || inputRouter == null)
            {
                return;
            }

            float zoomDelta = inputRouter.ZoomDelta;

            if (Mathf.Approximately(zoomDelta, 0f))
            {
                return;
            }

            _camera.orthographicSize = Mathf.Clamp(
                _camera.orthographicSize - (zoomDelta * config.ZoomSpeed),
                config.MinZoom,
                config.MaxZoom);
        }

        private void FollowTarget()
        {
            if (target == null || config == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + config.CameraOffset;
            float t = 1f - Mathf.Exp(-config.FollowSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, t);
            transform.rotation = config.CameraRotation;
        }
    }
}
