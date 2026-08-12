using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class DeadState : FSMState
{
    Enemy enemyAI;

    public DeadState(Enemy enemyScript)
    {
        stateID = FSMStateID.Dead;

        curRotSpeed = 0.0f;

        enemyAI = enemyScript;
    }

    public override void EnterStateInit()
    {
        enemyAI.agent.isStopped = true;
        enemyAI.patrolSlotManager.ReleaseSlot(enemyAI.currentPathSlot, enemyAI.gameObject);
        enemyAI.currentPathIndex = 0;
        enemyAI.currentPathSlot = -1;

        //do death animations here
        enemyAI.StopAllCoroutines();

        if (enemyAI is MonsterAI)
        {
            AISensorManager.Instance.OnSoundEmitted(enemyAI.gameObject, enemyAI.gameObject.transform.position, EHeardSoundCategory.DeathRattle, enemyAI.rank);
        }

        if (enemyAI.GetComponent<DetectableTarget>() != null)
            DetectableTargetManager.Instance.Unregister(enemyAI.GetComponent<DetectableTarget>());

        if (enemyAI.GetComponent<AudioSensor>() != null)
            AISensorManager.Instance.Unregister(enemyAI.GetComponent<AudioSensor>());

        enemyAI.isDead = true;
        enemyAI.isDesicated = false;
        
        //enemyAI.GetComponent<Renderer>().material.color = Color.grey;


        /*
        enemyAI.GetComponent<Collider>().excludeLayers = LayerMask.NameToLayer("Everything");
        enemyAI.GetComponent<Collider>().includeLayers = LayerMask.NameToLayer("Magic");

        enemyAI.GetComponent<Rigidbody>().excludeLayers = LayerMask.NameToLayer("Everything");
        enemyAI.GetComponent<Rigidbody>().includeLayers = LayerMask.NameToLayer("Magic");
        */
    }

    public override void Reason(Transform player, Transform npc)
    {

    }

    public override void Act(Transform player, Transform npc)
    {

    }

}
