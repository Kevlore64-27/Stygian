using UnityEngine;

public class CultistAI : Enemy
{
    /*
    public void AudioDetect(Vector3 audioPos, GameObject source)
    {
        Vector3 audioDirection = viewCone.gameObject.transform.position - audioPos;
        float audioDistance = audioDirection.magnitude;

        //if (Physics.Raycast(viewCone.gameObject.transform.position, audioDirection, out RaycastHit hit, audioDistance, audioBlockedBy))
        {
            //if (hit.collider.gameObject.CompareTag("AudioSource"))
            { 
                //getting here means there is a clear line of sight to the audio source
                if (fear < fearThreshholdHigh)
                {
                    investigateTarget = source;

                    if (currentInvestSlot != -1)
                    {
                        investigateSlotManager.ReleaseSlot(currentInvestSlot, gameObject);
                        currentInvestSlot = -1;
                    }

                    if(!investigateSlotManager.destinationOccupants.ContainsKey(gameObject))
                        currentInvestSlot = investigateSlotManager.ReserveSpecificSlot(gameObject, investigateTarget);

                    if(CurrentState.ID != FSMStateID.InvestigatingSound)
                    {
                        fear += heardNoiseFearChange;
                        PerformTransition(Transition.HearsNoise);
                    }
                }
                //else if(fear > fearThreshholdHigh)
                    //PerformTransition(Transition.Flee);
                
            }
        }
    }
    */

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
