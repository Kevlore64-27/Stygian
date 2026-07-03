using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FieldOfView : MonoBehaviour
{
    public List<DetectableTarget> potentialTargets = new List<DetectableTarget>();
    //public GameObject playerRef;
    [HideInInspector]public Enemy enemyScript;
    public LayerMask targetMask;
    public LayerMask obstructionMask;

    [HideInInspector] public float visionRadius;
    [HideInInspector] public float visionAngle;

    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        enemyScript = GetComponentInParent<Enemy>();

        //playerRef = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(FOVRoutine());
    }

    private IEnumerator FOVRoutine()
    {
        float delay = 0.2f;
        
        while (true) 
        {
            yield return new WaitForSeconds(delay);
            visionAngle = enemyScript.visionAngle;
            visionRadius = enemyScript.visionRadius;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, enemyScript.visionRadius, targetMask);

        if (rangeChecks.Length != 0)
        {
            DetectableTarget target = null;
            for (int i = 0; i < DetectableTargetManager.Instance.allTargets.Count; i++)
            {
                target = DetectableTargetManager.Instance.allTargets[i];

                //skip if the candidate is ourselves or nonhostile
                if (target.gameObject == gameObject || target.gameObject.CompareTag(gameObject.tag))
                    continue;

                Transform targetTrans = target.transform;
                Vector3 directionToTarget = (targetTrans.position - transform.position).normalized;

                // check if the target is within the cone
                if (Vector3.Angle(transform.forward, directionToTarget) < enemyScript.visionAngle / 2)
                {
                    // check that the target is not obstructed
                    float distanceToTarget = Vector3.Distance(transform.position, targetTrans.position);
                    if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
                    {
                        enemyScript.ReportCanSee(target);
                    }
                }
            }
        }
    }
}
