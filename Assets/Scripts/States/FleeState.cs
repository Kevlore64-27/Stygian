using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class FleeState : FSMState
{
    Enemy enemyAI;

    public FleeState(Enemy enemyScript)
    {
        stateID = FSMStateID.Fleeing;

        curRotSpeed = 4.0f;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        try
        {
            enemyAI.StopCoroutine(enemyAI.rotateCoroutine);
        }
        catch { }

        enemyAI.rotateCoroutine = null;
        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathIndex, enemyAI.gameObject);
        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());

        //TODO: hideslot manager
    }

    public override void Reason(Transform player, Transform npc)
    {

    }

    public override void Act(Transform player, Transform npc)
    {
        
    }

}
