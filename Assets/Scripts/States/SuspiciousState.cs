using UnityEngine;

public class SuspiciousState : FSMState
{
    Enemy enemyAI;
    float initialAwarenessDecayRate;

    Vector3 susPos;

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

        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathSlot, enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;
        enemyAI.currentPathSlot = -1;

        initialAwarenessDecayRate = enemyAI.awareness.awarenessDecayRate;
        enemyAI.awareness.awarenessDecayRate = 0;

        susPos = enemyAI.investPos;
        enemyAI.investPos = Vector3.negativeInfinity;

        //enemyAI.huntSlotManager.ReleaseSlot(enemyAI.currentHuntSlot, enemyAI.gameObject);

        enemyAI.StartCoroutine(enemyAI.rotateHeadToCenter());
    }


    public override void Reason(Transform player, Transform npc)
    {
        if (susPos == Vector3.negativeInfinity)
        {
            enemyAI.awareness.awarenessDecayRate = initialAwarenessDecayRate;
            Debug.LogWarning("Exiting from suspicious state because of null susPos");
            if (enemyAI.delayTransitionCoroutine == null)
                enemyAI.delayTransitionCoroutine = enemyAI.StartCoroutine(enemyAI.DelayTransition(enemyAI.secUntilGiveUp, Transition.FoundNothing));
            return;
        }

        destPos = susPos;

        if (IsInCurrentRange(npc, destPos, Mathf.RoundToInt(enemyAI.agent.stoppingDistance)))
        {
            //Debug.LogWarning(enemyAI.name + " has reached the suspicious location");
            enemyAI.awareness.awarenessDecayRate = initialAwarenessDecayRate;
            if (enemyAI.delayTransitionCoroutine == null)
                enemyAI.delayTransitionCoroutine = enemyAI.StartCoroutine(enemyAI.DelayTransition(enemyAI.secUntilGiveUp, Transition.FoundNothing));
        }
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }
}
