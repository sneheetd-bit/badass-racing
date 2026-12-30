using UnityEngine;
using BadassRacing.Vehicle;

namespace BadassRacing.Input
{
    /// <summary>
    /// UI-facing input bridge. Connect on-screen buttons to the public press/release
    /// methods using pointer down/up handlers or an equivalent UI input component.
    /// </summary>
    public sealed class MobileDriveInput : MonoBehaviour
    {
        [SerializeField] private ArcadeCarController car;

        private float throttle;
        private float steering;
        private bool brakeHeld;
        private bool handbrakeHeld;
        private bool nitroHeld;

        public void PressAccelerator() => throttle = 1f;
        public void ReleaseAccelerator() { if (throttle > 0f) throttle = 0f; }
        public void PressReverse() => throttle = -1f;
        public void ReleaseReverse() { if (throttle < 0f) throttle = 0f; }

        public void PressLeft() => steering = -1f;
        public void PressRight() => steering = 1f;
        public void ReleaseSteering() => steering = 0f;

        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
        public void SetBrakeHeld(bool held) => brakeHeld = held;
        public void SetHandbrakeHeld(bool held) => handbrakeHeld = held;
        public void SetNitroHeld(bool held) => nitroHeld = held;

        private void Update()
        {
            if (car == null)
                return;

            car.SetDriveInput(throttle, steering, brakeHeld ? 1f : 0f, handbrakeHeld, nitroHeld);
        }

        private void OnDisable()
        {
            throttle = 0f;
            steering = 0f;
            brakeHeld = false;
            handbrakeHeld = false;
            nitroHeld = false;

            if (car != null)
                car.SetDriveInput(0f, 0f, 1f, false, false);
        }
    }
}
