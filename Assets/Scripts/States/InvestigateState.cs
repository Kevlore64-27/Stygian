using UnityEngine;

public class InvestigateState : FSMState
{
    Enemy enemyAI;

    public InvestigateState(Enemy enemyScript)
    {
        stateID = FSMStateID.Investigating;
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
        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathSlot, enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;
        enemyAI.currentPathSlot = -1;

        //enemyAI.huntSlotManager.ReleaseSlot(enemyAI.currentHuntSlot, enemyAI.gameObject);

        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());
    }

        
    public override void Reason(Transform player, Transform npc)
    {
        
        if (IsInCurrentRange(npc, destPos, (int)enemyAI.agent.stoppingDistance))
            enemyAI.PerformTransition(Transition.FoundNothing);
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }

}
