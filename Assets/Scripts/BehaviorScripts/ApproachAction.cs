using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Approach", story: "Approach [enemyMove] with [Ratio]", category: "Action", id: "83b4e434937405bb69c45e9d32de4e6a")]
public partial class ApproachAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyMove> EnemyMove;
    [SerializeReference] public BlackboardVariable<float> Ratio;

    protected override Status OnStart()
    {
        EnemyMove.Value.doApproach(Ratio.Value);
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

