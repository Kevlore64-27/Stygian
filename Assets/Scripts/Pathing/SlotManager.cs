using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class SlotManager : MonoBehaviour
{
    private Color[] slotColours = new Color[] { Color.green, Color.blue, Color.red, Color.yellow, Color.white, Color.black };

    private List<GameObject> slotsAroundObject;
    public List<GameObject> destinationPositions;

    public float distance = 4.0f;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        slotsAroundObject = new List<GameObject>();
        for (int i = 0; i < destinationPositions.Count; i++)
        {
            slotsAroundObject.Add(null);
        }
    }

    public Vector3 GetSlotPosition(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < destinationPositions.Count)
        {
            return destinationPositions[slotIndex].transform.position;
        }
        return new Vector3(0,0,0);
    }

    public int ReserveSlotAroundObject(GameObject qAgent)
    {
        if (qAgent == null) { return -1; }

        int slotIndex = -1;
        float shortestDistance = Mathf.Infinity;
    
        for(int i = 0;i < slotsAroundObject.Count; i++)
        {
            if(slotsAroundObject[i] == null)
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
