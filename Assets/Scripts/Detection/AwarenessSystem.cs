using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

class TrackedTarget
{
    public DetectableTarget detectable;
    public Vector3 rawPosition;

    public float timeOfDetection = -1f;
    public float awareness; // 0    = not aware (will be culled)
                            // 0-1  = rough idea (no set location)
                            // 1-2  = likely target (location)
                            // 2    = fully detected    

    public bool UpdateTargetAwareness(DetectableTarget target, Vector3 position, float newAwareness, float minAwareness) 
    {
        float oldAwareness = awareness;

        if (target != null)
            detectable = target;

        rawPosition = position;
        timeOfDetection = Time.time;
        awareness = Mathf.Clamp(Mathf.Max(awareness, minAwareness) + newAwareness, 0f, 2f);

        //Debug.Log("Updating: Awareness is now " + awareness);
        if (oldAwareness < 2f && awareness >= 2f)
            return true;
        if (oldAwareness < 1f && awareness >= 1f)
            return true;
        if (oldAwareness == 0f && awareness >= minAwareness)
            return true;

        return false;
    }

    public bool DecayAwareness(float decayTime, float awarenessDecay)
    {
        if((Time.time - timeOfDetection) < decayTime)
            return false;

        float oldAwareness = awareness;

        awareness -= awarenessDecay;

        //Debug.Log("Decaying: Awareness is now " + awareness);
        if (oldAwareness >= 2f && awareness < 2f)
            return true;
        if (oldAwareness >= 1f && awareness < 1f)
            return true;

        return awareness <= 0f;
    }

}

[RequireComponent(typeof(Enemy))]
public class AwarenessSystem : MonoBehaviour
{
    [SerializeField] AnimationCurve visionSensitivity;
    [SerializeField] float visionMinAwareness = 1f;
    [SerializeField] float visAwareBuildRate = 10f;

    [SerializeField] float hearingMinAwareness = 1f;
    [SerializeField] float hearAwareBuildRate = 1f;

    [SerializeField] float decayDelay = 0.2f;
    [SerializeField] public float awarenessDecayRate = 0.1f;

    [SerializeField] Dictionary<GameObject, TrackedTarget> targetDic = new Dictionary<GameObject, TrackedTarget>();
    Dictionary<GameObject, TrackedTarget> dirtyTargetDic = new Dictionary<GameObject, TrackedTarget>();

    List<GameObject> toCleanup;
    Coroutine cleanupCoroutine;
    Enemy enemyScript;

    private void Awake()
    {
        Initialize();
    }
    private void Initialize()
    {
        toCleanup = new List<GameObject>();
        enemyScript = GetComponent<Enemy>();

        if (cleanupCoroutine != null) StopCoroutine(cleanupCoroutine);
        cleanupCoroutine = StartCoroutine(DoCleanup());
    }

    IEnumerator DoCleanup()
    {
        while (true)
        {
            //only change the values of targetDic when we arent using it
            foreach (KeyValuePair<GameObject, TrackedTarget> dirtyEntry in dirtyTargetDic)
            {
                targetDic[dirtyEntry.Key] = dirtyEntry.Value;
            }
            dirtyTargetDic.Clear();

            yield return new WaitUntil(() => targetDic.Count > 0);


            foreach (var targetGO in targetDic.Keys)
            {
                if (targetDic[targetGO].DecayAwareness(decayDelay, awarenessDecayRate * Time.deltaTime))
                {
                    if (targetDic[targetGO].awareness <= 0.4f)
                    {
                        enemyScript.OnFullyLost();
                        toCleanup.Add(targetGO);
                    }
                    else
                        if (targetDic[targetGO].awareness >= 1f)
                            enemyScript.OnLostDetect(targetGO);
                        else
                            enemyScript.OnLostSuspicious();

                    //Debug.Log("Awareness of " + targetGO.name + " decayed to " + targetDic[targetGO].awareness);
                }

                //check if the player is the current target, and if they are, update the indicator
                if (targetGO.CompareTag("Player"))
                {
                    UpdateIndicator(targetGO);
                }

                yield return null;
            }


            foreach (GameObject targetGO in toCleanup)
            {
                targetDic.Remove(targetGO);
                DebugText.Instance.debugText.text += "\n" + targetGO.name;
            }

            toCleanup.Clear();
            yield return null;
        }
    }

    #region Reports

    public virtual void ReportCanHear(GameObject source, Vector3 location, EHeardSoundCategory category, float intensity)
    {
        float awareness = intensity * hearAwareBuildRate * Time.deltaTime;

        if (category == EHeardSoundCategory.Roar)
            UpdateAIAwareness(source, null, location, awareness, 2);
        else
            UpdateAIAwareness(source, null, location, awareness, hearingMinAwareness);
    }

    public virtual void ReportCanSee(DetectableTarget seen)
    {
        //determine where the target is in field of vision
        Vector3 targetDirection = (seen.transform.position - enemyScript.viewCone.transform.position).normalized;
        var dotProduct = Vector3.Dot(targetDirection, enemyScript.viewCone.transform.position);

        //determine awareness contribution
        var awareness = visionSensitivity.Evaluate(dotProduct) * visAwareBuildRate * Time.deltaTime;

        UpdateAIAwareness(seen.gameObject, seen, seen.transform.position, awareness, visionMinAwareness);
    }

    #endregion

    void UpdateAIAwareness(GameObject targetGO, DetectableTarget target, Vector3 position, float awareness, float minAwareness)
    {
        //not in target list
        if (!targetDic.ContainsKey(targetGO))
            dirtyTargetDic[targetGO] = new TrackedTarget();
        //targetDic[targetGO] = new TrackedTarget();

        if (targetDic.ContainsKey(targetGO))    //in the event that the target already exists:
        {

            //update awareness and check for threshhold changes
            if (targetDic[targetGO].UpdateTargetAwareness(target, position, awareness, minAwareness))
            {
                if (targetDic[targetGO].awareness >= 2f)
                    enemyScript.OnFullDetect(targetGO);
                else if (targetDic[targetGO].awareness >= 1f)
                    enemyScript.OnDetected(targetGO);
                else
                    enemyScript.OnSuspicious(position);

                //Debug.LogWarning("Threshold change for " + gameObject.name);
            }

            //check if the player is the current target, and if they are, update the indicator
            if (targetGO.CompareTag("Player"))
            {
                UpdateIndicator(targetGO);
            }
        }
        else                                    //in the event that the target doesnt already exist:
        {
            //update awareness and check for threshhold changes
            if (dirtyTargetDic[targetGO].UpdateTargetAwareness(target, position, awareness, minAwareness))
            {
                if (dirtyTargetDic[targetGO].awareness >= 2f)
                    enemyScript.OnFullDetect(targetGO);
                else if (dirtyTargetDic[targetGO].awareness >= 1f)
                    enemyScript.OnDetected(targetGO);
                else
                    enemyScript.OnSuspicious(position);

                //Debug.LogWarning("Threshold change for " + gameObject.name);
            }

            //check if the player is the current target, and if they are, update the indicator
            if (targetGO.CompareTag("Player"))
            {
               UpdateIndicator(targetGO);
            }
        }
    }



    private void LateUpdate()
    {
        DebugText.Instance.debugText.text += "\nAwareness List:";
        foreach (GameObject target in targetDic.Keys)
            DebugText.Instance.debugText.text += "\n" + target.name + " | " + targetDic[target].awareness;

        DebugText.Instance.debugText.text += "\nAwareness Removal List:";
        foreach (GameObject target in toCleanup)
            DebugText.Instance.debugText.text += "\n" + target.name;

    }

    private void UpdateIndicator(GameObject targetGO)
    {
        if (!targetGO.CompareTag("Player"))
            return;

        foreach (KeyValuePair<GameObject, TrackedTarget> dirtyEntry in dirtyTargetDic)
        {
            targetDic[dirtyEntry.Key] = dirtyEntry.Value;
        }
            dirtyTargetDic.Clear();

        if (targetDic[targetGO].awareness < 0.05)
        {
            enemyScript.IndicatorParent.SetActive(false);
            enemyScript.S_N_Indicator.transform.localScale = Vector3.zero;
            enemyScript.N_D_Indicator.transform.localScale = Vector3.zero;

        }
        else if (targetDic[targetGO].awareness <= 1)
        {
            enemyScript.IndicatorParent.SetActive(true);
            enemyScript.S_N_Indicator.transform.localScale = new Vector3(targetDic[targetGO].awareness, 1, 1);
            enemyScript.N_D_Indicator.transform.localScale = Vector3.zero;

        }
        else if (targetDic[targetGO].awareness > 1)
        {
            enemyScript.IndicatorParent.SetActive(true);
            enemyScript.S_N_Indicator.transform.localScale = Vector3.one;
            enemyScript.N_D_Indicator.transform.localScale = new Vector3(targetDic[targetGO].awareness - 1, 1, 1);
        }



    }
}
