using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class FleeState : FSMState
{
    Enemy enemyAI;
    int currentHideSlot = -1;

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

        enemyAI.investPos = Vector3.negativeInfinity;

        enemyAI.rotateCoroutine = null;
        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());

        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathSlot, enemyAI.gameObject);
        enemyAI.currentPathSlot = -1;
        enemyAI.currentPathIndex = 0;

        //currentHideSlot = enemyAI.hideSlotManager.ReserveSlotAtRange(enemyAI.gameObject, enemyAI.fleeDistance);
        currentHideSlot = enemyAI.hideSlotManager.ReserveClosestSlot(enemyAI.gameObject);
        destPos = enemyAI.hideSlotManager.destinationPositions[currentHideSlot].transform.position;
    }

    public override void Reason(Transform player, Transform npc)
    {
        destPos = enemyAI.hideSlotManager.destinationPositions[currentHideSlot].transform.position;
        if (IsInCurrentRange(npc, destPos, Mathf.RoundToInt(enemyAI.agent.stoppingDistance)))
        {
            enemyAI.agent.isStopped = true;

            enemyAI.hiding = true;

            // play a crouching / hiding animation here
            
            Debug.Log(enemyAI.gameObject.name + " is hiding at " + destPos);
        }
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;

        if (enemyAI.fear <= enemyAI.fearThreshholdLow)
        {
            enemyAI.hiding = false;
            enemyAI.agent.isStopped = false;
            enemyAI.PerformTransition(Transition.ContinuePatrol);
        }
    }

}
