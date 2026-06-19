using System;
using UnityEngine;

public class AudioDetectionSource : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField] private LayerMask audioDetectionLayer;
    [SerializeField] private float radiusMultiplier = 1f;

    public void EmitAudio(float detectionVolume)
    {
        SphereCollider col = GetComponent<SphereCollider>();
        col.radius = detectionVolume * radiusMultiplier;
        col.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Cultist"))
        {
            other.GetComponent<CultistAI>().AudioDetect(transform.position);
            GetComponent<SphereCollider>().enabled = false;
        }
    }
}
