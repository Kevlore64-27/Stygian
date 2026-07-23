using UnityEngine;

public class SuspiciousState : FSMState
{
    Enemy enemyAI;
    float initialAwarenessDecayRate;

    public SuspiciousState(Enemy enemyScript)
    {
        stateID = FSMStateID.Suspicious;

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
        //enemyAI.huntSlotManager.ReleaseSlot(enemyAI.currentHuntSlot, enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;

        initialAwarenessDecayRate = enemyAI.awareness.awarenessDecayRate;
        enemyAI.awareness.awarenessDecayRate = 0;

        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());
    }


    public override void Reason(Transform player, Transform npc)
    {
        if (enemyAI.investPos == Vector3.negativeInfinity)
        {
            enemyAI.awareness.awarenessDecayRate = initialAwarenessDecayRate; 
            enemyAI.PerformTransition(Transition.FoundNothing);
            return;
        }

        destPos = enemyAI.investPos;

        if (IsInCurrentRange(npc, destPos, Mathf.RoundToInt(enemyAI.agent.stoppingDistance)))
        {
            enemyAI.awareness.awarenessDecayRate = initialAwarenessDecayRate;
            enemyAI.DelayTransition(enemyAI.secUntilGiveUp, Transition.FoundNothing);
        }
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }
}
