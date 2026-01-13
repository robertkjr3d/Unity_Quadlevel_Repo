using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform orbitPoint;
    [SerializeField] float rotationSpeed = 5.5f;
    [SerializeField] float cameraPanThreshold = 0.15f;

    private float ticker = 0;

    private void Awake()
    {
        if (SystemInfo.deviceType == DeviceType.Handheld)
        {
            rotationSpeed *= 0.1f;
        }
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            ticker += Time.deltaTime;
            if (ticker > cameraPanThreshold)
            {
                float deltaX = Input.GetAxis("Mouse X");
                if (Input.touchCount > 0)
                {
                    deltaX = Input.touches[0].deltaPosition.x;
                }

                transform.RotateAround(orbitPoint.position, transform.up, deltaX * rotationSpeed);
            }
        }
        else 
        { 
            ticker = 0; 
        }
    }

}
