using System;
using Unity.Behavior;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarStopMovement", story: "Stop all movement", category: "Action", id: "277deeebfe3c42b5cfa16d0c39f3c72a")]
public partial class AstarStopMovementAction : AstarNavBase
{

    protected override Status OnStart()
    {
        base.OnStart();
        _nav.StopAgent();
        return Status.Success;
    }
}

