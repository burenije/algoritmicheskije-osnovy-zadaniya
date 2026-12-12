using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneAutoLevel : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float returnGain = 8f;
        [SerializeField, Min(0f)] private float dampingGain = 3f;
        [SerializeField] private KeyCode toggleKey = KeyCode.L;

        private Rigidbody _body;

        /// <summary>Включён ли стабилизатор. Можно менять из HUD/кода.</summary>
        public bool Enabled { get; set; } = true;

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                Enabled = !Enabled;
        }

        private void FixedUpdate()
        {
            if (!Enabled) return;
            if (Vector3.Dot(transform.up, Vector3.up) <= 0f) return;

            Quaternion error = Quaternion.FromToRotation(transform.up, Vector3.up);
            error = Quaternion.Normalize(error);
            error.ToAngleAxis(out float angleDegrees, out Vector3 axis);
            if (angleDegrees > 180f) angleDegrees -= 360f;

            float angleRadians = angleDegrees * Mathf.Deg2Rad;
            Vector3 tiltVelocity = Vector3.ProjectOnPlane(
                _body.angularVelocity, transform.up);
            Vector3 correction = axis * (angleRadians * returnGain)
                                 - tiltVelocity * dampingGain;

            _body.AddTorque(correction, ForceMode.Acceleration);
        }
    }
}