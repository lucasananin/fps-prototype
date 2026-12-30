using System;
using UnityEngine;

namespace FPS
{
    public static class NoiseSystem
    {
        public static event Action<NoiseInfo> OnNoiseEmitted;

        public static void EmitNoise(Vector3 position, float radius, GameObject source = null)
        {
            if (radius <= 0f) return;

            var noise = new NoiseInfo(position, radius, source);
            OnNoiseEmitted?.Invoke(noise);
        }
    }
}