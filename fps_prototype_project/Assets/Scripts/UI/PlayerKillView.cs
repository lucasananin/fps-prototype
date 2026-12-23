using lutilities.UI;
using UnityEngine;

namespace FPS
{
    public class PlayerKillView : CanvasView
    {
        private void OnEnable()
        {
            AiHealth.OnAnyDead += TryPlay;
        }

        private void OnDisable()
        {
            AiHealth.OnAnyDead -= TryPlay;
        }

        private void TryPlay(AiHealth arg0)
        {
            if (arg0.CompareFaction(1))
            {
                Play();
            }
        }

        private void Play()
        {
            ShowAndHide();
        }
    }
}
