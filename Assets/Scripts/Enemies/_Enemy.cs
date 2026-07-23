using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

[RequireComponent(typeof(AwarenessSystem))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : AdvancedFSM, ISaveable
{
    public enum eCultistRank
    {
        Initiate = 0,
        Sentinel = 1,
        Apprentice = 2,
        Prophet = 3
    }

    public enum eMonsterRank
    {
        Decayed = 0,
        Brute = 1,
        Wicker = 2,
        Warden = 3,
    }

    [Header("Fear")]
    [SerializeField][Range(0, 100)] public float fear;
    [SerializeField][Range(0, 100)] public int fearThreshholdLow;
    [SerializeField][Range(0, 100)] public int fearThreshholdHigh;

    // values for fear change when the enemy is made more aware of a presence
    [SerializeField] public float onSusFearChange;              // recomended + value, as the enemy is not neccissarily confident that they even saw anything
    [SerializeField] public float onNoticedFearChange;          // recomended + value for cultists, as anything that isnt the player will be terrifying to witness. - otherwise
    [SerializeField] public float onDetectFearChange;           // recomended minor + value or no change, as enemy is now certain of what they are up against

    //how much fear is changed by the enemy discovering that a target is actually the player
    [SerializeField] public float onDetectPlayerFearChange;

    // values for fear change when the enemy is made more aware of a presence
    [SerializeField] public float onLostDetectFearChange;       // recomended + value, as the enemy has lost sight of the target and it could be anywhere. also a good time to run if fear already high
    [SerializeField] public float onLostSusFearChange;          // recomended minor + value or no change, as the enemy is not certain that the danger has passed
    [SerializeField] public float onFullyLostFearChange;        // recomended minor - value, as whatever was there is probably gone now 

    [SerializeField] public float onSeePlayerFearChange;
    [SerializeField] public float onSuperiorFleeFearChange;

    //prefered minimum distance for this enemy to run before finding a hiding spot

    [SerializeField][Min(1f)] public float fleeDistance;

    //rates of fear Decay
    [SerializeField] public float fearDecayRate_Hiding;
    [SerializeField] public float fearDecayRate_Idle;
    [SerializeField] public float fearDecayMod_NearSuperior = 1.5f;

    [HideInInspector] public float currentFearDecayRate;
    [HideInInspector] public float currentFearDecayModifier;

    [Header("Delays")]
    [SerializeField] public float fearDecayDelay = 5;
    [SerializeField] public float timeBetweenFearDecay = 1;
    [SerializeField] public float secUntilGiveUp;
    [SerializeField] public float rankCheckDelay;

    [Header("Detection")]
    [SerializeField] protected LayerMask audioBlockedBy;
    [SerializeField] public float hearingRange;

    [SerializeField] public float visionRadius;
    
    [SerializeField][Range(0, 360)] public float visionAngle;



    [Header("References")]
    [SerializeField] public GameObject S_N_Indicator;
    [SerializeField] public GameObject N_D_Indicator;
    [SerializeField] public GameObject IndicatorParent;
    [SerializeField] private bool debugDraw;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private TMP_Text feedbackDisplay;
    [SerializeField] public GameObject viewCone;
    [SerializeField] public Enemy superiorScript = null;

    [Header("Slot Managers")]
    [SerializeField] public SlotManager patrolSlotManager;
    [SerializeField] public SlotManager huntSlotManager;
    [SerializeField] public SlotManager hideSlotManager;

    [Header("Rank")]
    public bool superiorInRange = false;
    public float rankCheckRange;
    public float superiorInRangeFearModifier;
    //public float superiorInRangeLowThresh;
    //public float superiorInRangeHighThresh;


    [HideInInspector] public int rank;
    [HideInInspector] public bool hiding;

    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public GameObject investigateTarget;

    [HideInInspector] public int currentPathSlot = 0;
    [HideInInspector] public int currentHuntSlot = 0;
    [HideInInspector] public int currentHideSlot = 0;
    [HideInInspector] public int currentPathIndex = 0;
    [HideInInspector] public bool reversePath = false;

    [HideInInspector] public Vector3 investPos;

    [HideInInspector] public bool seenPlayer = false;
    [HideInInspector] public bool seenEnemy = false;
    [HideInInspector] public bool heardPlayer = false;
    [HideInInspector] public bool heardMonster = false;
    [HideInInspector] public bool playerIdentityKnown = false;
    [HideInInspector] public Quaternion initialRotation;

    [HideInInspector] public Coroutine rotateCoroutine = null;
    [HideInInspector] public Coroutine rankCheckCoroutine = null;
    [HideInInspector] public Coroutine fearDecayCoroutine = null;


    [HideInInspector] public AwarenessSystem awareness;

    private void Awake()
    {
        Initialize();
    }

    protected void Initialize()
    {
        if (rankCheckCoroutine != null)
        {
            StopCoroutine(rankCheckCoroutine);
            rankCheckCoroutine = null;
        }
        rankCheckCoroutine = StartCoroutine(CheckRank());

        currentFearDecayRate = fearDecayRate_Idle;
        if (fearDecayCoroutine != null)
        {
            StopCoroutine(fearDecayCoroutine);
            fearDecayCoroutine = null;
        }
        fearDecayCoroutine = StartCoroutine(DecayFear());

        initialRotation = viewCone.transform.localRotation;
        agent = GetComponent<NavMeshAgent>();
        awareness = GetComponent<AwarenessSystem>();

        ConstructFSM();

        if (this is CultistAI cultist)
            rank = (int)cultist.cultistRank;
        else if (this is MonsterAI monster)
            rank = (int)monster.monsterRank;
        else
            rank = -1;

    }
    
    public bool ChangeFear(float fearChangeValue)
    {
        bool canTransition = true;

        float modifier = 1;
        if (superiorInRange)
            modifier = superiorInRangeFearModifier;

        fear = Mathf.Clamp(fear + fearChangeValue * modifier, 0f, 100f);

        if (superiorScript != null)
        {
            // "oh shit my boss is running! I gotta get outta here!!"
            if (superiorScript.CurrentStateID == FSMStateID.Fleeing)
            {
                superiorInRange = false;
                fear = Mathf.Clamp(fear + onSuperiorFleeFearChange, 0f, 100f);
                PerformTransition(Transition.Flee);
                canTransition = false;
            }

        }
        else
            if (CurrentStateID != FSMStateID.Fleeing && fear > fearThreshholdHigh)
            {
                PerformTransition(Transition.Flee);
                canTransition = false;
            }

        return canTransition;
    }
    
    // TODO: fear decay should stop when something treatenning is nearby
    public virtual IEnumerator DecayFear()
    {
        while (true)
        {
            if (CurrentStateID == FSMStateID.Dead)
                StopCoroutine(fearDecayCoroutine);


            float pastFear = fear;
            yield return new WaitForSeconds(timeBetweenFearDecay);

            //wait to decay fear until the creature feels safe
            if (CurrentStateID == FSMStateID.Fleeing && !hiding)
                yield return new WaitUntil(() => hiding);

            //make sure that fear hasnt risen in the delay period

            //Debug.LogWarning("past Fear: " + pastFear + " || current Fear: " + fear);
            if (pastFear >= fear || superiorInRange)
            {
                if (hiding)
                    currentFearDecayRate = fearDecayRate_Hiding;
                else
                    currentFearDecayRate = fearDecayRate_Idle;

                if (superiorInRange)
                    currentFearDecayModifier = fearDecayMod_NearSuperior;
                else
                    currentFearDecayModifier = 1;

                ChangeFear(-currentFearDecayRate * currentFearDecayModifier);

                yield return null;
            }
            else
                yield return new WaitForSeconds(fearDecayDelay);

            yield return null;
        }
    }

    protected virtual IEnumerator CheckRank()
    {
        while (true) 
        {
            // if this enemy is dead, it doesnt care if it has friends nearby
            if (CurrentStateID == FSMStateID.Dead)
                StopCoroutine(rankCheckCoroutine);

            // if this enemy is already fleeing, its fear is too high and its panicking, so it probably cant identify rank
            if (CurrentStateID == FSMStateID.Fleeing)
            {
                superiorInRange = false;
                yield return new WaitUntil(() => CurrentStateID != FSMStateID.Fleeing);
            }
            else
            {
                //check if theres a higher ranked member of same faction
                Collider[] rankChecks = Physics.OverlapSphere(transform.position, rankCheckRange);
                foreach (Collider c in rankChecks)
                {
                    if (c.gameObject.CompareTag(gameObject.tag) && gameObject.tag == "Cultist")
                    {

                        if (this is CultistAI cultist && (int)cultist.cultistRank < (int)c.GetComponent<CultistAI>().cultistRank)
                        {
                            superiorScript = c.GetComponent<CultistAI>();
                            superiorInRange = true;
                            break;
                        }
                        else
                        {
                            superiorScript = null;
                            superiorInRange = false;
                        }
                    }
                    else if (c.gameObject.CompareTag(gameObject.tag) && gameObject.tag == "Monster")
                    {
                        
                        if (this is MonsterAI monster && (int)monster.monsterRank < (int)c.GetComponent<MonsterAI>().monsterRank)
                        {
                            superiorScript = c.GetComponent<MonsterAI>();
                            superiorInRange = true;
                            break;
                        }
                        else
                        {
                            superiorScript = null;
                            superiorInRange = false;
                        }
                        
                    }
                }
            }

            yield return new WaitForSeconds(rankCheckDelay);
        }

    }

    #region HeadRotation
    public IEnumerator rotateHeadToCenter()
    {
        //Vector3 targetLookDir;
        //Quaternion targetRotation;
        Debug.LogWarning("Rotating Head to Center");

        do
        {
            viewCone.transform.localRotation = Quaternion.Slerp(viewCone.transform.localRotation, initialRotation, 4.0f * Time.deltaTime);
            yield return null;
        } while (Quaternion.Angle(viewCone.transform.localRotation, initialRotation) > 0.01f);
    }

    public IEnumerator rotateHeadToTarget(Vector3 targetPos)
    {
        Vector3 targetDir = viewCone.transform.position - targetPos;
        Quaternion targetRotation;
        targetRotation = Quaternion.Euler(targetDir) * viewCone.transform.rotation;

        Debug.LogWarning("Rotating Head to Target");

        while (Quaternion.Angle(viewCone.transform.rotation, targetRotation) > 0.01f)
        {
            viewCone.transform.rotation = Quaternion.RotateTowards(viewCone.transform.rotation, targetRotation, 5.0f);
            yield return null;
        }
    }
    #endregion

    #region Awareness

    //TODO: consider adding a callout system to this
    public virtual void ReportCanHear(GameObject source, Vector3 location, EHeardSoundCategory category, float intensity)
    {
        //this creature doesnt really care about noises its friends make
        if (!source.CompareTag(gameObject.tag))
        {
            awareness.ReportCanHear(source, location, category, intensity);

        }
        //Debug.Log("Heard Sound " + category + " at " + location + " with intensity of " + intensity);
    }

    public virtual void ReportCanSee(DetectableTarget target)
    {
        awareness.ReportCanSee(target);

        // only run if faction is different
        if (!target.gameObject.CompareTag(gameObject.tag)) 
        {
            Debug.Log("Saw" + target.gameObject.name);
        }
    }

    public void OnSuspicious(Vector3 soundLocation)
    {
        feedbackDisplay.text = "...What was that...?";

        investPos = soundLocation;
        //ChangeFear(onSusFearChange);
        if ( ChangeFear(onSusFearChange) && CurrentStateID != FSMStateID.Fleeing && CurrentStateID != FSMStateID.Suspicious && CurrentStateID != FSMStateID.Investigating)
            PerformTransition(Transition.HearsNoise);
    }

    public void OnDetected(GameObject target)
    {
        feedbackDisplay.text = "There you are " + target.name + "!";

        ChangeFear(onNoticedFearChange);
    }

    public void OnFullDetect(GameObject target)
    {
        feedbackDisplay.text = "I have you now " + target.name;

        ChangeFear(onDetectFearChange);
        fear += onDetectFearChange;
        fear = Mathf.Clamp(fear, 0f, 100f);
    }

    public void OnLostDetect(GameObject target)
    {
        feedbackDisplay.text = "Where are you " + target.name;

        ChangeFear(onLostDetectFearChange);
    }

    public void OnLostSuspicious()
    {
        feedbackDisplay.text = "Where did they go...";

        ChangeFear(onLostSusFearChange);
    }

    public void OnFullyLost()
    {
        feedbackDisplay.text = "Huh... I guess they got away...";

        ChangeFear(onFullyLostFearChange);

        //if (CurrentStateID != FSMStateID.Returning && CurrentStateID != FSMStateID.Fleeing && CurrentStateID != FSMStateID.Scanning)
            //StartCoroutine(DelayTransition(secUntilGiveUp, Transition.ContinuePatrol));
    }
    #endregion

    public IEnumerator DelayTransition(float delayLength, Transition targetTransition)
    {
        if (CurrentState.GetOutputState(targetTransition) == FSMStateID.None)
            Debug.LogWarning("Attempted delayed transition from " + CurrentState + " via " + targetTransition + " transition, But something went wrong");
        else
        {
            Debug.Log("Waiting " + delayLength + " seconds to perform transition");
            agent.isStopped = true;
            yield return new WaitForSeconds(delayLength);

            Debug.Log("performing transition" + targetTransition);
            PerformTransition(targetTransition);
            agent.isStopped = false;
        }
    }

    #region StateMachine

    protected override void FSMUpdate()
    {
        //if (CurrentState.ID == FSMStateID.Dead) return;

        CurrentState.Reason(playerTransform, transform);
        CurrentState.Act(playerTransform, transform);
        stateText.text = GetStateString();
        if (debugDraw)
        {
            Debug.DrawRay(transform.position, transform.forward * 5.0f, Color.red);
        }
    }

    private string GetStateString()
    {
        string state = "NONE";

        switch (CurrentStateID)
        {
            case FSMStateID.Patrolling:
                state = "PATROLLING";
                break;
            case FSMStateID.Scanning:
                state = "SCANNING";
                break;
            case FSMStateID.Suspicious:
                state = "SUSPICIOUS";
                break;
            case FSMStateID.Investigating:
                state = "INVESTIGATING";
                break;
            case FSMStateID.Hunting:
                state = "HUNTING";
                break;
            case FSMStateID.Attacking:
                state = "ATTACKING";
                break;
            case FSMStateID.Fleeing:
                state = "FLEEING";
                break;
            case FSMStateID.Returning:
                state = "RETURNING TO PATROL";
                break;
            case FSMStateID.Dead:
                state = "DEAD";
                break;
        }

        return state;
    }

    protected virtual void ConstructFSM()
    {
        //TODO: Implement other states
        PatrolState patrolState = new PatrolState(this);
        patrolState.AddTransition(Transition.Scan, FSMStateID.Scanning);
        patrolState.AddTransition(Transition.HearsNoise, FSMStateID.Suspicious);
        patrolState.AddTransition(Transition.SeesMovement, FSMStateID.Investigating);
        patrolState.AddTransition(Transition.Killed, FSMStateID.Dead);

        ScanState scanState = new ScanState(this);
        scanState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);
        scanState.AddTransition(Transition.HearsNoise, FSMStateID.Suspicious);
        scanState.AddTransition(Transition.SeesMovement, FSMStateID.Investigating);
        scanState.AddTransition(Transition.Killed, FSMStateID.Dead);

        ReturnState returnState = new ReturnState(this);
        returnState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);
        returnState.AddTransition(Transition.Killed, FSMStateID.Dead);

        SuspiciousState suspiciousState = new SuspiciousState(this);
        suspiciousState.AddTransition(Transition.FoundNothing, FSMStateID.Returning);
        suspiciousState.AddTransition(Transition.Killed, FSMStateID.Dead);

        FleeState fleeState = new FleeState(this);
        fleeState.AddTransition(Transition.FoundNothing, FSMStateID.Returning);
        fleeState.AddTransition(Transition.Killed, FSMStateID.Dead);

        DeadState deadState = new DeadState(this);


        AddFSMState(returnState);
        AddFSMState(patrolState);
        AddFSMState(scanState);
        AddFSMState(suspiciousState);
        AddFSMState(fleeState);
        AddFSMState(deadState);
    }
    #endregion

    #region Saving
    public object CaptureState()
    {
        return new SaveData
        {

            fear = fear,

            currentPathSlot = currentPathSlot,
            currentHuntSlot = currentHuntSlot,
            currentPathIndex = currentPathIndex,
            reversePath = reversePath,

            seenPlayer = seenPlayer,
            seenEnemy = seenEnemy,
            heardPlayer = heardPlayer,
            heardMonster = heardMonster,
            playerIdentityKnown = playerIdentityKnown,


            posX = gameObject.transform.position.x,
            posY = gameObject.transform.position.y,
            posZ = gameObject.transform.position.z,

            rotX = gameObject.transform.rotation.x,
            rotY = gameObject.transform.rotation.y,
            rotZ = gameObject.transform.rotation.z,
            rotW = gameObject.transform.rotation.w

        };
    }

    public void RestoreState(object state)
    {
        var saveData = (SaveData)state;

        GetComponent<Collider>().enabled = false;

        fear = saveData.fear;

        currentPathSlot = saveData.currentPathSlot;
        currentHuntSlot = saveData.currentHuntSlot;
        currentPathIndex = saveData.currentPathIndex;
        reversePath = saveData.reversePath;

        seenPlayer = saveData.seenPlayer;
        seenEnemy = saveData.seenEnemy;
        heardPlayer = saveData.heardPlayer;
        heardMonster = saveData.heardMonster;
        playerIdentityKnown = saveData.playerIdentityKnown;


        gameObject.transform.position = new Vector3(saveData.posX, saveData.posY, saveData.posZ);
        gameObject.transform.rotation = new Quaternion(saveData.rotX, saveData.rotY, saveData.rotZ, saveData.rotW);

        GetComponent<Collider>().enabled = true;
    }

    [Serializable]
    struct SaveData
    {

        public float posX, posY, posZ;
        public float rotX, rotY, rotZ, rotW;

        public float fear;

        public int currentPathSlot;
        public int currentHuntSlot;
        public int currentPathIndex;
        public bool reversePath;

        public bool seenPlayer;
        public bool seenEnemy;
        public bool heardPlayer;
        public bool heardMonster;
        public bool playerIdentityKnown;
    }
    #endregion
}
