using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class SlotManager : MonoBehaviour
{
    private Color[] slotColours = new Color[] { Color.green, Color.blue, Color.red, Color.yellow, Color.white, Color.black };

    [SerializeField] private List<GameObject> slotsAroundObject;
    public List<GameObject> destinationPositions;
    public Dictionary<GameObject, GameObject> destinationOccupants;    //key: destinationPositions | value: slotsAroundObject
                                                                        

    public float distance = 4.0f;
  //public bool removeAfterRelease = false;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        slotsAroundObject = new List<GameObject>();
        destinationOccupants = new Dictionary<GameObject, GameObject>();
        for (int i = 0; i < destinationPositions.Count; i++)
        {
            slotsAroundObject.Add(null);
        }
    }

    public void AddNewSlot(GameObject objectToBeAdded)
    {
        destinationPositions.Add(objectToBeAdded);
        slotsAroundObject.Add(null);
    }

    public void RemoveSlot(GameObject objectToBeRemoved, int slotIndex = -1, GameObject slotHolder = null)
    {
        if (slotHolder == null)
        {
            if (destinationOccupants.TryGetValue(objectToBeRemoved, out GameObject foundOccupant))
                slotHolder = foundOccupant;
            else
                slotHolder = null;
        }

        if (slotIndex == -1 && slotHolder != null)
        {
            for (int i = 0; i < slotsAroundObject.Count; i++)
                if (slotsAroundObject[i] == slotHolder)
                        slotIndex = i;
        }

        if (slotHolder != null || slotIndex != -1) 
            ReleaseSlot(slotIndex, slotHolder);             //if the slot is occupied, release it before removing it
        slotsAroundObject.Remove(slotHolder);
        destinationPositions.Remove(objectToBeRemoved);
    }

    public Vector3 GetSlotPosition(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < destinationPositions.Count)
        {
            return destinationPositions[slotIndex].transform.position;
        }
        return new Vector3(0,0,0);
    }

    public int ReserveSpecificSlot(GameObject qAgent, GameObject targetObject)
    {
        if (qAgent == null || targetObject == null) { return -1; }

        int slotIndex = -1;
        for (int i = 0;i < destinationPositions.Count; i++)
        {
            if (destinationPositions[i] == targetObject)
            {
                slotIndex = i;
            }
        }

        if (slotIndex != -1)
        {
            slotsAroundObject[slotIndex] = qAgent;
            if (destinationPositions[slotIndex] == null)
                destinationOccupants.Add(destinationPositions[slotIndex], qAgent);
        }

        return slotIndex;
    }
    public int ReserveSlotAtRange(GameObject qAgent, float desiredDistance)
    {
        if (qAgent == null) { return -1; }

        int slotIndex = -1;
        float shortestDistance = Mathf.Infinity;

        for (int i = 0; i < slotsAroundObject.Count; i++)
        {
            //check that the slot is empty
            if (slotsAroundObject[i] == null)
            {
                Vector3 slotPosition = GetSlotPosition(i);
                float distance = (slotPosition = qAgent.transform.position).sqrMagnitude;

                //if the distance is farther than the desired minimum, return that slot
                if (distance < desiredDistance)
                {
                    if (distance < shortestDistance)
                    {
                        shortestDistance = distance;
                        slotIndex = i;
                    }
                }
            }
        }

        if (slotIndex != -1)
        {
            slotsAroundObject[slotIndex] = qAgent;
            if (destinationPositions[slotIndex] == null)
                destinationOccupants.Add(destinationPositions[slotIndex], qAgent);
        }
        else    
        {
            //if there still isnt a chosen slot, we try again, using the regular reserve
            slotIndex = ReserveClosestSlot(qAgent);
        }


        return slotIndex;
    }
    public int ReserveClosestSlot(GameObject qAgent)
    {
        if (qAgent == null) { return -1; }

        int slotIndex = -1;
        float shortestDistance = Mathf.Infinity;

        for (int i = 0; i < slotsAroundObject.Count; i++)
        {
            if (slotsAroundObject[i] == null)
            {
                Vector3 slotPosition = GetSlotPosition(i);
                float distance = (slotPosition = qAgent.transform.position).sqrMagnitude;
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    slotIndex = i;
                }
            }
        }

        if (slotIndex != -1)
        {
            slotsAroundObject[slotIndex] = qAgent;
            if (destinationPositions[slotIndex] == null)
                destinationOccupants.Add(destinationPositions[slotIndex], qAgent);
        }

        return slotIndex;
    }

    public int FindNumberOfEmptySlots()
    {
        int numSlots = 0;
        for(int slotIndex = 0; slotIndex< slotsAroundObject.Count; slotIndex++)
        {
            if( slotsAroundObject[slotIndex] == null)
            {
                numSlots++;
            }
        }
        return numSlots;
    }

    public void ReleaseSlot(int slotIndex, GameObject go)
    {
        if (slotIndex >= 0 && slotIndex < slotsAroundObject.Count)
        {
            if (go == slotsAroundObject[slotIndex])
            {
                destinationOccupants.Remove(slotsAroundObject[slotIndex]);
                slotsAroundObject[slotIndex] = null;
            }
        }
    }

    public void DebugDrawSlots()
    {
        if (slotsAroundObject == null) return;
        if (slotsAroundObject.Count != destinationPositions.Count) return;

        Color c = Color.green;
        for (int slotIndex = 0; slotIndex < destinationPositions.Count; slotIndex++) 
        {
            if (slotsAroundObject[slotIndex] == null)
            {
                c = Color.black;
            }
            else
            {
                if (slotIndex<slotColours.Length)
                    c = slotColours[slotIndex];
            }
            Gizmos.color = c;
            Gizmos.DrawWireSphere(GetSlotPosition(slotIndex), 0.5f);
            Debug.DrawRay(transform.position, (GetSlotPosition(slotIndex) - transform.position).normalized, c); 
            Debug.DrawRay(transform.position, transform.forward * 5.0f, Color.cyan);
        }

    }
    void OnDrawGizmosSelected()
    {
        DebugDrawSlots();
    }
}
