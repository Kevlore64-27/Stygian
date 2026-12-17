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

    [SerializeField] float mousePosRad = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         
    }

    // Update is called once per frame
    void Update()
    {
    }

    /*
    private void OnDrawGizmos()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 drawPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, PlayerController.Instance.transform.position.y, mousePos.y));
        //Vector3 drawPos = new Vector3(Input.mousePosition.x, PlayerController.Instance.transform.position.y, Input.mousePosition.y);
        Gizmos.DrawSphere(drawPos, mousePosRad);
    }
    */
}
