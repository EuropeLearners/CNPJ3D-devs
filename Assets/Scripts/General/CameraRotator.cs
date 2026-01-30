using UnityEngine;

public class CameraRotator : MonoBehaviour
{
    public float sensitivity = 0.5f;
    private float mouseX, mouseY;


    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            mouseX += Input.GetAxis("Mouse X") * sensitivity;
            mouseY -= Input.GetAxis("Mouse Y") * sensitivity;
            transform.rotation = Quaternion.Euler(mouseY, mouseX, 0f);
        }
    }

     


}
