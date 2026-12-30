using Unity.Behavior;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class EnemyDetector : MonoBehaviour
    {
        [SerializeField] Transform eyes;
        [SerializeField] float viewDistance = 25f;
        [SerializeField, Range(0, 180)] float viewAngle = 100f;
        [SerializeField] LayerMask targetMask;     // only the Targetable layer
        [SerializeField] LayerMask obstacleMask;   // walls/props only, NOT targets
        [SerializeField] float checkInterval = 0.15f;

        //[Header("// BEHAVIOUR GRAPH")]
        //[SerializeField] string _targetVariableName = "EnemyTarget";

        private int myFaction = 1;
        private readonly Collider[] hits = new Collider[16];   // preallocated, no GC
        private float nextCheck, cosHalfFov;
        private BehaviorGraphAgent _graphAgent = null;

        public Targetable CurrentTarget { get; private set; }

        public event UnityAction<Targetable> OnDetect = null;

        private void Awake()
        {
            cosHalfFov = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
            _graphAgent = GetComponent<BehaviorGraphAgent>();
        }

        private void Start()
        {
            var _entity = transform.root.GetComponent<AbstractEntity>();
            myFaction = _entity.Faction;
        }

        private void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + checkInterval + Random.Range(0f, 0.05f);

            if (CurrentTarget != null) return;

            CurrentTarget = FindBestTarget();

            if (CurrentTarget != null)
            {
                SetCurrentTarget(CurrentTarget);
                OnDetect?.Invoke(CurrentTarget);
            }
        }

        Targetable FindBestTarget()
        {
            Vector3 origin = eyes.position;
            int count = Physics.OverlapSphereNonAlloc(origin, viewDistance, hits, targetMask, QueryTriggerInteraction.Ignore);
            Targetable best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < count; i++)
            {
                if (!hits[i].TryGetComponent(out Targetable t)) continue;
                if (t.Faction == myFaction || t.transform == transform) continue;

                Vector3 toTarget = t.GetPoint(0) - origin;
                float sqr = toTarget.sqrMagnitude;

                // Angle
                if (Vector3.Dot(eyes.forward, toTarget * (1f / Mathf.Sqrt(sqr))) < cosHalfFov) continue;

                // Score first (cheap), so we only raycast if it could beat the current best
                float score = t.Priority / (1f + sqr);
                if (score <= bestScore) continue;

                // Occlusion (most expensive, done last)
                if (!IsVisible(origin, t)) continue;

                best = t;
                bestScore = score;
            }
            return best;
        }

        bool IsVisible(Vector3 origin, Targetable t)
        {
            for (int p = 0; p < t.PointCount; p++)
                if (!Physics.Linecast(origin, t.GetPoint(p), obstacleMask, QueryTriggerInteraction.Ignore))
                    return true;
            return false;
        }

        public bool IsCurrentTargetVisible()
        {
            return IsVisible(eyes.position, CurrentTarget);
        }

        public void SetCurrentTarget(Targetable _t)
        {
            CurrentTarget = _t;
            SetGraphVariable();
        }

        private void SetGraphVariable()
        {
            _graphAgent.SetVariableValue(AiVariableNames.ENEMY_TARGET, CurrentTarget.transform);
        }

        internal Node.Status UpdateDetector()
        {
            return CurrentTarget ? Node.Status.Success : Node.Status.Failure;
        }

        internal bool HasTarget()
        {
            return CurrentTarget != null;
        }
    }
}
