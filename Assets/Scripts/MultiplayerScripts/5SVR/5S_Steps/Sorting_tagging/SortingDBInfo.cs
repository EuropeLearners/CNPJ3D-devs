using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;


public class SortingDBInfo : MonoBehaviourPun
{


    public string hint;
    public string option_1;
    public string option_2;
    public string option_3;

    public int selectedObject;
    public int selectedChoice;
   

    bool inProximity;

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public Button actionButton;


    public GameObject boundry;
    public GameObject newModel;

    public AudioClip pickUpSound;
    private void OnTriggerStay(Collider other)
    {
       
       // Debug.Log((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"]);
        if ( !FiveS_Sorting.Instance.sortingDone && other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            inProximity = true;
            onTriggerStay.Invoke();

            //    actionButton.onClick.AddListener(sendData);
            if (Input.GetKey(KeyCode.E) )
            {
                FiveS_AudioManager.Instance.playAudioOneShot(pickUpSound);
                sendDataForSorting();
            }
        }

       
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inProximity = false;
            onTriggerExit.Invoke();
        }
    }

    public void sendDataForSorting()
    {
        SortingDBCardFill.Instance.hint = hint;
      //  SortingDBCardFill.Instance.option_1 = option_1;
     //   SortingDBCardFill.Instance.option_2 = option_2;
      //  SortingDBCardFill.Instance.option_3 = option_3;

        SortingDBCardFill.Instance.fillData();
        FiveS_Sorting.Instance.choosenObject(selectedObject);

      

    }

    public GameObject redTag;
    public GameObject AnotherAreaTag;
    public GameObject TrashTag;

    public GameObject onSelectedWrong;
    public GameObject MCQ_Canvas;
    public GameObject eToActionButton;

    

}
