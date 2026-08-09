using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public abstract class FSMState 
{
    public Dictionary<Transition, FSMStateID> map = new Dictionary<Transition, FSMStateID>();
    protected FSMStateID stateID;
    public FSMStateID ID {  get { return stateID; } }
    protected Vector3 destPos;
    protected Transform[] waypoints;
    protected float curRotSpeed;
    protected float curSpeed;

    public void AddTransition(Transition transition, FSMStateID id)
    {
        
        // Check if any one of the args is invallid
        if (transition == Transition.None || id == FSMStateID.None)
        {
            Debug.LogWarning("FSMState: Null transition not allowed");
            return;
        }

        //Since this is a Deterministc FSM,
        //Check if the current transition was already inside the map
        if (map.ContainsKey(transition))
        {
            Debug.LogWarning("FSMState ERROR: transition is already inside the map");
            return;
        }

        map.Add(transition, id);
        //Debug.Log("Added : " + transition + " with ID : " + id);
    }

    public void DeleteTransition(Transition transition) 
    {
        //Check for Null Transition
        if (transition == Transition.None)
        {
            Debug.LogError("FSMState ERROR: Null Transition is not allowed");
            return;
        }

        //Check if the pair is inside the map before deleting
        if (map.ContainsKey(transition))
        {
            map.Remove(transition);
            return;
        }
        Debug.LogError("FSMState ERROR: Transition passed was not on this State's List");
    }

    public FSMStateID GetOutputState(Transition transition) 
    {
        // Check for NullTransition
        if (transition == Transition.None)
        {
            Debug.LogError("FSMState ERROR: NullTransition is not allowed");
            return FSMStateID.None;
        }

        //Check if the map has this transition
        if (map.ContainsKey(transition))
        {
            return map[transition];
        }

        Debug.LogError("FSMState ERROR: " + transition + "Transition passed to the State was not on the list");
        return FSMStateID.None;
    }

    public virtual void EnterStateInit()
    {

    }

    public abstract void Reason(Transform player, Transform npc);

    public abstract void Act(Transform player, Transform npc);

    public virtual void FindNextPoint()
    {
        int randomIndex = Random.Range(0, waypoints.Length);
        destPos = waypoints[randomIndex].position;
    }

    protected virtual bool IsInCurrentRange(Transform transform, Vector3 pos, int range)
    {
        bool inRange = false;
        float difInY = Mathf.Abs(pos.y - transform.position.y);
        NavMeshAgent agentRef = transform.GetComponent<NavMeshAgent>();

        //as long as a target destination is generally on the same Y as the agent, we can consider as having the same Y
        if (difInY > agentRef.stoppingDistance && difInY < agentRef.height)
            pos.y = transform.position.y;

        float dist = Vector3.Distance(transform.position, pos);
        if (dist <= range)
        {
            inRange = true;
        }
        return inRange;
    }
}
