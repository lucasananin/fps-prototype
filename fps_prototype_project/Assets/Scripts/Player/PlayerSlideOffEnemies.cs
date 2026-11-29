using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Attach to the player. If the player lands on (or stands on) something in the
    /// chosen layers, such as an enemy's head, they get pushed horizontally away from its center.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerSlideOffEnemies : MonoBehaviour
    {
        [Tooltip("Layers the player must not be able to stand on (e.g. an 'Enemy' layer).")]
        [SerializeField] private LayerMask _slideOffLayers;
        [SerializeField, Min(0f)] private float _slideSpeed = 6f;
        [Tooltip("How upward-facing the touched surface must be to count as 'standing on it'. 0 = any, 1 = perfectly flat only.")]
        [SerializeField, Range(0f, 1f)] private float _minSurfaceNormalY = 0.3f;

        private CharacterController _controller;
        private Vector3 _pendingSlide;
        private bool _hasPendingSlide;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        // Called by Unity while CharacterController.Move() runs (PlayerMovement's Move).
        // Calling Move from inside this callback isn't safe, so we only record the slide.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (((1 << hit.gameObject.layer) & _slideOffLayers) == 0)
            {
                return;
            }

            // Only care about surfaces we're standing on, not walls we bump into.
            if (hit.normal.y < _minSurfaceNormalY)
            {
                return;
            }

            Vector3 away = transform.position - hit.collider.bounds.center;
            away.y = 0f;

            if (away.sqrMagnitude < 0.0001f)
            {
                // Perfectly centered on top: pick any direction.
                Vector2 random = Random.insideUnitCircle;
                away = new Vector3(random.x, 0f, random.y);
            }

            _pendingSlide = away.normalized;
            _hasPendingSlide = true;
        }

        // Runs before PlayerMovement (order 0), applying the slide recorded last frame.
        private void Update()
        {
            if (!_hasPendingSlide)
            {
                return;
            }

            _hasPendingSlide = false;
            _controller.Move(_pendingSlide * (_slideSpeed * Time.deltaTime));
        }
    }
}