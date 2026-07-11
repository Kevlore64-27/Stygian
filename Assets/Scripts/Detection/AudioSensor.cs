using UnityEngine;

[RequireComponent (typeof(Enemy))]
public class AudioSensor : MonoBehaviour
{
    Enemy linkedAI;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        linkedAI = GetComponent<Enemy>();
        AISensorManager.Instance.Register(this);
    }

    void Update()
    {

    }

    public void OnHeardSound(GameObject source, Vector3 location, EHeardSoundCategory category, float intensity)
    {
        if (Vector3.Distance(location, linkedAI.viewCone.transform.position) > linkedAI.hearingRange)
            return;
        if (source.CompareTag(gameObject.tag))
            return;

        linkedAI.ReportCanHear(source, location, category, intensity);
    }

    private void OnDestroy()
    {
        if (AISensorManager.Instance != null)
        {
            AISensorManager.Instance.Unregister(this);
        }
    }
}
