using UnityEngine;

namespace FPS
{
    public class JumpPad : MonoBehaviour
    {
        [Header("Jump Settings")]
        [SerializeField] private float _launchHeight = 8f;

        [Header("Detection")]
        [SerializeField] private string _playerTag = "Player";

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(_playerTag))
                return;

            if (!other.TryGetComponent<PlayerMovement>(out var playerMovement))
                playerMovement = other.GetComponentInParent<PlayerMovement>();

            if (playerMovement == null)
                return;

            playerMovement.Launch(_launchHeight);
        }
    }
}