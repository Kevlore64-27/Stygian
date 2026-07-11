using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class DeadState : FSMState
{
    Enemy enemyAI;

    public DeadState(Enemy enemyScript)
    {
        stateID = FSMStateID.Dead;

        curRotSpeed = 4.0f;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {

    }

    public override void Reason(Transform player, Transform npc)
    {

    }

    public override void Act(Transform player, Transform npc)
    {

    }

}
