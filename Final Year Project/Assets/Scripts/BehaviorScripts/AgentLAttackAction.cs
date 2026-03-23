using System;
using System.Collections;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentLAttack", story: "Agent LightAttacks [Script]", category: "Action", id: "1f4abb3141913cea55e53f208c1bee28")]
public partial class AgentLAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyCombat> Script;
    int simpDist;
    float playerLoc;
    float dist;
    bool canAttack;
    Coroutine cr;

    protected override Status OnStart()
    {
        dist = Script.Value.move.GetPlayerDistance();
        playerLoc = Script.Value.move.GetPlayerLocation();
        simpDist = MainManager.Instance.InRange(dist, false);
        bool isRight = Script.Value.move.Econtroller.getDirection();

        if (simpDist == 0) {
            if (!MainManager.Instance.FacingPlayer(dist, isRight)){Script.Value.move.Econtroller.Flip();}
            Script.Value.LightAttack();
        //NEED TO ADD FACE RIGHT WAY!
            return Status.Success;}

        if (simpDist == 2) {return Status.Success;}

        canAttack = false;
        Script.Value.move.SetTargetLocation(MainManager.Instance.MoveToPlayerLoc(dist, playerLoc, false));
        Script.Value.StartCoroutine(ExecuteAttack());
        Debug.Log("SimpDist is " + simpDist);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //Script.Value.LightAttack();
        if (canAttack){
            Script.Value.LightAttack();
            return Status.Success;}
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }

    IEnumerator ExecuteAttack()
    {
        while (simpDist != 0)
        {
            simpDist = MainManager.Instance.InRange(Script.Value.move.EnemyLoc.position.x - playerLoc,false);
            yield return new WaitForSeconds(0.1f);
        }
        //Debug.Log("CAN ATTACK NOW");
        canAttack = true;
    }
}

