using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;
using TMPro;

public class FiveS_SustainManager : MonoBehaviourPun
{
    public GameObject helperUI;
    public GameObject leaderUI;

    public GameObject checkCheckboxes;

    public void InititateRequiredUI()
    {
        if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
        {
            leaderUI.SetActive(true);
        }
        if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            helperUI.SetActive(true);
        }
    }

    public Toggle[] allToggle;

    public void OnEvaluate()
    {
        if (checkAllToggle())
        {
            photonView.RPC("sustainEvaluationPUN", RpcTarget.All);

        }
        else
        {
            checkCheckboxes.SetActive(true);
        }
    }


    public UnityEvent completedSustain;

    public bool checkAllToggle()
    {
        foreach (var item in allToggle)
        {
           if(!item.isOn)
           {
            return false;
           }
        }
        return true;
    }

    [PunRPC]
    public void sustainEvaluationPUN()
    {
        completedSustain.Invoke();
    }
}
