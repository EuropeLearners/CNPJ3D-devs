using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;
using TMPro;


public class FiveS_ShiningManager : MonoBehaviourPun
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

    public GameObject[] shiningObjects;

    private void Start()
    {
        enablingShiningComponents(false);
    }

    public void enablingShiningComponents(bool isTrue)
    {
        foreach (var item in shiningObjects)
        {
            item.SetActive(isTrue);
        }
    }

    public UnityEvent completedShine;
    public UnityEvent notCompletedShine;

    public void shiningEvaluation()
    {
        photonView.RPC("shiningEvaluationPUN", RpcTarget.All);
    }
    [PunRPC]
    public void shiningEvaluationPUN()
    {
        if(CheckAllTapAndHold() && CheckAllScrollToErase())
        {
            completedShine.Invoke();
      //      Debug.Log(" Completed");
        }
        else
        {
            notCompletedShine.Invoke();
     //       Debug.Log("Not Completed");
        }
    }

    public FiveS_TapAndHold[] allTapAndHold;

    public bool CheckAllTapAndHold()
    {
        foreach (var item in allTapAndHold)
        {
            if (item.value < 1)
            {
                return false;
            }
        }
        return true;
    }

    public FiveS_ScrolltoErase[] allScrollToErase;

    public bool CheckAllScrollToErase()
    {
        foreach (var item in allScrollToErase)
        {
            if (item.sliderForImage.value < 1)
            {
                return false;
            }
        }
        return true;
    }
}
