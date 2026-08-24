using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickToObject : MonoBehaviour
{
    public Transform whereToStick;

    void Update()
    {
        transform.position = whereToStick.position;
    }
}
