using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;
using TMPro;

public class FiveS_StandardizeManager : MonoBehaviourPun
{
    public GameObject helperUI;
    public GameObject leaderUI;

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

    public UnityEvent completedStandardize;
    public UnityEvent notCompletedStandardize;

    public void StandardizeEvaluation()
    {
        photonView.RPC("StandardizeEvaluationPUN", RpcTarget.All);
    }

    [PunRPC]
    public void StandardizeEvaluationPUN()
    {
        if (CheckAllTapAndHold() )
        {
            completedStandardize.Invoke();
       //     Debug.Log(" Completed");
        }
        else
        {
            notCompletedStandardize.Invoke();
        //    Debug.Log("Not Completed");
        }
    }

    public FiveS_StandardizeTapAndHold[] AllFiveS_StandardizeTapAndHold;

    public bool CheckAllTapAndHold()
    {
        foreach (var item in AllFiveS_StandardizeTapAndHold)
        {
            if (item.value < 1)
            {
                return false;
            }
        }
        return true;
    }

}
