using UnityEngine;

public class ReturnState : FSMState
{

    Enemy enemyAI;

    public ReturnState(Enemy enemyScript)
    {
        stateID = FSMStateID.Returning;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathIndex, enemyAI.gameObject);
        //enemyAI.investigateSlotManager.ReleaseSlot(enemyAI.currentPathIndex, enemyAI.gameObject);
        //enemyAI.huntSlotManager.ReleaseSlot(enemyAI.currentHuntSlot,enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;

        enemyAI.currentPathSlot = enemyAI.patrolSlotManager.ReserveClosestSlot(enemyAI.gameObject);
        if (enemyAI.currentPathSlot != -1)
            destPos = enemyAI.patrolSlotManager.GetSlotPosition(enemyAI.currentPathIndex); 
        
    }

    public override void Reason(Transform player, Transform npc)
    {
        if (enemyAI.currentPathSlot == -1)
            enemyAI.currentPathSlot = enemyAI.patrolSlotManager.ReserveClosestSlot(enemyAI.gameObject);

        #region Path Aquisition

        if (enemyAI.currentPathIndex != -1)
        {
            destPos = enemyAI.patrolSlotManager.GetSlotPosition(enemyAI.currentPathIndex);
            if (IsInCurrentRange(npc, destPos, (int)enemyAI.agent.stoppingDistance))
                enemyAI.PerformTransition(Transition.ContinuePatrol);
        }

        #endregion
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }
}
