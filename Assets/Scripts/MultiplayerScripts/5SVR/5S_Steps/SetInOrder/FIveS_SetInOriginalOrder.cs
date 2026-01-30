using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;
using TMPro;

public class FIveS_SetInOriginalOrder : MonoBehaviourPun
{
    public string carriedObject;

    public bool setInOrderDone;

    public bool isCarrying;

    public static FIveS_SetInOriginalOrder Instance;

    public void Awake()
    {
        //Making Singleton

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    public GameObject currentPickedUpObjectInstance;

    private string _currentPickedUpObjectName;


    public string currentPickedUpObjectAreaName;
    public string currentPickedUpObjectName{
        get { return _currentPickedUpObjectName; }
        set
        {
            if (_currentPickedUpObjectName != value)
            {
                _currentPickedUpObjectName = value;
                changeNotification();
            }
        }
    }
    public TMP_Text carryingNotification;

    public void changeNotification()
    {
        carryingNotification.text = "you are carrying : " + currentPickedUpObjectName;
    }


    public GameObject AfterPickUpPanel;
    public Button putItBackButton;


    public List<string> objectKeptInCategory;


    public void numberOfObjectSetted(string objectName)
    {
        if (!objectKeptInCategory.Contains(objectName))
        {
            objectKeptInCategory.Add(objectName);
        }
        
    }

    public UnityEvent setInOrderCompleted;
    public UnityEvent setInOrderNotCompleted;
    public void evaluateAllObjectPlaced()
    {
        photonView.RPC("evaluateAllObjectPlacedPUN", RpcTarget.All);
       
    }

    [PunRPC]
    public void evaluateAllObjectPlacedPUN()
    {
       // if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
        {

            if (objectKeptInCategory.Count == SetInOrder_actionArea.numberOfDailyUseComponent)
            {
                setInOrderCompleted.Invoke();
                setInOrderDone = true;
            }
            else
            {
                setInOrderDone = false;
                setInOrderNotCompleted.Invoke();
            }
        }
    }


    public GameObject setinOrderLeaderMenu;
    public GameObject setinOrderHelperMenu;


    public void activateSetInOrderUI()
    {
        photonView.RPC("activateSetInOrderUIPUN", RpcTarget.All);

    }

    [PunRPC]
    public void activateSetInOrderUIPUN()
    {
        if((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
        {
            setinOrderLeaderMenu.SetActive(true);
        }
        if((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            setinOrderHelperMenu.SetActive(true);
        }
    }



    

    public void changeSetInOrderDoneBool(bool isTrue)
    {
        setInOrderDone = isTrue;
    }

}
