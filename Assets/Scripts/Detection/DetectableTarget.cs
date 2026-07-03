using UnityEngine;

public class DetectableTarget : MonoBehaviour
{
    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    { 
        DetectableTargetManager.Instance.Register(this);
    }

    private void OnDestroy()
    {
        if (DetectableTargetManager.Instance != null)
            DetectableTargetManager.Instance.Unregister(this);
    }
}
