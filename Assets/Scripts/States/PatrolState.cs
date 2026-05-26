using UnityEngine;

public class PatrolState : FSMState
{
    Enemy enemyAI;

    public PatrolState(Enemy enemyScript)
    {
        stateID = FSMStateID.Patrolling;
        
        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        // TODO: Handle Patrol value initilization
    }

    public override void Reason(Transform player, Transform npc) 
    { 
        // TODO: Handle Path navigation
    }

    public override void Act(Transform player, Transform npc)
    {
        // TODO: implement path following
    }
}
