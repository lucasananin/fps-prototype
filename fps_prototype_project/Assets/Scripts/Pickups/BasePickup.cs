using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class BasePickup : AbstractTrigger
    {
        [Header("// PICKUP - PROPERTIES")]
        [SerializeField] protected Color _color = default;

        public static event UnityAction<PickupInfo> OnCollected = null;

        public void RaiseEvent(PickupInfo info)
        {
            OnCollected?.Invoke(info);
        }

        public int ConvertPercentToValue(int percent, int maxAmount)
        {
            var value = (percent / maxAmount * 1f) * 100f;
            return Mathf.RoundToInt(value);
        }
    }

    [System.Serializable]
    public class PickupInfo
    {
        public string text = null;
        public Color color = default;

        public PickupInfo(string text, Color color)
        {
            this.text = text;
            this.color = color;
        }
    }
}
