using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;

public class onTriggerEnterPlayer : MonoBehaviourPun
{
    public UnityEvent helperComingNear;
    public UnityEvent helperGoingAway;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            helperComingNear.Invoke();
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if ( other.gameObject.tag == "Player" && (string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            helperGoingAway.Invoke();
        }
    }
}
