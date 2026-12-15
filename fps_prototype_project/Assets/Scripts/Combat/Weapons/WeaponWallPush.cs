using Unity.VisualScripting;
using UnityEngine;

namespace FPS
{
    public class WeaponWallPush : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] float _checkDistance = 1.2f;
        [SerializeField] float _checkRadius = 0.15f;
        [SerializeField] LayerMask _collisionMask = ~0;

        [Header("Push")]
        [SerializeField] float _maxPushBack = 0.75f;
        [SerializeField] Vector3 _maxPushRotation = new(-25f, 0f, 0f);
        [SerializeField] AnimationCurve _pushCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] float _smoothTime = 0.08f;

        [Header("Debug")]
        [SerializeField] bool _showDebugLine = true;
        [SerializeField] Vector3 _debugLineOffset = new(0.2f, -0.15f, 0f); // camera-local, so the line isn't edge-on to the camera
        [SerializeField] float _debugLineWidth = 0.01f;
        [SerializeField] Color _freeColor = Color.green;
        [SerializeField] Color _hitColor = Color.red;

        private Transform _cameraTransform;   // where the check starts (player camera)
        private Transform _weaponHolder;      // the object that gets pushed
        private Vector3 _basePosition;
        private Quaternion _baseRotation;
        private float _push;
        private float _pushVelocity;
        private LineRenderer _line;

        public float PushAmount => _push;

        private void Awake()
        {
            _cameraTransform = Camera.main.transform;
            _weaponHolder = transform;

            _basePosition = _weaponHolder.localPosition;
            _baseRotation = _weaponHolder.localRotation;

            CreateDebugLine();
        }

        private void LateUpdate()
        {
            float target = 0f;
            bool hasHit = Physics.SphereCast(_cameraTransform.position, _checkRadius, _cameraTransform.forward,
                out RaycastHit hit, _checkDistance, _collisionMask, QueryTriggerInteraction.Ignore);

            if (hasHit)
                target = 1f - Mathf.Clamp01(hit.distance / _checkDistance);

            _push = Mathf.SmoothDamp(_push, target, ref _pushVelocity, _smoothTime);

            float curved = _pushCurve.Evaluate(Mathf.Clamp01(_push));

            _weaponHolder.SetLocalPositionAndRotation(_basePosition + Vector3.back * (_maxPushBack * curved), _baseRotation * Quaternion.Euler(_maxPushRotation * curved));
            UpdateDebugLine(hasHit);
        }

        private void CreateDebugLine()
        {
            var go = new GameObject("WeaponWallPush_DebugLine");
            go.transform.SetParent(transform, false);

            _line = go.AddComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.positionCount = 2;
            _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _line.receiveShadows = false;
            _line.material = new Material(Shader.Find("Sprites/Default"));

            var _pos = Vector3.one * -12345;
            _line.SetPosition(0, _pos);
            _line.SetPosition(1, _pos);
        }

        private void UpdateDebugLine(bool hasHit)
        {
            _line.enabled = _showDebugLine;
            if (!_showDebugLine) return;

            Vector3 start = _cameraTransform.TransformPoint(_debugLineOffset);
            Vector3 end = start + _cameraTransform.forward * _checkDistance;

            _line.SetPosition(0, start);
            _line.SetPosition(1, end);
            _line.startWidth = _line.endWidth = _debugLineWidth;

            Color color = hasHit ? _hitColor : _freeColor;
            _line.startColor = _line.endColor = color;
        }
    }
}