using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Timeline;
using UnityEngine.UI;
using UnityEngine.UIElements;


[RequireComponent(typeof(SaveableEntity))]
[RequireComponent(typeof(AwarenessSystem))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : AdvancedFSM, ISaveable
{
    public enum eCultistRank
    {
        NULL = 0,
        Initiate = 1,
        Sentinel = 2,
        Apprentice = 3,
        Prophet = 4
    }

    public enum eMonsterRank
    {
        NULL = 0,
        Decayed = 1,
        Brute = 2,
        Wicker = 3,
        Warden = 4,
    }

    // action event for nearby members of the same faction to subscribe to. triggers when this enemy takes damage
    protected event Action OnWitnessTakeDamage;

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
    [SerializeField] public float onSuperiorDamagedFearChange;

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

    [Header("Resistances")]
    [SerializeField] public float health;
    [SerializeField] private float maxHealth;
    [SerializeField] public int markResist;
    public bool isMarked;
    [SerializeField] public int silenceResist;
    public bool isSilenced = false;

    [Header("References")]
    [SerializeField] public GameObject S_N_Indicator;
    [SerializeField] public GameObject N_D_Indicator;
    [SerializeField] public GameObject IndicatorParent;
    [SerializeField] private bool debugDraw;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private TMP_Text feedbackDisplay;
    [SerializeField] public GameObject spellSilencedIndicator;
    [SerializeField] public GameObject spellMarkedIndicator;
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
    [HideInInspector] public bool hiding = false;
     public bool isDead = false;
     public bool isDesicated = false;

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
    [HideInInspector] public Coroutine delayTransitionCoroutine = null;


    [HideInInspector] public AwarenessSystem awareness;

    private void Awake()
    {
        health = maxHealth;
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

        if (delayTransitionCoroutine != null)
        {
            StopCoroutine(delayTransitionCoroutine);
            delayTransitionCoroutine = null;
        }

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

                            //subscribe to the superiors recieved damage event so we can react when 
                            superiorScript.OnWitnessTakeDamage += WitnessDamageToFriendly;
                            break;
                        }
                        else
                        {
                            if (superiorScript != null)
                                superiorScript.OnWitnessTakeDamage -= WitnessDamageToFriendly;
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
    
    public void WitnessDamageToFriendly()
    {
        Debug.Log(gameObject.name + " Has witnessed their friend take damage! " +
            "\nfear has gone from " + fear + " to " + (fear + onSuperiorDamagedFearChange));
        ChangeFear(onSuperiorDamagedFearChange);
    }

    #region Spell Interaction
    
    public virtual IEnumerator BecomeSilenced(int silencePower, float silenceDur)
    {
        if (silencePower >= silenceResist)
        {
            //apply the silenced condition for x duration
            isSilenced = true;

            //display a hud element to show this enemy is silenced
            UnityEngine.UI.Image spellConditionImage = spellSilencedIndicator.GetComponent<UnityEngine.UI.Image>();

            spellConditionImage.enabled = true;
            spellConditionImage.sprite = SpellManager.Instance.spellLookup[BaseSpell.eSpellType.Silence.ToString()].spellImage;

            yield return new WaitForSeconds(silenceDur);

            //disable the hud element
            spellConditionImage.enabled = false;
            spellConditionImage.sprite = null;

        }
        else
        {
            //communicate to the player that the spell wont work on this enemy
            yield return null;
        }
        isSilenced = false;

    }

    public virtual IEnumerator BecomeMarked(int markPower, float markDur)
    {
        if (markPower >= markResist)
        {
            //apply the marked condition for x duration
            isMarked = true;

            //display a hud element to show this enemy is marked
            UnityEngine.UI.Image spellConditionImage = spellMarkedIndicator.GetComponent<UnityEngine.UI.Image>();

            spellConditionImage.enabled = true;
            spellConditionImage.sprite = SpellManager.Instance.spellLookup[BaseSpell.eSpellType.Mark.ToString()].spellImage;

            yield return new WaitForSeconds(markDur);

            //disable the hud element
            spellConditionImage.enabled = false;
            spellConditionImage.sprite = null;

        }
        else
        {
            //communicate to the player that the spell wont work on this enemy
            yield return null;
        }
        isMarked = false;
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        isMarked = false;

        UnityEngine.UI.Image spellConditionImage = spellMarkedIndicator.GetComponent<UnityEngine.UI.Image>();
        spellConditionImage.enabled = false;
        spellConditionImage.sprite = null;

        if (health <= 0)
            PerformTransition(Transition.Killed);

        OnWitnessTakeDamage?.Invoke();
    }

    public void RegainHealth(float healthToAdd)
    {
        Debug.Log("Healing " + gameObject.name + " by " + healthToAdd);
        health = Mathf.Clamp(health+ healthToAdd, 0, maxHealth);
    }

    #endregion

    #region HeadRotation
    public IEnumerator rotateHeadToCenter()
    {
        //Vector3 targetLookDir;
        //Quaternion targetRotation;
        //Debug.LogWarning("Rotating Head to Center");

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

        //Debug.LogWarning("Rotating Head to Target");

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
        Debug.LogWarning("Heard Sound " + category + " at " + location + " with intensity of " + intensity);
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
        //if ( ChangeFear(onSusFearChange) && CurrentStateID != FSMStateID.Fleeing && CurrentStateID != FSMStateID.Suspicious && CurrentStateID != FSMStateID.Investigating)
        
        if (CurrentState.map.ContainsKey(Transition.HearsNoise))
            PerformTransition(Transition.HearsNoise);
    }

    public void OnDetected(GameObject target)
    {
        feedbackDisplay.text = "There you are " + target.name + "!";

        ChangeFear(onNoticedFearChange);
        //if (ChangeFear(onNoticedFearChange))
        //PerformTransition(Transition.HearsNoise);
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
    public IEnumerator DelayTransition(float delayLength, Transition targetTransition)
    {
        if (CurrentState.map.ContainsKey(targetTransition))
        {
            Debug.Log("Waiting " + delayLength + " seconds to perform transition");
            agent.isStopped = true;
            yield return new WaitForSeconds(delayLength);

            if (CurrentState.map.ContainsKey(targetTransition))
            {
                Debug.Log("Performing transition" + targetTransition);
                PerformTransition(targetTransition);
                agent.isStopped = false;
            }
            else
                Debug.Log("Cannot continue delayed transition. Transition null in current state");
        }
        else
            Debug.Log("Cannot start delayed transition. Transition null in current state");


        StopCoroutine(delayTransitionCoroutine);
        delayTransitionCoroutine = null;
    }

    #endregion

    #region Saving
    public object CaptureState()
    {
        return new SaveData
        {
            isDead_Save = isDead,
            isDesicated_Save = isDesicated,

            fear_Save = fear,
            health_Save = health,

            currentPathSlot_Save = currentPathSlot,
            currentHuntSlot_Save = currentHuntSlot,
            currentPathIndex_Save = currentPathIndex,
            reversePath_Save = reversePath,

            seenPlayer_Save = seenPlayer,
            seenEnemy_Save = seenEnemy,
            heardPlayer_Save = heardPlayer,
            heardMonster_Save = heardMonster,
            playerIdentityKnown_Save = playerIdentityKnown,


            posX_Save = gameObject.transform.position.x,
            posY_Save = gameObject.transform.position.y,
            posZ_Save = gameObject.transform.position.z,

            rotX_Save = gameObject.transform.rotation.x,
            rotY_Save = gameObject.transform.rotation.y,
            rotZ_Save = gameObject.transform.rotation.z,
            rotW_Save = gameObject.transform.rotation.w

        };
    }

    public void RestoreState(object state)
    {
        var saveData = (SaveData)state;

        GetComponent<Collider>().enabled = false;

        isDead = saveData.isDead_Save;
        isDesicated = saveData.isDead_Save;

        fear = saveData.fear_Save;
        health = saveData.health_Save;

        currentPathSlot = saveData.currentPathSlot_Save;
        currentHuntSlot = saveData.currentHuntSlot_Save;
        currentPathIndex = saveData.currentPathIndex_Save;
        reversePath = saveData.reversePath_Save;

        seenPlayer = saveData.seenPlayer_Save;
        seenEnemy = saveData.seenEnemy_Save;
        heardPlayer = saveData.heardPlayer_Save;
        heardMonster = saveData.heardMonster_Save;
        playerIdentityKnown = saveData.playerIdentityKnown_Save;

        gameObject.transform.position = new Vector3(saveData.posX_Save, saveData.posY_Save, saveData.posZ_Save);
        gameObject.transform.rotation = new Quaternion(saveData.rotX_Save, saveData.rotY_Save, saveData.rotZ_Save, saveData.rotW_Save);

        GetComponent<Collider>().enabled = true;
    }

    [Serializable]
    struct SaveData
    {
        public bool isDead_Save;
        public bool isDesicated_Save;

        public float posX_Save, posY_Save, posZ_Save;
        public float rotX_Save, rotY_Save, rotZ_Save, rotW_Save;

        public float fear_Save;
        public float health_Save;

        public int currentPathSlot_Save;
        public int currentHuntSlot_Save;
        public int currentPathIndex_Save;
        public bool reversePath_Save;

        public bool seenPlayer_Save;
        public bool seenEnemy_Save;
        public bool heardPlayer_Save;
        public bool heardMonster_Save;
        public bool playerIdentityKnown_Save;
    }
    #endregion
}
