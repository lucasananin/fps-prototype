using lutilities.UI;
using UnityEngine;

namespace FPS
{
    public class PlayerHurtView : CanvasView
    {
        private void OnEnable()
        {
            PlayerHealth.OnHurt += Play;
        }

        private void OnDisable()
        {
            PlayerHealth.OnHurt -= Play;
        }

        private void Play()
        {
            //InstantShow();
            //Hide();
            ShowAndHide();
        }
    }
}
