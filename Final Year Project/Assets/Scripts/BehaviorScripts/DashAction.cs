using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Dash", story: "Agent Dashes [moveScript] [Away]", category: "Action", id: "91fa5aa96747c6250a72f1908d56c748")]
public partial class DashAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Away;
    [SerializeReference] public BlackboardVariable<EnemyMove> moveScript;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Away){
            if ((moveScript.Value.getPlayerDistance() >= 0f && moveScript.Value.Econtroller.getDirection()) 
            ||  (moveScript.Value.getPlayerDistance() < 0f && !moveScript.Value.Econtroller.getDirection())){
                moveScript.Value.Dash();
            }
            else{
                moveScript.Value.Econtroller.Flip();
                moveScript.Value.Dash();
            }
        }
        else{
            if ((moveScript.Value.getPlayerDistance() >= 0f && moveScript.Value.Econtroller.getDirection()) 
            ||  (moveScript.Value.getPlayerDistance() < 0f && !moveScript.Value.Econtroller.getDirection())){
                moveScript.Value.Dash();
                moveScript.Value.Econtroller.Flip();
            }
            else{
                moveScript.Value.Dash();
            }
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

