using UnityEngine;
using DG.Tweening;
public class FPSPlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform player; // Reference to the player's Transform component
    [SerializeField] private float mouseSensitivity = 100.0f; // Mouse sensitivity
    [SerializeField] private float maxVerticalAngle = 20.0f; // Maximum vertical angle (in degrees)
    [SerializeField] private float smoothTime = 0.1f; // Smoothing time for camera rotation

    private float verticalRotation = 0.0f; // Current vertical rotation (in degrees)
    private float smoothVelocity = 0.0f; // Velocity for smoothing camera rotation

    void Update()
    {
        // Check if left mouse button is pressed
        if (Input.GetMouseButton(0))
        {
            // Get input for camera rotation
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            // Rotate the player horizontally based on mouse input
            player.Rotate(Vector3.up * mouseX);

            // Rotate the camera vertically based on mouse input, and restrict vertical movement
            verticalRotation -= mouseY;
            verticalRotation = Mathf.Clamp(verticalRotation, -maxVerticalAngle, maxVerticalAngle);

            // Smoothly rotate the camera vertically using DG.Tweening
            Quaternion targetRotation = Quaternion.Euler(verticalRotation, 0.0f, 0.0f);
            transform.DOLocalRotateQuaternion(targetRotation, smoothTime);

        }
    }
}