using UnityEngine;

public class PatrolState : FSMState
{
    Enemy enemyAI;

    Path currentPath;

    public PatrolState(Enemy enemyScript)
    {
        stateID = FSMStateID.Patrolling;
        
        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        enemyAI.hideSlotManager.ReleaseSlot(enemyAI.currentHideSlot, enemyAI.gameObject);
        enemyAI.currentHideSlot = 0;

        //enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathSlot, enemyAI.gameObject);
        //enemyAI.currentPathIndex = 0;

        //enemyAI.currentPathSlot = enemyAI.patrolSlotManager.ReserveClosestSlot(enemyAI.gameObject);

        currentPath = enemyAI.patrolSlotManager.destinationPositions[enemyAI.currentPathSlot].GetComponent<Path>();
        destPos = currentPath.pathPoints[enemyAI.currentPathIndex].transform.position;
    }

    public override void Reason(Transform player, Transform npc) 
    {
        #region Path Navigation

        destPos = currentPath.pathPoints[enemyAI.currentPathIndex].transform.position;

        //reached pathpoint
        if (IsInCurrentRange(npc, destPos, Mathf.RoundToInt(enemyAI.agent.stoppingDistance)))
        {
            for (int i = 0; i < currentPath.pathPoints.Count; i++)
            {
                if (i == enemyAI.currentPathIndex)
                {
                    if (currentPath.pathPoints[i].GetComponent<PathPoints>().isScanPoint)
                    {
                        enemyAI.PerformTransition(Transition.Scan);
                        return;
                    }
                    else if (currentPath.pathPoints[i].GetComponent<PathPoints>().isEndPath)
                        enemyAI.reversePath = true;
                    else if (currentPath.pathPoints[i].GetComponent<PathPoints>().isStartPath)
                        enemyAI.reversePath = false;


                    if (enemyAI.reversePath)
                        enemyAI.currentPathIndex--;
                    else
                        enemyAI.currentPathIndex++;

                    destPos = currentPath.pathPoints[enemyAI.currentPathIndex].transform.position;
                    break;
                }
            }
        }

        #endregion
    }

    public override void Act(Transform player, Transform npc)
    {
        enemyAI.agent.destination = destPos;
    }
}
