using UnityEngine;

namespace FPS
{
    public class NoiseEmitter : MonoBehaviour
    {
        [SerializeField] protected GameObject _source = null;
        [SerializeField] protected float _radius = 10f;

        public virtual void EmitNoise()
        {
            NoiseSystem.EmitNoise(_source.transform.position, _radius, _source);
        }
    }
}
