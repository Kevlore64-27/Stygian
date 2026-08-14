using UnityEngine;

public class MonsterAI : Enemy
{

    public eMonsterRank monsterRank;

    [Header("Spells")] 
    [SerializeField] public Enemy_SpellBook spellBook;      // please note that the only spell a monster should have access to is Cannibalize

    protected override void ConstructFSM()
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
