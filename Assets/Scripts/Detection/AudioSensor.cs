using UnityEngine;

[RequireComponent (typeof(Enemy))]
public class AudioSensor : MonoBehaviour
{
    [SerializeField] Enemy linkedAI;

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
        //sound categories in this if statement are always heard, regardless of distance
        if (category != EHeardSoundCategory.Roar)
        {
            if (Vector3.Distance(location, linkedAI.viewCone.transform.position) > linkedAI.hearingRange)
                return;
        }

        //sound categories in this if statement have interaction between friendly AND hostile factions
        if (category != EHeardSoundCategory.DeathRattle)
        {
            if (source.CompareTag(gameObject.tag))
                return;
        }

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
