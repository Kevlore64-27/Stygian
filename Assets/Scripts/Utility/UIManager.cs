using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<UIManager>();
            return instance;
        }
    }

    [SerializeField] public Camera mainCamera;
    public Vector3 targetPosition;
    public LayerMask mouseTargetLayer;


    // Update is called once per frame
    void Update()
    {
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.value);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, mouseTargetLayer))
        {
            targetPosition = hit.point;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawCube(targetPosition, new Vector3(0.5f,0.5f,0.5f));
    }
}
