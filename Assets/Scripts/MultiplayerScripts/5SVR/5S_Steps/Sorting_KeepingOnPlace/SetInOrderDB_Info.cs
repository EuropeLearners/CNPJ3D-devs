using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;

public class SetInOrderDB_Info : MonoBehaviourPun
{

    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public UnityEvent onPickUpObject;

    public AudioClip pickUpSound;
    private void OnTriggerStay(Collider other)
    {

        // Debug.Log((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"]);
        if (  !FIveS_SetInOrder.Instance.setInOrderDone && !FIveS_SetInOrder.Instance.isCarrying && other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            onTriggerStay.Invoke();

            //    actionButton.onClick.AddListener(sendData);
            if (Input.GetKey(KeyCode.E) )
            {
                FiveS_AudioManager.Instance.playAudioOneShot(pickUpSound);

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
        if (!FIveS_SetInOrder.Instance.isCarrying)
        {
            onPickUpObject.Invoke();

            FIveS_SetInOrder.Instance.isCarrying = true;

            FIveS_SetInOrder.Instance.currentPickedUpObjectInstance = this.gameObject;
            FIveS_SetInOrder.Instance.currentPickedUpObjectName = this.gameObject.name;

            initialTransform = this.transform;


            photonView.RPC("changeObjectPosition", RpcTarget.All);
            FIveS_SetInOrder.Instance.putItBackButton.onClick.AddListener(changeObjectPositionToIntialPositionFromButton);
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
        FIveS_SetInOrder.Instance.isCarrying = false;

        photonView.RPC("changeObjectPositionToIntialPosition", RpcTarget.All, FIveS_SetInOrder.Instance.currentPickedUpObjectName);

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
