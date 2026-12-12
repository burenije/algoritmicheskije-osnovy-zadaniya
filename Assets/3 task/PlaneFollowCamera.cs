using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Camera))]
    public sealed class PlaneFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(1f)] private float distance = 14f;
        [SerializeField, Min(0.1f)] private float height = 5f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.18f;

        private Vector3 flatForward = Vector3.forward;
        private Vector3 followVelocity;

        private void Start()
        {
            if (target == null)
                return;

            UpdateHeading();
            transform.position = DesiredPosition();
            AimAtAircraft();
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            UpdateHeading();
            transform.position = Vector3.SmoothDamp(transform.position, DesiredPosition(),
                ref followVelocity, smoothTime);
            AimAtAircraft();
        }

        private void UpdateHeading()
        {
            Vector3 forward = Vector3.ProjectOnPlane(target.forward, Vector3.up);
            if (forward.sqrMagnitude > 0.01f)
                flatForward = forward.normalized;
        }

        private Vector3 DesiredPosition() => target.position - flatForward * distance + Vector3.up * height;

        private void AimAtAircraft()
        {
            Vector3 lookPoint = target.position + flatForward * 3f + Vector3.up * 0.5f;
            transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        }
    }
}
