using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateToFace : MonoBehaviour
{
    [SerializeField] Transform targetObject;
    // Update is called once per frame
    void Update()
    {

            Vector3 direction = targetObject.position - transform.position;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Euler(0f, lookRotation.eulerAngles.y, 0f);
            }
        
    }
}
