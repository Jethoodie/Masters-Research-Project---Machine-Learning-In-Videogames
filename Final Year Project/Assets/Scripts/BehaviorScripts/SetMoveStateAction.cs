using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set moveState", story: "Set [MoveState] and [waitTime] using [enemyMove]", category: "Action", id: "023e89275f9c5b8b2f4f61f5e25a58db")]
public partial class SetMoveStateAction : Action
{
    [SerializeReference] public BlackboardVariable<MoveStatus> MoveState;
    [SerializeReference] public BlackboardVariable<float> WaitTime;
    [SerializeReference] public BlackboardVariable<EnemyMove> enemyMove;
    protected override Status OnStart()
    {
        if (!enemyMove.Value.IsApproaching()){
            MoveState.Value = MainManager.Instance.DecideOnMove(enemyMove.Value.GetPlayerDistance(), enemyMove.Value.combat.GetStamina());
            if (MoveState.Value == MoveStatus.Stay){WaitTime.Value = MainManager.Instance.ChooseWaitTime();}}
        else{WaitTime.Value = 0.1f; MoveState.Value = MoveStatus.Stay; Debug.Log("Still Moving");}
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

