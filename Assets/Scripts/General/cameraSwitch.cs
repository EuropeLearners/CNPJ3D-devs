    using com.ootii.Cameras;
    using UnityEngine;
using com.ootii.Cameras;
using com.ootii.Helpers;

public class cameraSwitch : MonoBehaviour
{
    public CameraController cameraController;
    int counter;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            counter++;
            if (counter%2==0)
            {
                cameraController.Mode = 0 ;

            }
            else
            {
                cameraController.Mode = 5 ;

            }
        }
      
    }

}
