using System;
using System.Collections;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentHeavyAttack", story: "Agent HeavyAttacks [eCombat]", category: "Action", id: "2d7b5bb807dcdf437faf4be92a5fe063")]
public partial class AgentHeavyAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyCombat> ECombat;
    int simpDist;
    float playerLoc;
    float dist;
    bool canAttack;
    Coroutine cr;

    protected override Status OnStart()
    {
        dist = ECombat.Value.move.GetPlayerDistance();
        playerLoc = ECombat.Value.move.GetPlayerLocation();
        simpDist = MainManager.Instance.InRange(dist, true);

        if (simpDist == 0) {
            if (!MainManager.Instance.FacingPlayer(dist, ECombat.Value.move.Econtroller.getDirection())){
                ECombat.Value.move.Econtroller.Flip();}
            ECombat.Value.HeavyAttack();
        //NEED TO ADD FACE RIGHT WAY!
            return Status.Success;}

        if (simpDist == 2) {return Status.Success;}

        canAttack = false;
        ECombat.Value.move.SetTargetLocation(MainManager.Instance.MoveToPlayerLoc(dist, playerLoc, true));
        //ECombat.Value.gameObject.GetComponent<MonoBehaviour>().StartCoroutine(ExecuteAttack());
        ECombat.Value.StartCoroutine(ExecuteAttack());
        //Debug.Log("SimpDist is " + simpDist);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //Script.Value.LightAttack();
        if (canAttack){
            ECombat.Value.HeavyAttack();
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
            simpDist = MainManager.Instance.InRange(ECombat.Value.move.EnemyLoc.position.x - playerLoc,true);
            yield return new WaitForSeconds(0.1f);
        }
        //Debug.Log("CAN ATTACK NOW");
        canAttack = true;
    }
}

