using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotateTowardCameraInOneAxis : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main; // Get the main camera
    }

    void Update()
    {
        if (mainCamera != null)
        {
            Vector3 targetPosition = new Vector3(mainCamera.transform.position.x, transform.position.y, mainCamera.transform.position.z);
            transform.LookAt(targetPosition);

            // Keep the X rotation at 90 degrees
            Vector3 currentRotation = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(90, currentRotation.y, currentRotation.z);
        }
    }
}
