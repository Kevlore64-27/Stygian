using TMPro;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.UI.Image;

public class Enemy : AdvancedFSM, ISaveable
{
    [SerializeField] public float fear;
    [SerializeField] public float seenPlayerFearIncrease;
    [SerializeField] public float seenKnownPlayerFearDecrease;

    [Header("References")]
    [SerializeField] private bool debugDraw;
    [SerializeField] private TMP_Text stateText;

    [Header("Slot Managers")]
    [SerializeField] public SlotManager patrolSlotManager;
    [SerializeField] public SlotManager huntSlotManager;

    [HideInInspector] public NavMeshAgent agent;

    [HideInInspector] public int currentPathSlot = -1;
    [HideInInspector] public int currentHuntSlot = -1;
    [HideInInspector] public int currentPathIndex = 0;
    [HideInInspector] public bool reversePath = false;

    [HideInInspector] public bool seenPlayer = false;
    [HideInInspector] public bool seenEnemy = false;
    [HideInInspector] public bool heardPlayer = false;
    [HideInInspector] public bool heardMonster = false;
    [HideInInspector] public bool playerIdentityKnown = false;

    private void Awake()
    {
        Initialize();
    }

    protected void Initialize()
    {
        agent = GetComponent<NavMeshAgent>();

        ConstructFSM();
    }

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


    #region StateMachine

    private string GetStateString()
    {
        string state = "NONE";

        if (CurrentState.ID == FSMStateID.Patrolling)
            state = "PATROLLING";
        else if (CurrentState.ID == FSMStateID.Scanning)
            state = "Scanning";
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

    private void ConstructFSM()
    {
        //TODO: Implement other states

        PatrolState patrolState = new PatrolState(this);
        patrolState.AddTransition(Transition.HearsNoise, FSMStateID.InvestigatingSound);
        patrolState.AddTransition(Transition.SeesMovement, FSMStateID.InvestigatingVisual);
        patrolState.AddTransition(Transition.Scan, FSMStateID.Scanning);

    }
    #endregion

    #region Saving
    public object CaptureState()
    {
        return new SaveData
        {

        };
    }

    public void RestoreState(object state)
    {
        
    }

    struct SaveData
    {

    }
    #endregion
}
