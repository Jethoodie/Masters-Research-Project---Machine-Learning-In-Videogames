using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetCurrentAction", story: "Set [CurrentAction] to [NewestAction] using [shieldTime] and [waitTime]", category: "Action", id: "e57b0f5aafc6010bfc2b7e1fd462a5f6")]
public partial class SetCurrentAction : Action
{
    [SerializeReference] public BlackboardVariable<ActionToDo> CurrentAction;
    [SerializeReference] public BlackboardVariable<List<string>> NewestAction;
    [SerializeReference] public BlackboardVariable<float> ShieldTime;
    [SerializeReference] public BlackboardVariable<float> WaitTime;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {   
        //List<string> Actions = Blackboard.GetVariable<List<string>>("NewestAction");
        if((NewestAction.Value).Count != 0){
            string first = NewestAction.Value[0];
            //Debug.Log(first[0]);
            NewestAction.Value.RemoveAt(0);
            if(first == "J"){
                CurrentAction.Value = ActionToDo.Jump;
            }
            else if(first == "L"){
                CurrentAction.Value = ActionToDo.LAttack;
            }
            else if(first == "H"){
                CurrentAction.Value = ActionToDo.HAttack;
            }
            else if (first == "DT"){
                CurrentAction.Value = ActionToDo.DashToward;
            }
            else if (first == "DA"){
                CurrentAction.Value = ActionToDo.DashAway;
            }
            else if (first == "E"){CurrentAction.Value=ActionToDo.DashAway;
            MainManager.Instance.UpdateCombo();}
            else if (first.StartsWith("S"))
            {
                //Debug.Log("SHIELD");
                CurrentAction.Value = ActionToDo.Shield;
                bool success = float.TryParse(first.Substring(1), out float tempVal);
                ShieldTime.Value = tempVal;
                if (success == false){
                    WaitTime.Value = 0;
                    Debug.Log("UNSUCCSESFUL");
                }
            }
            else
            {
                CurrentAction.Value = ActionToDo.Wait;
                bool success = float.TryParse(first, out float tempVal);
                WaitTime.Value = tempVal;

                if (success == false){
                    WaitTime.Value = 0;
                }
            }
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

