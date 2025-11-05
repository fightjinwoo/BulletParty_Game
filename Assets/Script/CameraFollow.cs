using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Vector3 offset = new Vector3(0f, 0f, -10f);
    private float smoothTime = 0.25f;
    private Vector3 velocity = Vector3.zero;

    [SerializeField] private Transform target;
   // [SerializeField] private Transform target2;
   // [SerializeField] private Transform target3;
  
  
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

      //  Vector3 targetPosition2 = target2.position + offset;
      //  transform.position = Vector3.SmoothDamp(transform.position, targetPosition2, ref velocity, smoothTime);

      //  Vector3 targetPosition3 = target3.position + offset;
       // transform.position = Vector3.SmoothDamp(transform.position, targetPosition3, ref velocity, smoothTime);
    }
}
