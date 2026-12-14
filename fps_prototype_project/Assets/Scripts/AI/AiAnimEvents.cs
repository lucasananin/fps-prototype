using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class AiAnimEvents : MonoBehaviour
    {
        [SerializeField] UnityEvent OnBeginSweep = null;
        [SerializeField] UnityEvent OnEndSweep = null;

        public void BeginSweep() => OnBeginSweep?.Invoke();
        public void EndSweep() => OnEndSweep?.Invoke();
    }
}
