using UnityEngine;

namespace SimulationCourse
{
    public class GateTouchDetector : MonoBehaviour
    {
        [Tooltip("Перетащи сюда корень дрона (объект Drone)")]
        [SerializeField] private Rigidbody _droneBody;

        private bool _isTouched = false;
        private Renderer[] _renderers;

        private void Start()
        {
            _renderers = GetComponentsInChildren<Renderer>();

            if (_droneBody != null)
            {
                // Ищем на дроне компонент-ловушку. Если его нет - создаем.
                var hitbox = _droneBody.GetComponent<DroneHitbox>();
                if (hitbox == null)
                {
                    hitbox = _droneBody.gameObject.AddComponent<DroneHitbox>();
                }
                
                // Подписываемся на событие
                hitbox.OnHit += OnDroneHit;
            }
        }

        // В событие приходит Collision (физические данные удара)
        private void OnDroneHit(Collision collision)
        {
            if (_isTouched) return;

            // Проверяем: тот объект, во который врезался дрон — это Я (эта конкретная рамка) или моя перекладина?
            bool hitMe = false;
            
            // Проходимся по родителям объекта, в который врезались
            Transform t = collision.transform;
            while (t != null)
            {
                if (t.gameObject == this.gameObject)
                {
                    hitMe = true;
                    break;
                }
                t = t.parent;
            }

            if (hitMe)
            {
                _isTouched = true;
                SetColor(Color.red);
            }
        }

        public void SetColor(Color color)
        {
            foreach (var rend in _renderers) rend.material.color = color;
        }
    }

    // Вспомогательный класс на дроне
    public class DroneHitbox : MonoBehaviour
    {
        public System.Action<Collision> OnHit;

        private void OnCollisionEnter(Collision collision)
        {
            // Передаем физическое событие со всеми данными
            OnHit?.Invoke(collision);
        }
    }
}