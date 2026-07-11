using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    Transform cameraPos;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (Camera.main != null)
            cameraPos = Camera.main.transform;

    }

    void LateUpdate()
    {
        if (cameraPos != null)
            transform.LookAt(transform.position + cameraPos.rotation * Vector3.forward, cameraPos.rotation * Vector3.up);
    }
}