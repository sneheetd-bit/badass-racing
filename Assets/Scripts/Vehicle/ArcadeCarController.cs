using UnityEngine;

namespace BadassRacing.Vehicle
{
    /// <summary>Starter WheelCollider vehicle controller for the prototype.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeCarController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;
        [Header("Wheel Visuals")]
        [SerializeField] private Transform frontLeftVisual;
        [SerializeField] private Transform frontRightVisual;
        [SerializeField] private Transform rearLeftVisual;
        [SerializeField] private Transform rearRightVisual;
        [Header("Engine")]
        [SerializeField, Min(0f)] private float motorTorque = 1700f;
        [SerializeField, Min(0f)] private float reverseTorque = 900f;
        [SerializeField, Min(0f)] private float brakeTorque = 3200f;
        [SerializeField, Min(0f)] private float handbrakeTorque = 5000f;
        [SerializeField, Min(0f)] private float maxSpeedKph = 180f;
        [SerializeField, Min(0f)] private float nitroMultiplier = 1.45f;
        [Header("Steering and Grip")]
        [SerializeField, Range(5f, 45f)] private float maxSteerAngle = 30f;
        [SerializeField, Range(0f, 0.9f)] private float highSpeedSteerReduction = 0.55f;
        [SerializeField, Min(0f)] private float downforce = 35f;
        [SerializeField, Min(0f)] private float centerOfMassLowering = 0.45f;

        private Rigidbody body;
        private float throttleInput;
        private float steeringInput;
        private float brakeInput;
        private bool handbrake;
        private bool nitro;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public float NormalizedSpeed => maxSpeedKph <= 0f ? 0f : Mathf.Clamp01(SpeedKph / maxSpeedKph);

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass += Vector3.down * centerOfMassLowering;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        /// <summary>Runtime setup hook used by the generated prototype vehicle.</summary>
        public void ConfigureWheels(WheelCollider fl, WheelCollider fr, WheelCollider rl, WheelCollider rr,
            Transform flVisual, Transform frVisual, Transform rlVisual, Transform rrVisual)
        {
            frontLeft = fl; frontRight = fr; rearLeft = rl; rearRight = rr;
            frontLeftVisual = flVisual; frontRightVisual = frVisual;
            rearLeftVisual = rlVisual; rearRightVisual = rrVisual;
        }

        public void SetDriveInput(float throttle, float steering, float brake, bool useHandbrake, bool useNitro)
        {
            throttleInput = Mathf.Clamp(throttle, -1f, 1f);
            steeringInput = Mathf.Clamp(steering, -1f, 1f);
            brakeInput = Mathf.Clamp01(brake);
            handbrake = useHandbrake;
            nitro = useNitro;
        }

        private void FixedUpdate()
        {
            if (!WheelsAreAssigned()) return;
            ApplySteering();
            ApplyMotorAndBrakes();
            body.AddForce(-transform.up * (downforce * body.velocity.sqrMagnitude * 0.01f), ForceMode.Force);
        }

        private bool WheelsAreAssigned() =>
            frontLeft != null && frontRight != null && rearLeft != null && rearRight != null;

        private void ApplySteering()
        {
            float speedFactor = Mathf.Clamp01(SpeedKph / 120f);
            float steerLimit = maxSteerAngle * (1f - speedFactor * highSpeedSteerReduction);
            float angle = steeringInput * steerLimit;
            frontLeft.steerAngle = angle;
            frontRight.steerAngle = angle;
        }

        private void ApplyMotorAndBrakes()
        {
            float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
            bool changingDirection = (throttleInput < -0.05f && forwardSpeed > 2f) ||
                                     (throttleInput > 0.05f && forwardSpeed < -2f);
            float torque = 0f;
            float serviceBrake = brakeInput * brakeTorque;
            if (changingDirection)
                serviceBrake = Mathf.Max(serviceBrake, brakeTorque * Mathf.Abs(throttleInput));
            else if (throttleInput >= 0f)
            {
                float limiter = SpeedKph >= maxSpeedKph ? 0f : 1f;
                torque = throttleInput * motorTorque * (nitro ? nitroMultiplier : 1f) * limiter;
            }
            else torque = throttleInput * reverseTorque;

            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;
            float rearBrake = serviceBrake + (handbrake ? handbrakeTorque : 0f);
            frontLeft.brakeTorque = serviceBrake;
            frontRight.brakeTorque = serviceBrake;
            rearLeft.brakeTorque = rearBrake;
            rearRight.brakeTorque = rearBrake;
        }

        private void Update()
        {
            UpdateWheelVisual(frontLeft, frontLeftVisual);
            UpdateWheelVisual(frontRight, frontRightVisual);
            UpdateWheelVisual(rearLeft, rearLeftVisual);
            UpdateWheelVisual(rearRight, rearRightVisual);
        }

        private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
        {
            if (wheel == null || visual == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }

        private void OnDisable()
        {
            throttleInput = 0f; steeringInput = 0f; brakeInput = 1f;
            handbrake = false; nitro = false;
        }
    }
}