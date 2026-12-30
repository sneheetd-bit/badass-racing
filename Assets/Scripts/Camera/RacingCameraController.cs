using UnityEngine;

namespace BadassRacing.CameraSystem
{
    /// <summary>
    /// Switchable mobile racing cameras. Assign optional mount transforms on the
    /// vehicle prefab; missing mounts use safe offsets relative to the car.
    /// Call CycleView() from a UI button or keyboard input adapter.
    /// </summary>
    public sealed class RacingCameraController : MonoBehaviour
    {
        public enum CameraView { Chase, Hood, Bumper, Cockpit, CinematicOrbit }

        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Transform hoodMount;
        [SerializeField] private Transform bumperMount;
        [SerializeField] private Transform cockpitMount;

        [Header("Chase Camera")]
        [SerializeField, Min(0.1f)] private float chaseDistance = 6.5f;
        [SerializeField, Min(0.1f)] private float chaseHeight = 2.8f;
        [SerializeField, Min(0f)] private float lookAhead = 5f;
        [SerializeField, Min(0.1f)] private float positionSmoothTime = 0.12f;
        [SerializeField, Min(0.1f)] private float rotationSharpness = 10f;

        [Header("Cinematic Orbit")]
        [SerializeField, Min(1f)] private float orbitRadius = 8f;
        [SerializeField, Min(0f)] private float orbitHeight = 3f;
        [SerializeField, Min(0f)] private float orbitDegreesPerSecond = 18f;

        [Header("View")]
        [SerializeField] private CameraView currentView = CameraView.Chase;
        [SerializeField] private bool allowKeyboardCycleInEditor = true;

        private Vector3 positionVelocity;
        private float orbitAngle;

        public CameraView CurrentView => currentView;

        private void LateUpdate()
        {
            if (target == null) return;

#if UNITY_EDITOR
            if (allowKeyboardCycleInEditor && Input.GetKeyDown(KeyCode.C))
                CycleView();
#endif

            Vector3 desiredPosition;
            Quaternion desiredRotation;

            switch (currentView)
            {
                case CameraView.Hood:
                    FollowMount(hoodMount, new Vector3(0f, 1.25f, 0.65f), out desiredPosition, out desiredRotation);
                    break;
                case CameraView.Bumper:
                    FollowMount(bumperMount, new Vector3(0f, 0.55f, 1.45f), out desiredPosition, out desiredRotation);
                    break;
                case CameraView.Cockpit:
                    FollowMount(cockpitMount, new Vector3(0f, 1.05f, 0.05f), out desiredPosition, out desiredRotation);
                    break;
                case CameraView.CinematicOrbit:
                    orbitAngle += orbitDegreesPerSecond * Time.deltaTime;
                    Vector3 orbitOffset = Quaternion.Euler(0f, orbitAngle, 0f) * Vector3.back * orbitRadius;
                    desiredPosition = target.position + orbitOffset + Vector3.up * orbitHeight;
                    desiredRotation = Quaternion.LookRotation(target.position + Vector3.up * 1.1f - desiredPosition, Vector3.up);
                    break;
                default:
                    desiredPosition = target.position - target.forward * chaseDistance + target.up * chaseHeight;
                    desiredRotation = Quaternion.LookRotation(target.position + target.forward * lookAhead + target.up - desiredPosition, target.up);
                    break;
            }

            if (currentView == CameraView.Hood || currentView == CameraView.Bumper || currentView == CameraView.Cockpit)
            {
                transform.SetPositionAndRotation(desiredPosition, desiredRotation);
                return;
            }

            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, positionSmoothTime);
            float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, blend);
        }

        public void SetView(CameraView view)
        {
            currentView = view;
            positionVelocity = Vector3.zero;
        }

        public void CycleView()
        {
            int next = ((int)currentView + 1) % System.Enum.GetValues(typeof(CameraView)).Length;
            SetView((CameraView)next);
        }

        private void FollowMount(Transform mount, Vector3 fallbackOffset, out Vector3 position, out Quaternion rotation)
        {
            if (mount != null)
            {
                position = mount.position;
                rotation = mount.rotation;
                return;
            }

            position = target.TransformPoint(fallbackOffset);
            rotation = target.rotation;
        }
    }
}