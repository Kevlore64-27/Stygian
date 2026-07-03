using System;
using System.Collections;
using UnityEngine;

public class AudioDetectionSource : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField] private LayerMask audioDetectionLayer;
    [SerializeField] public string parentCreatureTag;
    [SerializeField] private float radiusMultiplier = 1f;
    [SerializeField] private float secUntilDecay = 2f;

    [SerializeField] private SlotManager investManager;

    public void EmitAudio(float detectionVolume)
    {
        SphereCollider col = GetComponent<SphereCollider>();
        investManager = GameObject.FindGameObjectWithTag("Investigate Slot Manager").GetComponent<SlotManager>();
        col.radius = detectionVolume * radiusMultiplier;
        col.enabled = true;
        investManager.AddNewSlot(gameObject);
        gameObject.transform.parent = investManager.gameObject.transform;
        StartCoroutine(InvestigateTimer());
    }

    IEnumerator InvestigateTimer()
    {
        yield return new WaitForSeconds(secUntilDecay);
        try
        {
            if (investManager.destinationOccupants.TryGetValue(gameObject, out GameObject test))
            {
                if (test != null)
                {
                    yield return new WaitUntil(() => test == null);
                }
            }
        }
        finally
        {
            investManager.RemoveSlot(gameObject);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(parentCreatureTag)) //ensures that a creature is not alerted by their own/allied footsteps  
        {
            if (other.gameObject.CompareTag("Cultist"))
            {
                //other.GetComponent<CultistAI>().AudioDetect(transform.position, gameObject);
                GetComponent<SphereCollider>().enabled = false;
            }
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(gameObject.transform.position, GetComponent<SphereCollider>().radius);
    }
}
