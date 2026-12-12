using UnityEngine;

namespace SimulationCourse
{
    public class CameraFollor : MonoBehaviour
    {
        [Header("Цель")]
        [SerializeField] private Transform _target; // Сюда перетащи PlayerCar

        [Header("Настройки позиции")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 5f, -10f); // Смещение назад и вверх
        [SerializeField] private float _smoothTime = 0.3f; // Время сглаживания (чем больше, тем сильнее задержка)

        [Header("Настройки поворота")]
        [SerializeField] private bool _lookAtTarget = true;
        [SerializeField] private float _lookHeight = 2f; // На какой высоте от машины смотрит камера

        private Vector3 _velocity = Vector3.zero;

        private void LateUpdate()
        {
            if (_target == null) return;

            // 1. Вычисляем идеальную позицию камеры (сзади и сверху машины)
            Vector3 targetPosition = _target.position + _target.rotation * _offset;

            // 2. Плавно двигаем камеру к этой позиции с задержкой
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, _smoothTime);

            // 3. Плавно поворачиваем камеру, чтобы она смотрела на машину
            if (_lookAtTarget)
            {
                Vector3 lookTarget = _target.position + Vector3.up * _lookHeight;
                Quaternion targetRotation = Quaternion.LookRotation(lookTarget - transform.position);
                
                // Используем Slerp для плавного поворота
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
    }
}