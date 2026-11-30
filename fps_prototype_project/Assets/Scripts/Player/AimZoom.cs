using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FPS
{
    public class AimZoom : MonoBehaviour
    {
        [SerializeField] CinemachineCamera _cam;
        [SerializeField] PlayerInputReader _input = null;
        [SerializeField, Range(0.1f, 1f)] float _zoomMultiplier = 0.5f;
        [SerializeField, Min(0.01f)] float _zoomTime = 0.15f; // seconds for a full zoom in/out
        [SerializeField] AnimationCurve _zoomCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Sensitivity")]
        [SerializeField, Range(0.05f, 1f)] float _aimSensitivityMultiplier = 0.5f; // look sensitivity at full zoom

        private Camera _weaponCam;
        private float _normalFov;
        private float _aimFov;
        private float _weaponNormalFov;
        private float _weaponAimFov;
        private float _progress;       // 0 = normal FOV, 1 = fully zoomed
        private float _curvedProgress; // same, after the curve

        // 1 when not zoomed, _aimSensitivityMultiplier when fully zoomed
        public float SensitivityMultiplier => Mathf.LerpUnclamped(1f, _aimSensitivityMultiplier, _curvedProgress);

        private void Awake()
        {
            Camera mainCam = Camera.main;
            var data = mainCam.GetUniversalAdditionalCameraData();
            var stack = data.cameraStack;
            _weaponCam = stack[0];

            _normalFov = _cam.Lens.FieldOfView;
            _aimFov = _normalFov * _zoomMultiplier;
            _weaponNormalFov = _weaponCam.fieldOfView;
            _weaponAimFov = _weaponNormalFov * _zoomMultiplier;
        }

        private void Update()
        {
            float targetProgress = _input.Aim.IsPressed() ? 1f : 0f;
            _progress = Mathf.MoveTowards(_progress, targetProgress, Time.deltaTime / _zoomTime);

            _curvedProgress = _zoomCurve.Evaluate(_progress);
            _cam.Lens.FieldOfView = Mathf.LerpUnclamped(_normalFov, _aimFov, _curvedProgress);
            _weaponCam.fieldOfView = Mathf.LerpUnclamped(_weaponNormalFov, _weaponAimFov, _curvedProgress);
        }
    }
}