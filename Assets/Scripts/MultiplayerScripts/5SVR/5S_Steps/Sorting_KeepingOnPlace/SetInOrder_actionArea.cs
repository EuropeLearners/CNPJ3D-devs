using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;


public class SetInOrder_actionArea : MonoBehaviourPun
{
    public string thisAreaName;

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public UnityEvent onDroppingObject;

    public GameObject[] allObjects;

    public static int numberOfDailyUseComponent=0;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper" && FIveS_SetInOrder.Instance.isCarrying)
        {
            onTriggerStay.Invoke();

            //    actionButton.onClick.AddListener(sendData);
            if (Input.GetKey(KeyCode.E) && !FIveS_SetInOrder.Instance.setInOrderDone)
            {
                onDroppingObject.Invoke();
                FIveS_SetInOrder.Instance.isCarrying = false;
                FIveS_SetInOrder.Instance.AfterPickUpPanel.SetActive(false);
                photonView.RPC("enableObject", RpcTarget.All, FIveS_SetInOrder.Instance.currentPickedUpObjectName);

            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            onTriggerExit.Invoke();
        }
    }

    [PunRPC]
    public void enableObject(string objectName)
    {
        foreach (var item in allObjects)
        {
            if (item.name == objectName)
            {
                if (thisAreaName== "DailyUseArea")
                {
                    numberOfDailyUseComponent++;
                }

                item.SetActive(true);
                FIveS_SetInOrder.Instance.numberOfObjectSetted(objectName);
            }
        }
    }
}
