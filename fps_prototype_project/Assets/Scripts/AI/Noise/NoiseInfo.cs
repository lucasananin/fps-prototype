using UnityEngine;

namespace FPS
{
    public class NoiseInfo
    {
        public GameObject Source { get; }
        public Vector3 Position { get; }
        public float Radius { get; }

        public NoiseInfo(Vector3 position, float radius, GameObject source)
        {
            Position = position;
            Radius = radius;
            Source = source;
        }
    }
}
