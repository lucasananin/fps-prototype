using UnityEngine;

namespace FPS
{
    public class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] PlayerInputReader _input = null;
        [SerializeField] Light _light = null;

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputReader>();
            }
        }

        private void Start()
        {
            _light.enabled = false;
        }

        private void OnEnable()
        {
            _input.OnFlashlightPerformed += ToggleFlashlight;
        }

        private void OnDisable()
        {
            _input.OnFlashlightPerformed -= ToggleFlashlight;
        }

        private void ToggleFlashlight()
        {
            _light.enabled = !_light.enabled;
        }
    }
}
