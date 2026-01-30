using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;


public class SetInOrderOriginal_actionArea : MonoBehaviourPun
{
    public string thisAreaName;

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public UnityEvent onDroppingObject;
    public UnityEvent onDroppingObjectInWrongArea;

    public GameObject[] allObjects;



    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper" && FIveS_SetInOriginalOrder.Instance.isCarrying)
        {
            onTriggerStay.Invoke();


            Debug.Log(thisAreaName == FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectAreaName);


            //    actionButton.onClick.AddListener(sendData);
            if (Input.GetKey(KeyCode.E) && !FIveS_SetInOriginalOrder.Instance.setInOrderDone && thisAreaName== FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectAreaName)
            {
               
                onDroppingObject.Invoke();
                FIveS_SetInOriginalOrder.Instance.isCarrying = false;
                FIveS_SetInOriginalOrder.Instance.AfterPickUpPanel.SetActive(false);
                photonView.RPC("enableObject", RpcTarget.All, FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectName);

            }
            if (Input.GetKey(KeyCode.E) && !FIveS_SetInOriginalOrder.Instance.setInOrderDone && thisAreaName != FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectAreaName)
            {
                onDroppingObjectInWrongArea.Invoke();
             //   photonView.RPC("enableObject", RpcTarget.All, FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectName);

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
        Debug.Log("Its called");
        foreach (var item in allObjects)
        {
            Debug.Log(item.gameObject.name);
            Debug.Log(objectName);
            if (item.name.Contains(objectName))
            {
                item.SetActive(true);
                FIveS_SetInOriginalOrder.Instance.numberOfObjectSetted(objectName);
            }
            
        }
    }
}
