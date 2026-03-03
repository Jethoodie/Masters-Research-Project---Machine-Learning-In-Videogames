using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentHeavyAttack", story: "Agent HeavyAttacks [eCombat]", category: "Action", id: "2d7b5bb807dcdf437faf4be92a5fe063")]
public partial class AgentHeavyAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyCombat> ECombat;

    protected override Status OnStart()
    {
        ECombat.Value.HeavyAttack();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

