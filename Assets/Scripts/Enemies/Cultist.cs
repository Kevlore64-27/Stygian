using UnityEngine;

public class CultistAI : Enemy
{

    public eCultistRank cultistRank;

    protected override void ConstructFSM()
    {
        //TODO: Implement other states

        PatrolState patrolState = new PatrolState(this);
        patrolState.AddTransition(Transition.Scan, FSMStateID.Scanning);
        patrolState.AddTransition(Transition.HearsNoise, FSMStateID.InvestigatingSound);
        patrolState.AddTransition(Transition.SeesMovement, FSMStateID.InvestigatingVisual);

        ScanState scanState = new ScanState(this);
        scanState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);
        scanState.AddTransition(Transition.HearsNoise, FSMStateID.InvestigatingSound);
        scanState.AddTransition(Transition.SeesMovement, FSMStateID.InvestigatingVisual);

        ReturnState returnState = new ReturnState(this);
        returnState.AddTransition(Transition.ContinuePatrol, FSMStateID.Patrolling);

        SearchAudioState searchAudioState = new SearchAudioState(this);
        searchAudioState.AddTransition(Transition.FoundNothing, FSMStateID.Returning);

        AddFSMState(returnState);
        AddFSMState(patrolState);
        AddFSMState(scanState);
        AddFSMState(searchAudioState);
    }
}
