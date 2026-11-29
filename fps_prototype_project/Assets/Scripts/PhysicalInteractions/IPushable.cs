namespace FPS
{
    /// <summary>
    /// Anything the player can push. Implemented by PushableObject (Rigidbody)
    /// and ArcadePushable (no Rigidbody).
    /// </summary>
    public interface IPushable
    {
        bool IgnoreFromAbove { get; }

        void Push(UnityEngine.Vector3 pushDirection, float playerSpeed, UnityEngine.Vector3 contactPoint);
    }
}