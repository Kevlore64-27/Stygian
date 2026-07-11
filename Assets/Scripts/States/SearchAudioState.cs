using UnityEngine;

public class SearchAudioState : FSMState
{
    Enemy enemyAI;


    public SearchAudioState(Enemy enemyScript)
    {
        stateID = FSMStateID.InvestigatingSound;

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
        //enemyAI.investigateSlotManager.ReleaseSlot(enemyAI.currentPathIndex, enemyAI.gameObject);
        //enemyAI.huntSlotManager.ReleaseSlot(enemyAI.currentHuntSlot, enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;


        //if (enemyAI.currentInvestSlot == -1)
            //enemyAI.currentInvestSlot = enemyAI.investigateSlotManager.ReserveSpecificSlot(enemyAI.gameObject, enemyAI.investigateTarget);

        //destPos = enemyAI.investigateSlotManager.destinationPositions[enemyAI.currentInvestSlot].transform.position;
        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());
    }


    public override void Reason(Transform player, Transform npc)
    {
        //if (enemyAI.currentInvestSlot == -1)
            //enemyAI.currentInvestSlot = enemyAI.investigateSlotManager.ReserveSpecificSlot(enemyAI.gameObject, enemyAI.investigateTarget);

        //destPos = enemyAI.investigateSlotManager.GetSlotPosition(enemyAI.currentInvestSlot);
        if (IsInCurrentRange(npc, destPos, (int)enemyAI.agent.stoppingDistance))
            enemyAI.PerformTransition(Transition.FoundNothing);

    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }
}
