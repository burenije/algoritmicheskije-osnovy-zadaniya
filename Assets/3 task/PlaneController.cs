using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlaneController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset controls;
        [SerializeField] private AeroSurface leftWing;
        [SerializeField] private AeroSurface rightWing;
        [SerializeField] private AeroSurface elevator;
        [SerializeField] private AeroSurface rudder;
        [SerializeField] private PlaneEngine engine;

        [Header("Rigidbody")]
        [SerializeField, Range(300f, 600f)] private float mass = 500f;
        [SerializeField, Range(0.02f, 0.2f)] private float linearDamping = 0.02f;
        [SerializeField, Range(0.02f, 0.2f)] private float angularDamping = 0.12f;
        [SerializeField] private Vector3 centerOfMass = Vector3.zero;
        [SerializeField] private Vector3 inertiaTensor = new Vector3(2000f, 2500f, 1500f);

        [Header("Controls")]
        [SerializeField, Min(0.01f)] private float throttleRate = 0.5f;

        private InputActionAsset activeControls;
        private InputActionMap planeMap;
        private InputAction pitch;
        private InputAction roll;
        private InputAction yaw;
        private InputAction throttle;

        public float ThrottleLevel { get; private set; }
        public bool HasKeyboard => Keyboard.current != null;

        private void Awake()
        {
            Rigidbody body = GetComponent<Rigidbody>();
            body.mass = mass;
            body.drag = linearDamping;
            body.angularDrag = angularDamping;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.centerOfMass = centerOfMass;
            body.inertiaTensorRotation = Quaternion.identity;
            body.inertiaTensor = inertiaTensor;

            if (leftWing == null || rightWing == null || elevator == null || rudder == null || engine == null)
            {
                Debug.LogError("Assign the four AeroSurface components and the Engine to PlaneController.", this);
                enabled = false;
                return;
            }

            if (controls != null)
            {
                activeControls = Instantiate(controls);
                planeMap = activeControls.FindActionMap("Plane");
                pitch = planeMap?.FindAction("Pitch");
                roll = planeMap?.FindAction("Roll");
                yaw = planeMap?.FindAction("Yaw");
                throttle = planeMap?.FindAction("Throttle");
            }

            if (pitch == null || roll == null || yaw == null || throttle == null)
            {
                Debug.LogError("Assign PlaneControls with the Plane/Pitch, Roll, Yaw and Throttle actions.", this);
                enabled = false;
            }
        }

        private void OnEnable() => planeMap?.Enable();

        private void OnDisable()
        {
            planeMap?.Disable();
            if (leftWing != null) leftWing.Deflection = 0f;
            if (rightWing != null) rightWing.Deflection = 0f;
            if (elevator != null) elevator.Deflection = 0f;
            if (rudder != null) rudder.Deflection = 0f;
            if (engine != null) engine.Throttle = 0f;
            ThrottleLevel = 0f;
        }

        private void OnDestroy()
        {
            if (activeControls != null)
                Destroy(activeControls);
        }

        private void FixedUpdate()
        {
            float rollInput = roll.ReadValue<float>();
            leftWing.Deflection = rollInput;
            rightWing.Deflection = -rollInput;
            elevator.Deflection = -pitch.ReadValue<float>();
            rudder.Deflection = yaw.ReadValue<float>();

            ThrottleLevel = Mathf.Clamp01(ThrottleLevel
                + throttle.ReadValue<float>() * throttleRate * Time.fixedDeltaTime);
            engine.Throttle = ThrottleLevel;
        }
    }
}
