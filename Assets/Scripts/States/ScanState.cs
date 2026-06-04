using UnityEngine;

public class ScanState : FSMState
{
    bool doScan = true;
    float scanTimer = 0;
    Quaternion leftMax;
    Quaternion rightMax;

    Enemy enemyAI;

    public ScanState(Enemy enemyScript)
    {
        stateID = FSMStateID.Scanning;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        scanTimer = 0;

        Quaternion centered = Quaternion.LookRotation(enemyAI.agent.transform.forward);
        leftMax = Quaternion.LookRotation(centered * new Vector3(0.5f, 0, 0.5f));
        rightMax = Quaternion.LookRotation(centered * new Vector3(-0.5f, 0, -0.5f));
    }

    public override void Reason(Transform player, Transform npc)
    {
    }

    public override void Act(Transform player, Transform npc)
    {
        if (doScan)
        {
            scanTimer += Time.deltaTime;

            enemyAI.viewCone.transform.rotation = Quaternion.Slerp(npc.rotation, leftMax, Time.deltaTime * curRotSpeed);

            if (scanTimer > 2)
                enemyAI.viewCone.transform.rotation = Quaternion.Slerp(npc.rotation, rightMax, Time.deltaTime * curRotSpeed);

            if (scanTimer > 4)
                doScan = false;
        }
        else
        {
            if (enemyAI.reversePath)
                enemyAI.currentPathIndex--;
            else
                enemyAI.currentPathIndex++;
            doScan = true;
            enemyAI.PerformTransition(Transition.ContinuePatrol);
        }
    }

}
