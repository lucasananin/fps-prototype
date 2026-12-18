using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HitVfxHolder : MonoBehaviour
{
    [SerializeField] ParticleSystem _particlePrefab = null;
    [SerializeField] DecalProjector _decalPrefab = null;
    [Space]
    [SerializeField] bool _canSpawn = true;
    [SerializeField] bool _useDecal = false;

    public ParticleSystem ParticlePrefab { get => _particlePrefab; }
    public DecalProjector DecalPrefab { get => _decalPrefab; }
    public bool CanSpawn { get => _canSpawn; }
    public bool UseDecal { get => _useDecal; }
}
