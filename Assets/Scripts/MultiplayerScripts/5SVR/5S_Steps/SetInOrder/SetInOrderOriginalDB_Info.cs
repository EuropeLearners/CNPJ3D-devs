using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;

public class SetInOrderOriginalDB_Info : MonoBehaviourPun
{

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public UnityEvent onPickUpObject;

    public string areaNameForObject;

    private void OnTriggerStay(Collider other)
    {
      
        // Debug.Log((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"]);
        if (  !FIveS_SetInOriginalOrder.Instance.setInOrderDone && !FIveS_SetInOriginalOrder.Instance.isCarrying && other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            Debug.Log("1");
            onTriggerStay.Invoke();

            //    actionButton.onClick.AddListener(sendData);
            if (Input.GetKey(KeyCode.E) )
            {
                PerformObjectPick();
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


    public Transform initialTransform;
    public void PerformObjectPick()
    {
        Debug.Log("2");
        if (!FIveS_SetInOriginalOrder.Instance.isCarrying)
        {
            onPickUpObject.Invoke();

            FIveS_SetInOriginalOrder.Instance.isCarrying = true;

            FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectInstance = this.gameObject;
            FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectName = this.gameObject.name;
            FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectAreaName = areaNameForObject;

            initialTransform = this.transform;


            photonView.RPC("changeObjectPosition", RpcTarget.All);
            FIveS_SetInOriginalOrder.Instance.putItBackButton.onClick.AddListener(changeObjectPositionToIntialPositionFromButton);
        }
    }

    [PunRPC]
    public void changeObjectPosition()
    {
       // this.transform.GetComponent<MeshRenderer>().enabled = false;

        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer item in meshRenderers)
        {
            item.enabled = false;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();

        // Loop through each Collider and perform operations
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }

    }

    public void changeObjectPositionToIntialPositionFromButton()
    {
        FIveS_SetInOriginalOrder.Instance.isCarrying = false;

        photonView.RPC("changeObjectPositionToIntialPosition", RpcTarget.All, FIveS_SetInOriginalOrder.Instance.currentPickedUpObjectName);

    }

    [PunRPC]
    public void changeObjectPositionToIntialPosition(string objectName)
    {

        if (this.gameObject.name == objectName)
        {

            MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
            foreach (MeshRenderer item in meshRenderers)
            {
                item.enabled = true;
            }

            Collider[] colliders = GetComponentsInChildren<Collider>();

            // Loop through each Collider and perform operations
            foreach (Collider collider in colliders)
            {
                collider.enabled = true;
            }
        }
    }
}
