using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "ActionsEmpty", story: "[ActionList] is Empty", category: "Conditions", id: "c19b399497899eea017b4e00638ab77d")]
public partial class ActionsEmptyCondition : Condition
{
    [SerializeReference] public BlackboardVariable<List<string>> ActionList;

    public override bool IsTrue()
    {   
        if((ActionList.Value).Count == 0){return true;}
        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
