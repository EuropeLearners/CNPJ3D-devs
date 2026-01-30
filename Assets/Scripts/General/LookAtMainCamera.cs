using UnityEngine;

public class LookAtMainCamera : MonoBehaviour
{
    private Transform mainCameraTransform;

    private void Start()
    {
        // Find the main camera once during initialization
        mainCameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (mainCameraTransform != null)
        {
            // Calculate the target position by taking the main camera's position
            // and setting the same Y-axis value as the current GameObject's position
            Vector3 targetPosition = new Vector3(mainCameraTransform.position.x, transform.position.y, mainCameraTransform.position.z);

            // Rotate the GameObject to look towards the target position
            transform.LookAt(targetPosition);
        }
    }
}
