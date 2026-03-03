using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetActionList", story: "Set [ActionList] to DecidedList", category: "Action", id: "74077ab570a4ddfb4816f85f6f02a1f4")]
public partial class SetActionListAction : Action
{
    [SerializeReference] public BlackboardVariable<List<string>> ActionList;

    protected override Status OnStart()
    {
        ActionList.Value = new List<string>(MainManager.Instance.data.ComboList[MainManager.Instance.DecideOnCombo(true)].comboStr);
        //ActionList.Value = new List<string>{"L","L","H","DT","DA"};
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

