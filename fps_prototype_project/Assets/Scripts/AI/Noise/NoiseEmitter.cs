using UnityEngine;

namespace FPS
{
    public class NoiseEmitter : MonoBehaviour
    {
        [SerializeField] protected GameObject _source = null;
        [SerializeField] protected float _radius = 10f;

        public virtual void EmitNoise(Vector3 position)
        {
            NoiseSystem.EmitNoise(position, _radius, _source);
        }
    }
}
