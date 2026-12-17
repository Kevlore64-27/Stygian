using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DetectableTargetManager : MonoBehaviour
{
    private static DetectableTargetManager instance;
    public static DetectableTargetManager Instance
    {
        get
        {
            if (!instance) instance = FindAnyObjectByType<DetectableTargetManager>();
            return instance;
        }
    }

    public List<DetectableTarget> allTargets = new List<DetectableTarget>();

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        instance = this;
    }

    public void Register(DetectableTarget target)
    {
        allTargets.Add(target);
    }

    public void Unregister(DetectableTarget target)
    {
        allTargets.Remove(target);
    }
}
