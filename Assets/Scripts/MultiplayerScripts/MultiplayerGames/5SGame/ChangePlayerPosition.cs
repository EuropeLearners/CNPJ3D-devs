using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Cameras;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class ChangePlayerPosition : MonoBehaviour
{

    public Vector3 position;
    public Vector3 rotation;

    public Transform endPosTransform;

    public bool fromTransform;

    GameObject localPlayerObject;

    public void addPositionData(string inputPosition )
    {
       

        string[] parts = inputPosition.Split('#');

        if (parts.Length == 3)
        {
            // Attempt to parse each part as a float
            if (float.TryParse(parts[0], out float x) &&
                float.TryParse(parts[1], out float y) &&
                float.TryParse(parts[2], out float z))
            {
                // If parsing is successful, return the new Vector3
                position=  new Vector3(x, y, z);
            }
            else
            {
                Debug.LogError("Error: Could not parse one or more components to float.");
            }
        }
        else
        {
            Debug.LogError("Error: Input string does not contain exactly three parts.");
        }

        PlayerPrefs.SetString(SceneManager.GetActiveScene().name.ToString(), JsonUtility.ToJson(position));
    }


    public void addRotationData(string inputRotation)
    {
        string[] parts = inputRotation.Split('#');

        if (parts.Length == 3)
        {
            // Attempt to parse each part as a float
            if (float.TryParse(parts[0], out float x) &&
                float.TryParse(parts[1], out float y) &&
                float.TryParse(parts[2], out float z))
            {
                // If parsing is successful, return the new Vector3
                rotation = new Vector3(x, y, z);
            }
            else
            {
                Debug.LogError("Error: Could not parse one or more components to float.");
            }
        }
        else
        {
            Debug.LogError("Error: Input string does not contain exactly three parts.");
        }
    }

    public bool autoChangeLocation;
    bool CallOnce;

    public void enableautoChangeLocation()
    {
        autoChangeLocation = true;
    }

    private void Update()
    {
        if (autoChangeLocation) {

            if (localPlayerObject == null)
            {
                localPlayerObject = CameraController.Instance.Anchor.gameObject;

                if (localPlayerObject != null && !CallOnce)
                {
                    CallOnce = true;
                    changeLocation();
                }
            }
        }
    }


    public void changeLocation()
    {
        localPlayerObject = CameraController.Instance.Anchor.gameObject;

        if (localPlayerObject != null)
        {
            localPlayerObject.GetComponent<CharacterController>().enabled = false;
            //localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            if (!fromTransform)
            {
                localPlayerObject.transform.DOMove(position, 0);
                localPlayerObject.transform.GetChild(1).DORotate(rotation, 0);
            }
            else
            {
                localPlayerObject.transform.DOMove(endPosTransform.position, 0);
                localPlayerObject.transform.GetChild(1).DORotate(endPosTransform.rotation.eulerAngles, 0);
            }
            Invoke("enableCharacterAfterDelay", .25f);
         //   localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
          //  localPlayerObject.GetComponent<CharacterController>().enabled = true;
        }
    }

    public void enableCharacterAfterDelay()
    {
        localPlayerObject.GetComponent<CharacterController>().enabled = true;

    }
}
