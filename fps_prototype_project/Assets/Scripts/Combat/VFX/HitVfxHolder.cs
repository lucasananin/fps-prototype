using UnityEngine;

public class HitVfxHolder : MonoBehaviour
{
    [SerializeField] ParticleSystem _prefab = null;
    //[SerializeField] GameObject _decalPrefab = null;
    [SerializeField] bool _isBlocked = false;

    public ParticleSystem Prefab { get => _prefab; }
    //public GameObject DecalPrefab { get => _decalPrefab; }
    public bool IsBlocked { get => _isBlocked; }
}
