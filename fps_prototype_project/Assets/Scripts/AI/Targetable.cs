using UnityEngine;

namespace FPS
{
    public class Targetable : MonoBehaviour
    {
        [SerializeField] Transform[] sightPoints;   // head, chest, etc. If empty, falls back to transform
        [SerializeField] float priority = 1f;       // optional: player > decoy > others

        private int faction;               // e.g. 0 = player team, 1 = enemies

        public Vector3 GetPoint(int i) => sightPoints != null && sightPoints.Length > 0 ? sightPoints[i].position : transform.position;
        public int PointCount => sightPoints != null && sightPoints.Length > 0 ? sightPoints.Length : 1;
        public int Faction { get => faction; }
        public float Priority { get => priority; }

        private void Start()
        {
            var _entity = transform.root.GetComponent<AbstractEntity>();
            faction = _entity.Faction;
        }
    }
}
