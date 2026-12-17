using UnityEngine;

public class HitVfxHolder : MonoBehaviour
{
    [SerializeField] ParticleSystem _prefab = null;
    [SerializeField] bool _isBlocked = false;

    public ParticleSystem Prefab { get => _prefab; }
    public bool IsBlocked { get => _isBlocked; }
}
