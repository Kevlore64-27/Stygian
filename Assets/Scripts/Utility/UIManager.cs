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
    public enum EControlMethod
    {
        NULL = default,
        KBM,
        Gamepad
    }

    [Header("Mouse Control")]
    [SerializeField] public Camera mainCamera;
    [SerializeField] public Vector3 targetPosition;
    [SerializeField] public GameObject posRef;
    [SerializeField] public LayerMask mouseTargetLayer;

    public EControlMethod activeControl;
    private Vector2 prevMousePos = Vector2.zero;

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.Instance == null) return;

        // track which input method was most recently used by the player. 
        if (prevMousePos != Mouse.current.position.value)
            activeControl = EControlMethod.KBM;
        if (PlayerController.Instance.playerInputHandler.RotationInput.magnitude != 0f)
            activeControl = EControlMethod.Gamepad;

        //update where the player is looking based on the most recent input method
        if (activeControl == EControlMethod.KBM)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.value);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, mouseTargetLayer))
            {
                targetPosition.x = hit.point.x;
                targetPosition.y = hit.point.y;
            }
        }
        else if (activeControl == EControlMethod.Gamepad)
        {
            if (PlayerController.Instance.twinStickMode)
            {
                //limit distance of targetPos from player
            }
            else
            {
                activeControl = EControlMethod.Gamepad;
                targetPosition.x += PlayerController.Instance.controllerXmovement;
                targetPosition.z += PlayerController.Instance.controllerYmovement;
            }
        }


        posRef.transform.position = targetPosition;

        prevMousePos = Mouse.current.position.value;
    }
}
