using UnityEngine;

namespace FPS
{
    public class NoiseEmitter : MonoBehaviour
    {
        [SerializeField] GameObject _source = null;
        [SerializeField] AbstractEntity _entity = null;
        [SerializeField] float _radius = 10f;

        public virtual void ProduceNoise()
        {
            NoiseSystem.EmitNoise(_source.transform.position, _radius, _source);
        }
    }
}
