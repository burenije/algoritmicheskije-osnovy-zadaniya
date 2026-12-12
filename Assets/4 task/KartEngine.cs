using UnityEngine;

namespace SimulationCourse
{
    [DisallowMultipleComponent]
    public sealed class KartEngine : MonoBehaviour
    {
        private const float RpmToRadians = 2f * Mathf.PI / 60f;

        [Tooltip("X: обороты в об/мин. Y: момент в Н·м при полном газе.")]
        [SerializeField] private AnimationCurve _torqueCurve = new AnimationCurve(
            new Keyframe(0f, 8f),
            new Keyframe(1200f, 10f),
            new Keyframe(2600f, 16f),
            new Keyframe(4200f, 18f),
            new Keyframe(5500f, 16f),
            new Keyframe(6800f, 12f),
            new Keyframe(7200f, 8f));

        [SerializeField, Min(300f)] private float _idleRpm = 1200f;
        [SerializeField, Min(600f)] private float _maxRpm = 7200f;
        [SerializeField, Range(0.6f, 0.98f)] private float _limiterStart = 0.91f;
        [SerializeField, Min(0.01f)] private float _flywheelInertia = 0.12f;
        [SerializeField, Min(0.01f)] private float _throttleResponse = 4f;
        [SerializeField, Min(0f)] private float _internalFriction = 0.6f;
        [SerializeField, Min(0f)] private float _speedFriction = 0.0018f;
        [SerializeField, Min(0.01f)] private float _coupling = 0.48f;

        private float _omega;
        private float _throttle;

        public float CurrentRpm => _omega / RpmToRadians;
        public float MaxRpm => _maxRpm;
        public float CombustionTorque { get; private set; }
        public bool LimiterActive => CurrentRpm >= _limiterStart * _maxRpm;

        private void Awake() => _omega = Mathf.Min(_idleRpm, _maxRpm) * RpmToRadians;

        public float Simulate(float throttle, float drivenWheelSpeed, float gearRatio, float wheelRadius, float dt)
        {
            _throttle = Mathf.MoveTowards(_throttle, Mathf.Clamp01(throttle), _throttleResponse * dt);

            float maxOmega = _maxRpm * RpmToRadians;
            float wheelOmega = Mathf.Max(0f, drivenWheelSpeed) * gearRatio / wheelRadius;
            float floor = Mathf.Min(maxOmega, Mathf.Max(_idleRpm * RpmToRadians, wheelOmega));
            _omega = Mathf.Max(_omega, floor);

            float limiter = 1f - Mathf.InverseLerp(_limiterStart * _maxRpm, _maxRpm, CurrentRpm);
            CombustionTorque = _throttle * limiter * Mathf.Max(0f, _torqueCurve.Evaluate(CurrentRpm));
            float friction = _internalFriction + _speedFriction * _omega;

            // The coupling transmits torque when the engine runs ahead of the axle.
            // Limit the load to the torque the engine and flywheel can supply this step.
            float speedDifference = _omega - floor;
            float requestedLoad = _coupling * speedDifference * Mathf.Clamp01(4f * _throttle);
            float availableLoad = CombustionTorque - friction + speedDifference * _flywheelInertia / dt;
            float load = Mathf.Min(requestedLoad, Mathf.Max(0f, availableLoad));
            _omega += (CombustionTorque - friction - load) * dt / _flywheelInertia;
            _omega = Mathf.Clamp(_omega, floor, maxOmega);
            return load;
        }

        private void OnValidate() => _maxRpm = Mathf.Max(_idleRpm + 100f, _maxRpm);
    }
}
