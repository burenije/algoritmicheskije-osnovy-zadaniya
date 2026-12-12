using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneManualAttitude : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float pitchAcceleration = 4f;
        [SerializeField, Min(0f)] private float rollAcceleration = 4f;
        [SerializeField, Min(0f)] private float yawAcceleration = 2f;

        private Rigidbody _body;

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            float pitch = (Input.GetKey(KeyCode.W) ? 1f : 0f)
                          - (Input.GetKey(KeyCode.S) ? 1f : 0f);
            float roll = (Input.GetKey(KeyCode.A) ? 1f : 0f)
                         - (Input.GetKey(KeyCode.D) ? 1f : 0f);
            float yaw = (Input.GetKey(KeyCode.E) ? 1f : 0f)
                        - (Input.GetKey(KeyCode.Q) ? 1f : 0f);

            Vector3 angularAcceleration = new Vector3(
                pitch * pitchAcceleration,
                yaw * yawAcceleration,
                roll * rollAcceleration);
            _body.AddRelativeTorque(angularAcceleration, ForceMode.Acceleration);
        }
    }
}