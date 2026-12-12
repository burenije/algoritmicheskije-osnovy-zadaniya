using UnityEngine;

namespace SimulationCourse
{
    public class CannonController : MonoBehaviour
    {
        [Header("Пушка")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private Transform _gunPivot; // Сюда перетащи where_gun_rotates
        [SerializeField] private TrajectoryRenderer _trajectory;
        [SerializeField] private GameObject _projectilePrefab;
        [SerializeField, Min(0f)] private float _muzzleSpeed = 35f;
        
        [Header("Настройки ствола")]
        [SerializeField] private float _elevationSpeed = 30f;
        [SerializeField] private float _minPitch = -10f;
        [SerializeField] private float _maxPitch = 60f;

        [Header("Параметры снаряда")]
        [SerializeField] private Vector2 _massRange = new Vector2(2f, 6f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.1f, 0.2f);

        [Header("Колёса (WheelColliders)")]
        [SerializeField] private WheelCollider _wheelFL;
        [SerializeField] private WheelCollider _wheelFR;
        [SerializeField] private WheelCollider _wheelBL;
        [SerializeField] private WheelCollider _wheelBR;

        [Header("Визуальные колёса (Transforms)")]
        [SerializeField] private Transform _visualFL;
        [SerializeField] private Transform _visualFR;
        [SerializeField] private Transform _visualBL;
        [SerializeField] private Transform _visualBR;

        [Header("Настройки движения")]
        [SerializeField] private float _maxMotorTorque = 2000f;
        [SerializeField] private float _maxSteeringAngle = 30f;
        [SerializeField] private float _maxBrakeTorque = 3000f;
        [SerializeField] private float _idleBrakeTorque = 300f; // Торможение, когда газ отпущен

        private float _nextMass;
        private float _nextRadius;
        private Rigidbody _rb;

        // Ввод
        private float _motorInput;
        private float _steeringInput;
        private float _currentPitch;
        private bool _isBraking;

        private void Start()
        {
            _rb = GetComponent<Rigidbody>();
            RollNextParams();

            // Запоминаем начальный угол ствола
            if (_gunPivot != null)
                _currentPitch = _gunPivot.localEulerAngles.x;
        }

        private void Update()
        {
            // 1. Считываем ввод для машины и пушки
            HandleCarInput();
            HandleGunElevation();

            // 2. Обновляем визуал колёс
            UpdateWheelVisual(_wheelFL, _visualFL);
            UpdateWheelVisual(_wheelFR, _visualFR);
            UpdateWheelVisual(_wheelBL, _visualBL);
            UpdateWheelVisual(_wheelBR, _visualBR);

            // 3. Рисуем траекторию и стреляем
            DrawPreview();
            if (Input.GetKeyDown(KeyCode.Space))
                Fire();
        }

        private void FixedUpdate()
        {
            ApplyCarPhysics();
        }

        private void HandleCarInput()
        {
            _motorInput = 0f;
            _steeringInput = 0f;
            _isBraking = false;

            if (Input.GetKey(KeyCode.W)) _motorInput = 1f;
            if (Input.GetKey(KeyCode.S)) _motorInput = -1f;

            if (Input.GetKey(KeyCode.D)) _steeringInput = 1f;
            if (Input.GetKey(KeyCode.A)) _steeringInput = -1f;

            // Если едем вперед и жмем S (или наоборот) - это тормоз
            float localZVelocity = transform.InverseTransformDirection(_rb.velocity).z;
            if ((localZVelocity > 0.1f && _motorInput < 0) || (localZVelocity < -0.1f && _motorInput > 0))
            {
                _isBraking = true;
                _motorInput = 0f;
            }
        }

        private void HandleGunElevation()
        {
            if (_gunPivot == null) return;

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                // Крутим ствол
                _currentPitch -= scroll * _elevationSpeed * Time.deltaTime * 10f; // Умножаем на 100 для чувствительности
                
                // Ограничиваем угол, чтобы ствол не улетел в небо или в землю
                _currentPitch = Mathf.Clamp(_currentPitch, _minPitch, _maxPitch);
                
                // Применяем поворот (сохраняя текущий поворот по Y и Z)
                Vector3 currentEuler = _gunPivot.localEulerAngles;
                _gunPivot.localEulerAngles = new Vector3(_currentPitch, currentEuler.y, currentEuler.z);
            }
        }

        private void ApplyCarPhysics()
        {
            float motor = _maxMotorTorque * _motorInput;
            float steering = _maxSteeringAngle * _steeringInput;

            // Логика тормозов
            float currentBrake = 0f;
            if (_isBraking)
            {
                currentBrake = _maxBrakeTorque; // Если жмем в противоположную сторону - жесткий тормоз
            }
            else if (Mathf.Abs(_motorInput) < 0.1f)
            {
                currentBrake = _idleBrakeTorque; // Если отпустили педали - плавное затухание (трение)
            }

            _wheelFL.steerAngle = steering;
            _wheelFR.steerAngle = steering;

            _wheelBL.motorTorque = motor;
            _wheelBR.motorTorque = motor;

            _wheelFL.brakeTorque = currentBrake;
            _wheelFR.brakeTorque = currentBrake;
            _wheelBL.brakeTorque = currentBrake;
            _wheelBR.brakeTorque = currentBrake;
        }

        private void UpdateWheelVisual(WheelCollider collider, Transform visual)
        {
            if (visual == null || collider == null) return;
            collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            visual.position = pos;
            visual.rotation = rot;
        }

        private void DrawPreview()
        {
            Vector3 v0 = _muzzle.forward * _muzzleSpeed;
            _trajectory.Draw(_muzzle.position, v0, _nextMass, _nextRadius);
        }

        private void Fire()
        {
            Vector3 v0 = _muzzle.forward * _muzzleSpeed;
            GameObject core = Instantiate(_projectilePrefab, _muzzle.position, Quaternion.identity);
            var drag = core.GetComponent<QuadraticDrag>();
            
            drag.SetPhysicalParams(
                _nextMass,
                _nextRadius,
                _trajectory.DragCoefficient,
                _trajectory.AirDensity,
                _trajectory.Wind,
                v0);

            RollNextParams();
        }

        private void RollNextParams()
        {
            _nextMass = Random.Range(_massRange.x, _massRange.y);
            _nextRadius = Random.Range(_radiusRange.x, _radiusRange.y);
        }
    }
}