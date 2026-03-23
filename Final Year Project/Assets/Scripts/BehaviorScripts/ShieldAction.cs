using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Shield", story: "Agent Shields [enemyCombat] [enableShield]", category: "Action", id: "d5b732e1e22c74af5a160279b6598e4d")]
public partial class ShieldAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyCombat> EnemyCombat;
    [SerializeReference] public BlackboardVariable<bool> EnableShield;
    protected override Status OnStart()
    {
        EnemyCombat.Value.botShieldEnable(EnableShield.Value);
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

