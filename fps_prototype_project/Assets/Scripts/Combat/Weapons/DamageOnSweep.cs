using System.Collections.Generic;
using FPS;
using UnityEngine;

namespace lutilities.Damage
{
    /// <summary>
    /// Sweep-based melee damage. Instead of relying on a trigger collider (which can tunnel
    /// through targets on fast swings), it casts a sphere between each sweep point's position
    /// last frame and its position this frame.
    ///
    /// Usage: place Transforms along the weapon (e.g. base, middle, tip) and assign them to
    /// Sweep Points. Call BeginSweep() / EndSweep() from animation events.
    /// No collider or Rigidbody is needed on the weapon.
    /// </summary>
    public class DamageOnSweep : MonoBehaviour, IGraphResettable
    {
        private const int BufferSize = 16;
        private const float MinSweepDistance = 0.0001f;

        [SerializeField] WeaponSO _so = null;

        [Header("Source")]
        [SerializeField] private GameObject _instigator;

        [Header("Sweep")]
        [Tooltip("Transforms along the weapon (base to tip). Each one is swept every frame.")]
        [SerializeField] private Transform[] _sweepPoints;
        [SerializeField, Min(0.01f)] private float _radius = 0.1f;
        [SerializeField] private LayerMask _hitLayers = ~0;
        [SerializeField] private bool _ignoreOwnHierarchy = true;

        [Header("Debug")]
        [SerializeField] private bool _drawGizmos = true;

        private readonly HashSet<AbstractHealth> _hitTargets = new();
        private readonly RaycastHit[] _castBuffer = new RaycastHit[BufferSize];
        private readonly Collider[] _overlapBuffer = new Collider[BufferSize];

        private Vector3[] _previousPositions;
        private bool _isSweeping;

        public bool IsSweeping => _isSweeping;

        private void Awake()
        {
            if (_instigator == null)
                _instigator = gameObject;

            _previousPositions = new Vector3[_sweepPoints.Length];
        }

        private void OnDisable()
        {
            OnGraphStarted();
        }

        // Runs after the Animator has posed the bones for this frame.
        private void LateUpdate()
        {
            if (!_isSweeping) return;

            Sweep();
        }

        /// <summary>Call from an animation event at the start of the damaging part of the swing.</summary>
        public void BeginSweep()
        {
            ResetHitTargets();
            CachePositions();
            _isSweeping = true;
        }

        /// <summary>Call from an animation event at the end of the damaging part of the swing.
        /// Also call it when the attack is interrupted (stagger, death).</summary>
        public void EndSweep()
        {
            if (!_isSweeping) return;

            // Catch the last stretch of movement, since LateUpdate runs after this event.
            Sweep();
            _isSweeping = false;
            ResetHitTargets();
        }

        public void ResetHitTargets()
        {
            _hitTargets.Clear();
        }

        private void CachePositions()
        {
            for (int i = 0; i < _sweepPoints.Length; i++)
                _previousPositions[i] = _sweepPoints[i].position;
        }

        private void Sweep()
        {
            for (int i = 0; i < _sweepPoints.Length; i++)
            {
                Vector3 previous = _previousPositions[i];
                Vector3 current = _sweepPoints[i].position;
                Vector3 delta = current - previous;
                float distance = delta.magnitude;
                Vector3 direction = distance > MinSweepDistance ? delta / distance : transform.forward;

                // 1) Swept volume between last frame and this frame (prevents tunneling).
                if (distance > MinSweepDistance)
                {
                    int count = Physics.SphereCastNonAlloc(
                        previous, _radius, direction, _castBuffer, distance,
                        _hitLayers, QueryTriggerInteraction.Ignore);

                    for (int h = 0; h < count; h++)
                    {
                        RaycastHit hit = _castBuffer[h];

                        // A cast that starts inside a collider reports point = (0,0,0).
                        Vector3 point = hit.distance > 0f
                            ? hit.point
                            : hit.collider.ClosestPoint(current);

                        TryDamage(hit.collider, point, direction);
                    }
                }

                // 2) Overlap at the current position (covers targets the cast started inside of,
                //    and slow or stationary points).
                int overlaps = Physics.OverlapSphereNonAlloc(
                    current, _radius, _overlapBuffer,
                    _hitLayers, QueryTriggerInteraction.Ignore);

                for (int o = 0; o < overlaps; o++)
                {
                    Collider other = _overlapBuffer[o];
                    TryDamage(other, other.ClosestPoint(current), direction);
                }

                _previousPositions[i] = current;
            }
        }

        private void TryDamage(Collider other, Vector3 hitPoint, Vector3 hitDirection)
        {
            if (_ignoreOwnHierarchy && other.transform.root == transform.root) return;

            AbstractHealth health = other.GetComponentInParent<AbstractHealth>();

            if (health == null || !health.IsAlive()) return;

            // Always one hit per target per swing, otherwise every frame of the sweep would hurt.
            if (!_hitTargets.Add(health)) return;

            DamageInfo damageInfo = new(
                amount: _so.Stats.Damage,
                source: gameObject,
                instigator: _instigator,
                hitPoint: hitPoint,
                hitDirection: hitDirection.normalized,
                poiseDamage: _so.Stats.PoiseDamage
            );

            health.TakeDamage(damageInfo);
        }

        private void OnDrawGizmosSelected()
        {
            if (!_drawGizmos || _sweepPoints == null) return;

            Gizmos.color = _isSweeping ? Color.red : Color.yellow;

            foreach (Transform point in _sweepPoints)
            {
                if (point != null)
                    Gizmos.DrawWireSphere(point.position, _radius);
            }
        }

        public void OnGraphStarted()
        {
            _isSweeping = false;
            ResetHitTargets();
        }
    }
}
