using UnityEngine;
using TMPro;

public class DebugText : MonoBehaviour
{

    private static DebugText instance;
    public static DebugText Instance
    {
        get
        {
            if (!instance) instance = FindAnyObjectByType<DebugText>();
            return instance;
        }
    }

    public TextMeshProUGUI debugText;

    void Update()
    {
        debugText.text = $"FPS: {1 / Time.deltaTime:F0}\n";
    }
}