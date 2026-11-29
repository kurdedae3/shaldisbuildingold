using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingMenuText : MonoBehaviour
{
    void Update()
    {
        float tiltAmount = Mathf.Sin(Time.time * tiltSpeed) * tiltAngle;
	    currentTiltAngle = tiltAmount;
        transform.localRotation = Quaternion.Euler(transform.localRotation.eulerAngles.x, transform.localRotation.eulerAngles.y, currentTiltAngle);		
    }

	public float tiltAngle = 45f;
    public float tiltSpeed = 50f;
    private float currentTiltAngle = 0f;
}
