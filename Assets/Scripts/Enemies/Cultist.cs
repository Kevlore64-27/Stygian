using UnityEngine;

public class CultistAI : Enemy
{
    public void AudioDetect(Vector3 audioPos)
    {
        Vector3 audioDirection = viewCone.gameObject.transform.position - audioPos;
        float audioDistance = audioDirection.magnitude;

        if (Physics.Raycast(viewCone.gameObject.transform.position, audioDirection, out RaycastHit hit, audioDistance, audioBlockedBy))
        {
            if (hit.collider.gameObject.CompareTag("AudioSource"))
            {
                //getting here means there is a clear line of sight to the audio source
                if(fear < fearThreshholdHigh)
                {
                    fear += heardNoiseFearChange;
                }
                PerformTransition(Transition.HearsNoise);
            }
        }
    }


    protected override void ConstructFSM()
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
}
