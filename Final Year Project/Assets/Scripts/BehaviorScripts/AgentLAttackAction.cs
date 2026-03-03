using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentLAttack", story: "Agent LightAttacks [Script]", category: "Action", id: "1f4abb3141913cea55e53f208c1bee28")]
public partial class AgentLAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyCombat> Script;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Script.Value.LightAttack();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

