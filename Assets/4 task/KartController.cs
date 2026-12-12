using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    public struct WheelState
    {
        public float VLong;
        public float VLat;
        public float Fx;
        public float Fy;
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class KartController : MonoBehaviour
    {
        public const int FrontLeft = 0;
        public const int FrontRight = 1;
        public const int RearLeft = 2;
        public const int RearRight = 3;

        [Header("Chassis")]
        [SerializeField] private Vector3 _centerOfMass = new Vector3(0f, 0.15f, 0f);
        [SerializeField, Range(0f, 1f)] private float _frontAxleShare = 0.45f;
        [SerializeField] private Transform _frontLeftWheel;
        [SerializeField] private Transform _frontRightWheel;
        [SerializeField] private Transform _rearLeftWheel;
        [SerializeField] private Transform _rearRightWheel;
        [SerializeField] private LayerMask _groundLayers = -1;

        [Header("Steering and input")]
        [SerializeField, Range(0f, 55f)] private float _maxSteerAngle = 30f;
        [SerializeField] private InputActionAsset _controls;

        [Header("Engine and drivetrain")]
        [SerializeField] private KartEngine _engine;
        [SerializeField, Min(0.1f)] private float _gearRatio = 12f;
        [SerializeField, Range(0f, 1f)] private float _drivetrainEfficiency = 0.9f;
        [SerializeField, Min(0.05f)] private float _wheelRadius = 0.3f;

        [Header("Tyres")]
        [SerializeField, Min(0f)] private float _frictionCoefficient = 1f;
        [SerializeField, Min(0f)] private float _frontLateralStiffness = 400f;
        [SerializeField, Min(0f)] private float _rearLateralStiffness = 500f;
        [SerializeField, Min(0f)] private float _rollingResistance = 2f;
        [SerializeField, Min(0f)] private float _brakeForce = 500f;
        [SerializeField, Min(0f)] private float _handbrakeRollingResistance = 40f;

        private readonly WheelState[] _wheels = new WheelState[4];
        private Rigidbody _body;
        private Quaternion _frontLeftNeutral;
        private Quaternion _frontRightNeutral;
        private InputActionAsset _activeControls;
        private InputActionMap _kartMap;
        private InputAction _move;
        private InputAction _handbrake;

        public WheelState[] Wheels => _wheels;
        public float Speed => _body == null ? 0f : _body.velocity.magnitude;
        public float ForwardSpeed { get; private set; }
        public float EngineTorque { get; private set; }
        public bool HandbrakeActive { get; private set; }
        public KartEngine Engine => _engine;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.centerOfMass = _centerOfMass;

            if (_engine == null || _frontLeftWheel == null || _frontRightWheel == null
                || _rearLeftWheel == null || _rearRightWheel == null)
            {
                Debug.LogError("KartController requires four wheel points and a KartEngine.", this);
                enabled = false;
                return;
            }

            _frontLeftNeutral = _frontLeftWheel.localRotation;
            _frontRightNeutral = _frontRightWheel.localRotation;

            if (_controls != null)
            {
                _activeControls = Instantiate(_controls);
                _kartMap = _activeControls.FindActionMap("Kart");
                _move = _kartMap?.FindAction("Move");
                _handbrake = _kartMap?.FindAction("Handbrake");
            }

            if (_move == null || _handbrake == null)
            {
                Debug.LogError("KartController requires KartControls with Move and Handbrake actions.", this);
                enabled = false;
            }
        }

        private void OnEnable() => _kartMap?.Enable();

        private void OnDisable()
        {
            _kartMap?.Disable();
            HandbrakeActive = false;
        }

        private void OnDestroy()
        {
            if (_activeControls != null)
                Destroy(_activeControls);
        }

        private void FixedUpdate()
        {
            Vector2 move = _move.ReadValue<Vector2>();
            Quaternion steer = Quaternion.Euler(0f, _maxSteerAngle * Mathf.Clamp(move.x, -1f, 1f), 0f);
            _frontLeftWheel.localRotation = _frontLeftNeutral * steer;
            _frontRightWheel.localRotation = _frontRightNeutral * steer;
            HandbrakeActive = _handbrake.IsPressed();

            ForwardSpeed = Vector3.Dot(_body.velocity, transform.forward);
            float leftRearSpeed = Vector3.Dot(_body.GetPointVelocity(_rearLeftWheel.position), _rearLeftWheel.forward);
            float rightRearSpeed = Vector3.Dot(_body.GetPointVelocity(_rearRightWheel.position), _rearRightWheel.forward);
            float rearSpeed = (leftRearSpeed + rightRearSpeed) * 0.5f;
            EngineTorque = _engine.Simulate(Mathf.Clamp01(move.y), rearSpeed, _gearRatio, _wheelRadius, Time.fixedDeltaTime);

            float drivePerRearWheel = EngineTorque * _gearRatio * _drivetrainEfficiency / (2f * _wheelRadius);
            float brake = Mathf.Clamp01(-move.y);
            float halfWeight = _body.mass * Physics.gravity.magnitude * 0.5f;
            float frontLoad = halfWeight * _frontAxleShare;
            float rearLoad = halfWeight * (1f - _frontAxleShare);
            float rearStiffness = HandbrakeActive ? 0f : _rearLateralStiffness;
            float rearRolling = HandbrakeActive ? _handbrakeRollingResistance : _rollingResistance;

            ApplyWheelForces(FrontLeft, _frontLeftWheel, frontLoad, 0f, brake, _frontLateralStiffness, _rollingResistance);
            ApplyWheelForces(FrontRight, _frontRightWheel, frontLoad, 0f, brake, _frontLateralStiffness, _rollingResistance);
            ApplyWheelForces(RearLeft, _rearLeftWheel, rearLoad, drivePerRearWheel, brake, rearStiffness, rearRolling);
            ApplyWheelForces(RearRight, _rearRightWheel, rearLoad, drivePerRearWheel, brake, rearStiffness, rearRolling);
        }

        private void ApplyWheelForces(int index, Transform wheel, float normalLoad, float drive,
            float brake, float lateralStiffness, float rollingResistance)
        {
            Vector3 position = wheel.position;
            Vector3 forward = wheel.forward;
            Vector3 right = wheel.right;
            bool grounded = Physics.Raycast(position + Vector3.up * 0.18f, Vector3.down, out RaycastHit contact,
                0.36f, _groundLayers, QueryTriggerInteraction.Ignore) && contact.rigidbody != _body;
            if (grounded)
            {
                forward = Vector3.ProjectOnPlane(forward, contact.normal).normalized;
                right = Vector3.Cross(contact.normal, forward);
            }

            Vector3 velocity = _body.GetPointVelocity(position);
            float vLong = Vector3.Dot(velocity, forward);
            float vLat = Vector3.Dot(velocity, right);
            Vector2 force = Vector2.zero;
            if (grounded)
            {
                // Soften the brake near rest so it cannot push a stationary kart backwards.
                float braking = _brakeForce * brake * Mathf.Clamp(vLong, -1f, 1f);
                float fx = drive - rollingResistance * vLong - braking;
                float fy = -lateralStiffness * vLat;
                force = Vector2.ClampMagnitude(new Vector2(fx, fy), _frictionCoefficient * normalLoad);
                _body.AddForceAtPosition(forward * force.x + right * force.y, position, ForceMode.Force);
            }

            _wheels[index] = new WheelState { VLong = vLong, VLat = vLat, Fx = force.x, Fy = force.y };
        }
    }
}
