using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ScanState : FSMState
{
    const float SYMETRICAL_SCAN_ANGLE = 45;
    bool doScan = true;

    Coroutine scanCoroutine;
    Enemy enemyAI;

    public ScanState(Enemy enemyScript)
    {
        stateID = FSMStateID.Scanning;

        curRotSpeed = 4.0f;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        try
        {
            enemyAI.StopCoroutine(scanCoroutine);
        }
        catch { }

        scanCoroutine = null;

    }

    public override void Reason(Transform player, Transform npc)
    {
        Debug.LogWarning("TODO: allow states to notice player and enemies");
    }

    public override void Act(Transform player, Transform npc)
    {
        if (doScan && scanCoroutine == null)
        {

            scanCoroutine = enemyAI.StartCoroutine(rotateScan());
        }
        else if (doScan == false)
        {
            if (enemyAI.reversePath)
                enemyAI.currentPathIndex--;
            else
                enemyAI.currentPathIndex++;
            doScan = true;
            enemyAI.StopCoroutine(scanCoroutine);
            scanCoroutine = null;
            enemyAI.PerformTransition(Transition.ContinuePatrol);
        }
    }

    IEnumerator rotateScan()
    {
        Transform toRotate = enemyAI.viewCone.transform;
        Quaternion targetRotation = Quaternion.identity;

        targetRotation = Quaternion.Euler(0, -SYMETRICAL_SCAN_ANGLE, 0) * enemyAI.viewCone.transform.rotation;
        while (Quaternion.Angle(enemyAI.viewCone.transform.rotation, targetRotation) > 0.01f)
        {
            toRotate.rotation = Quaternion.RotateTowards(toRotate.rotation, targetRotation, curRotSpeed);
            yield return null;
        }
        yield return new WaitForSeconds(2);


        targetRotation = Quaternion.Euler(0, SYMETRICAL_SCAN_ANGLE * 2, 0) * enemyAI.viewCone.transform.rotation;
        while (Quaternion.Angle(enemyAI.viewCone.transform.rotation, targetRotation) > 0.01f)
        {
            toRotate.rotation = Quaternion.RotateTowards(toRotate.rotation, targetRotation, curRotSpeed);
            yield return null;
        }
        yield return new WaitForSeconds(2);


        targetRotation = Quaternion.Euler(0, -SYMETRICAL_SCAN_ANGLE, 0) * enemyAI.viewCone.transform.rotation;
        while (Quaternion.Angle(enemyAI.viewCone.transform.rotation, targetRotation) > 0.01f)
        {
            toRotate.rotation = Quaternion.RotateTowards(toRotate.rotation, targetRotation, curRotSpeed);
            yield return null;
        }
        yield return new WaitForSeconds(2);
        doScan = false;
    }

}
