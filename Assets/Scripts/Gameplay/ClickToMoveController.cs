using SharpnessOfLight.Client.Config;
using SharpnessOfLight.Client.Input;
using UnityEngine;

namespace SharpnessOfLight.Client.Gameplay
{
    public class ClickToMoveController : MonoBehaviour
    {
        [SerializeField] private VerticalSliceConfig config;
        [SerializeField] private ClientInputRouter inputRouter;
        [SerializeField] private UnityEngine.Camera raycastCamera;
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float stopDistance = 0.05f;

        private Vector3 _destination;
        private bool _hasDestination;

        private void Update()
        {
            TryReadMoveCommand();
            MoveTowardDestination();
        }

        public void Configure(
            VerticalSliceConfig newConfig,
            ClientInputRouter newInputRouter,
            UnityEngine.Camera newRaycastCamera,
            LayerMask newGroundMask)
        {
            config = newConfig;
            inputRouter = newInputRouter;
            raycastCamera = newRaycastCamera;
            groundMask = newGroundMask;
        }

        private void TryReadMoveCommand()
        {
            if (inputRouter == null ||
                raycastCamera == null ||
                !inputRouter.TryGetMoveScreenPosition(out Vector2 screenPosition))
            {
                return;
            }

            Ray ray = raycastCamera.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, 500f, groundMask))
            {
                return;
            }

            _destination = hit.point;
            _destination.y = transform.position.y;
            _hasDestination = true;
        }

        private void MoveTowardDestination()
        {
            if (!_hasDestination || config == null)
            {
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                _destination,
                config.LocalMoveSpeed * Time.deltaTime);

            Vector3 direction = _destination - transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }

            if (Vector3.Distance(transform.position, _destination) <= stopDistance)
            {
                _hasDestination = false;
            }
        }
    }
}
