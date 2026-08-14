using UnityEngine;

public class CultistAI : Enemy
{

    public eCultistRank cultistRank;

    [Header("Spells")]
    [SerializeField] public Enemy_SpellBook spellBook;

    public override void ReportCanSee(DetectableTarget target)
    {
        awareness.ReportCanSee(target);

        // only run if faction is different
        if (!target.gameObject.CompareTag(gameObject.tag))
        {
            if (!target.gameObject.CompareTag("Player"))
            {
                fear += onSeePlayerFearChange;
                fear = Mathf.Clamp(fear, 0, 100);
            }
        }
        Debug.Log("Saw" + target.gameObject.name);
    }
    protected override void ConstructFSM()
    {
        //TODO: Implement other states
        PatrolState patrolState = new PatrolState(this);
        patrolState.AddTransition(Transition.Scan, FSMStateID.Scanning);
        patrolState.AddTransition(Transition.HearsNoise, FSMStateID.Suspicious);
        patrolState.AddTransition(Transition.SeesMovement, FSMStateID.Investigating);
        patrolState.AddTransition(Transition.Killed, FSMStateID.Dead);
        patrolState.AddTransition(Transition.Flee, FSMStateID.Fleeing);

        ScanState scanState = new ScanState(this);
        scanState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);
        scanState.AddTransition(Transition.HearsNoise, FSMStateID.Suspicious);
        scanState.AddTransition(Transition.SeesMovement, FSMStateID.Investigating);
        scanState.AddTransition(Transition.Killed, FSMStateID.Dead);
        scanState.AddTransition(Transition.Flee, FSMStateID.Fleeing);

        ReturnState returnState = new ReturnState(this);
        returnState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);
        returnState.AddTransition(Transition.Killed, FSMStateID.Dead);
        returnState.AddTransition(Transition.Flee, FSMStateID.Fleeing);

        SuspiciousState suspiciousState = new SuspiciousState(this);
        suspiciousState.AddTransition(Transition.FoundNothing, FSMStateID.Returning);
        suspiciousState.AddTransition(Transition.Killed, FSMStateID.Dead);
        suspiciousState.AddTransition(Transition.Flee, FSMStateID.Fleeing);

        FleeState fleeState = new FleeState(this);
        fleeState.AddTransition(Transition.ContinuePatrol, FSMStateID.Returning);
        fleeState.AddTransition(Transition.Killed, FSMStateID.Dead);

        DeadState deadState = new DeadState(this);


        AddFSMState(returnState);
        AddFSMState(patrolState);
        AddFSMState(scanState);
        AddFSMState(suspiciousState);
        AddFSMState(fleeState);
        AddFSMState(deadState);
    }
}
