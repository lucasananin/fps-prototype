using lutilities.TagCollections;
using UnityEngine;

namespace FPS
{
    public abstract class AbstractEntitySO : ScriptableObject
    {
        [SerializeField, Range(0, 9)] protected int _faction = 0;
        //[SerializeField] protected TagCollection _damageableTags = null;
        //[SerializeField] protected TagCollection _opponentTags = null;

        public int Faction { get => _faction; }
        //public TagCollection DamageableTags { get => _damageableTags; }
        //public TagCollection OpponentTags { get => _opponentTags; }
    }
}