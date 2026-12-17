using UnityEngine;

namespace FPS
{
    public class PlayerDamageableCollider : MonoBehaviour
    {
        private CharacterController _controller = null;
        private CapsuleCollider _collider = null;

        private void Awake()
        {
            _controller = transform.root.GetComponent<CharacterController>();
            _collider = GetComponent<CapsuleCollider>();
        }

        private void LateUpdate()
        {
            _collider.center = _controller.center;
            _collider.radius = _controller.radius;
            _collider.height = _controller.height;
        }
    }
}
