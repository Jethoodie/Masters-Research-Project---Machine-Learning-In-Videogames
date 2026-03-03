using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentJumpsAction", story: "Agent Jumps [Action]", category: "Action", id: "f76c26a566b6ee930e43da05b5b74cff")]
public partial class AgentJumpsAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyMove> Action;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Action.Value.jump = true;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

