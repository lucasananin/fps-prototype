using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RandomizeTransformPosition ", story: "Move [Target] to a random position around [Self]", category: "Action", id: "c4736003bb0625c37a38b152e91eea1c")]
public partial class RandomizeTransformPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    // Inspector-only (not in the story).
    [SerializeReference] public BlackboardVariable<RandomOriginMode> Origin;
    [SerializeReference] public BlackboardVariable<float> MinRadius;
    [SerializeReference] public BlackboardVariable<float> MaxRadius;
    [SerializeReference] public BlackboardVariable<bool> EnableY;

    // Cached the first time this node runs (one node instance exists per agent graph).
    private Vector3 m_InitialPosition;
    private bool m_HasInitialPosition;

    protected override Status OnStart()
    {
        if (Self == null || Self.Value == null || Target == null || Target.Value == null)
        {
            return Status.Failure;
        }

        Vector3 selfPosition = Self.Value.transform.position;

        if (!m_HasInitialPosition)
        {
            m_InitialPosition = selfPosition;
            m_HasInitialPosition = true;
        }

        Vector3 origin = Origin.Value == RandomOriginMode.InitialPosition
            ? m_InitialPosition
            : selfPosition;

        float min = Mathf.Max(0f, Mathf.Min(MinRadius.Value, MaxRadius.Value));
        float max = Mathf.Max(0f, Mathf.Max(MinRadius.Value, MaxRadius.Value));

        Vector3 point;

        if (EnableY.Value)
        {
            // Uniform distribution inside a spherical shell (by volume).
            float t = UnityEngine.Random.value;
            float radius = Mathf.Pow(Mathf.Lerp(min * min * min, max * max * max, t), 1f / 3f);
            point = origin + UnityEngine.Random.onUnitSphere * radius;
        }
        else
        {
            // Uniform distribution inside a flat ring on the XZ plane (by area).
            float t = UnityEngine.Random.value;
            float radius = Mathf.Sqrt(Mathf.Lerp(min * min, max * max, t));
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            point = origin + new Vector3(dir.x, 0f, dir.y) * radius;
            point.y = selfPosition.y;
        }

        Target.Value.transform.position = point;
        return Status.Success;
    }
}

