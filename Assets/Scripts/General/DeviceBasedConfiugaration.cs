using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using DG.Tweening;
//using Cinemachine;
public class DeviceBasedConfiugaration : MonoBehaviour
{

    public GameObject mobileInstructionSet;
    public GameObject desktopInstructionSet;

  //  public CinemachineVirtualCamera cameraSettings;
    


    bool isMobile=true  ;

    // Start is called before the first frame update
    void Start()
    {
        if (Application.isMobilePlatform)
        {
            isMobile = true;
        }
        else
        {
            isMobile = false;
        }

    }

    bool callOnce;

    private void Update()
    {

       // isMobile == true;
/*
        if (cameraSettings.Follow.transform.parent.transform.GetComponent<SyncingAnimation>().animator!=null
            && callOnce == false && isMobile == true)
        {
            callOnce = true;
            ConfiguringMobileSettings();
        }
   */     
    }


/*
    public void ConfiguringMobileSettings()
    {
        if (mobileInstructionSet != null)
        {
            mobileInstructionSet.SetActive(true);
        }
        CameraDistance(-0.25f);

    }

    public void CameraDistance(float distance)
    {
        DOVirtual.Float(6, -0.45f, 2f, UpdateCameraValue);
        
    }

    void UpdateCameraValue(float value)
    {
        // This method is called on every update of the Tween and updates the
        // value of our startValue variable.
        cameraSettings.GetCinemachineComponent<Cinemachine3rdPersonFollow>().CameraDistance = value;

       
    }

    */


}
