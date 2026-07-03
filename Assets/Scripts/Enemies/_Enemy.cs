using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

[RequireComponent(typeof(AwarenessSystem))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : AdvancedFSM, ISaveable
{
    [Header("Fear")]
    [SerializeField] public float fear;
    [SerializeField] [Range(0, 100)] public int fearThreshholdLow;
    [SerializeField] [Range(0, 100)] public int fearThreshholdHigh;
    [SerializeField] public float seenMovementFearChange;
    [SerializeField] public float heardNoiseFearChange;
    [SerializeField] public float seenKnownPlayerFearChange;

    [Header("AudioDetection")]
    [SerializeField] protected LayerMask audioBlockedBy;
    [SerializeField] public float hearingRange;

    [Header("VisionDetection")]
    [SerializeField] public float visionRadius;
    [Range(0, 360)]
    [SerializeField] public float visionAngle;

    [Header("References")]
    [SerializeField] private bool debugDraw;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private TMP_Text feedbackDisplay;
    [SerializeField] public GameObject viewCone;

    [Header("Slot Managers")]
    [SerializeField] public SlotManager patrolSlotManager;
    [SerializeField] public SlotManager huntSlotManager;
    [SerializeField] public SlotManager investigateSlotManager;

    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public GameObject investigateTarget;

    [HideInInspector] public int currentPathSlot = 0;
    [HideInInspector] public int currentHuntSlot = 0;
    [HideInInspector] public int currentInvestSlot = 0;
    [HideInInspector] public int currentPathIndex = 0;
    [HideInInspector] public bool reversePath = false;

    [HideInInspector] public bool seenPlayer = false;
    [HideInInspector] public bool seenEnemy = false;
    [HideInInspector] public bool heardPlayer = false;
    [HideInInspector] public bool heardMonster = false;
    [HideInInspector] public bool playerIdentityKnown = false;
    [HideInInspector] public Quaternion initialRotation;

    [HideInInspector] public Coroutine rotateCoroutine = null;

    AwarenessSystem awareness;

    private void Awake()
    {
        Initialize();
    }

    protected void Initialize()
    {
        initialRotation = viewCone.transform.localRotation;
        agent = GetComponent<NavMeshAgent>();
        awareness = GetComponent<AwarenessSystem>();
        ConstructFSM();
    }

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

    public virtual void ReportCanHear(GameObject source, Vector3 location, EHeardSoundCategory category, float intensity)
    {
        awareness.ReportCanHear(source, location, category, intensity);
        Debug.Log("Heard Sound " + category + " at " + location + " with intensity of " + intensity);
    }

    public virtual void ReportCanSee(DetectableTarget target)
    {
        awareness.ReportCanSee(target);
        Debug.Log("Saw" + target.gameObject.name);
    }

    public void OnSuspicious()
    {
        feedbackDisplay.text = "...What was that...?";
    }

    public void OnDetected(GameObject target)
    {
        feedbackDisplay.text = "There you are " + target.name + "!";
    }
    public void OnFullDetect(GameObject target)
    {
        feedbackDisplay.text = "I have you now " + target.name;
    }

    public void OnLostDetect(GameObject target)
    {
        feedbackDisplay.text = "Where are you " + target.name;
    }

    public void OnLostSuspicious()
    {
        feedbackDisplay.text = "Where did they go...";
    }

    public void OnFullyLost()
    {
        feedbackDisplay.text = "Huh... I guess they got away...";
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

        if (CurrentState.ID == FSMStateID.Patrolling)
            state = "PATROLLING";
        else if (CurrentState.ID == FSMStateID.Scanning)
            state = "SCANNING";
        else if (CurrentState.ID == FSMStateID.InvestigatingSound)
            state = "INVESTIGATING NOISE";
        else if (CurrentState.ID == FSMStateID.InvestigatingVisual)
            state = "INVESTIGATING MOVEMENT";
        else if (CurrentState.ID == FSMStateID.HuntingPlayer)
            state = "HUNTING PLAYER";
        else if (CurrentState.ID == FSMStateID.AttackingPlayer)
            state = "ATTACKING PLAYER";
        else if (CurrentState.ID == FSMStateID.HuntingEnemy)
            state = "HUNTING ENEMY";
        else if (CurrentState.ID == FSMStateID.AttackingEnemy)
            state = "ATTACKING ENEMY";
        else if (CurrentState.ID == FSMStateID.Fleeing)
            state = "FLEEING";
        else if (CurrentState.ID == FSMStateID.Returning)
            state = "RETURNING TO PATROL";
        else if (CurrentState.ID == FSMStateID.Dead)
            state = "DEAD";

        return state;
    }

    protected virtual void ConstructFSM()
    {
        //TODO: Implement other states

        PatrolState patrolState = new PatrolState(this);
        patrolState.AddTransition(Transition.Scan, FSMStateID.Scanning);
        patrolState.AddTransition(Transition.HearsNoise, FSMStateID.InvestigatingSound);
        patrolState.AddTransition(Transition.SeesMovement, FSMStateID.InvestigatingVisual);

        ScanState scanState = new ScanState(this);
        scanState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);

        ReturnState returnState = new ReturnState(this);
        returnState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);

        AddFSMState(returnState);
        AddFSMState(patrolState);
        AddFSMState(scanState);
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
