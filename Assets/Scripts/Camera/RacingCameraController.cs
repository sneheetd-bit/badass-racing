using UnityEngine;

namespace BadassRacing.CameraSystem
{
    /// <summary>
    /// Selectable racing views for mobile and controller input.
    /// Assign the vehicle target and optional hood, bumper and cockpit mounts.
    /// Connect UI buttons to CycleView(), SetRearView(bool), or the named view methods.
    /// </summary>
    public sealed class RacingCameraController : MonoBehaviour
    {
        public enum CameraView
        {
            Chase,
            CloseChase,
            Hood,
            Bumper,
            Cockpit,
            CinematicOrbit
        }

        [Header("Target and Mounts")]
        [SerializeField] private Transform target;
        [SerializeField] private Transform hoodMount;
        [SerializeField] private Transform bumperMount;
        [SerializeField] private Transform cockpitMount;

        [Header("Chase Cameras")]
        [SerializeField, Min(0.1f)] private float chaseDistance = 7.5f;
        [SerializeField, Min(0.1f)] private float chaseHeight = 3.0f;
        [SerializeField, Min(0.1f)] private float closeChaseDistance = 4.2f;
        [SerializeField, Min(0.1f)] private float closeChaseHeight = 2.0f;
        [SerializeField, Min(0f)] private float lookAhead = 5f;
        [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
        [SerializeField, Min(0.1f)] private float rotationSharpness = 10f;

        [Header("Cinematic Orbit")]
        [SerializeField, Min(1f)] private float orbitRadius = 8f;
        [SerializeField, Min(0f)] private float orbitHeight = 3f;
        [SerializeField, Min(0f)] private float orbitDegreesPerSecond = 18f;

        [Header("Input")]
        [SerializeField] private CameraView currentView = CameraView.Chase;
        [SerializeField] private bool allowKeyboardCycleInEditor = true;

        private Vector3 positionVelocity;
        private float orbitAngle;
        private bool rearViewHeld;

        public CameraView CurrentView => currentView;
        public bool IsRearViewActive => rearViewHeld;

        private void LateUpdate()
        {
            if (target == null)
                return;

#if UNITY_EDITOR
            if (allowKeyboardCycleInEditor && Input.GetKeyDown(KeyCode.C))
                CycleView();
#endif

            Vector3 desiredPosition;
            Quaternion desiredRotation;

            if (rearViewHeld)
            {
                GetRearViewPose(out desiredPosition, out desiredRotation);
            }
            else
            {
                switch (currentView)
                {
                    case CameraView.CloseChase:
                        GetChasePose(closeChaseDistance, closeChaseHeight, out desiredPosition, out desiredRotation);
                        break;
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
                        GetChasePose(chaseDistance, chaseHeight, out desiredPosition, out desiredRotation);
                        break;
                }
            }

            bool firstPerson = !rearViewHeld &&
                (currentView == CameraView.Hood || currentView == CameraView.Bumper || currentView == CameraView.Cockpit);

            if (firstPerson)
            {
                transform.SetPositionAndRotation(desiredPosition, desiredRotation);
                positionVelocity = Vector3.zero;
                return;
            }

            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref positionVelocity, positionSmoothTime);
            float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, blend);
        }

        public void SetView(CameraView view)
        {
            currentView = view;
            rearViewHeld = false;
            positionVelocity = Vector3.zero;
        }

        public void SetView(int viewIndex)
        {
            if (viewIndex >= 0 && viewIndex < System.Enum.GetValues(typeof(CameraView)).Length)
                SetView((CameraView)viewIndex);
        }

        public void CycleView()
        {
            int count = System.Enum.GetValues(typeof(CameraView)).Length;
            SetView(((int)currentView + 1) % count);
        }

        /// <summary>Wire to pointer down/up events for a temporary rear-view button.</summary>
        public void SetRearView(bool held)
        {
            rearViewHeld = held;
            positionVelocity = Vector3.zero;
        }

        public void UseChaseView() => SetView(CameraView.Chase);
        public void UseCloseChaseView() => SetView(CameraView.CloseChase);
        public void UseHoodView() => SetView(CameraView.Hood);
        public void UseBumperView() => SetView(CameraView.Bumper);
        public void UseCockpitView() => SetView(CameraView.Cockpit);
        public void UseCinematicView() => SetView(CameraView.CinematicOrbit);

        private void GetChasePose(float distance, float height, out Vector3 position, out Quaternion rotation)
        {
            position = target.position - target.forward * distance + target.up * height;
            rotation = Quaternion.LookRotation(
                target.position + target.forward * lookAhead + target.up - position, target.up);
        }

        private void GetRearViewPose(out Vector3 position, out Quaternion rotation)
        {
            position = target.position + target.forward * 0.25f + target.up * 1.1f;
            rotation = Quaternion.LookRotation(-target.forward, target.up);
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