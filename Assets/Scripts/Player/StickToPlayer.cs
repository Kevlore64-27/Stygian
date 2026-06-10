using UnityEngine;

public class StickToPlayer : MonoBehaviour
{
    public Transform whereToStick;

    void Update()
    {
        transform.position = whereToStick.position;
    }
}
