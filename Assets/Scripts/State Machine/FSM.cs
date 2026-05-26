using UnityEngine;
using System.Collections;

public class FSM : MonoBehaviour
{
    protected Transform playerTransform;

    protected Vector3 destPos;

    protected GameObject[] pointList;

    protected virtual void FSMUpdate() { }
    protected virtual void FSMFixedUpdate() { }


    void Update()
    {
        FSMUpdate();
    }

    private void FixedUpdate()
    {
        FSMFixedUpdate();
    }
}
