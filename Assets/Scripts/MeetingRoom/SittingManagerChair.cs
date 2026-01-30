using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using com.ootii.Cameras;
using DG.Tweening;
using ReadyPlayerMe.Samples.QuickStart;

public class SittingManagerChair : MonoBehaviourPun
{


    public GameObject sittingUI;
    public GameObject standingUI;

   // public Transform chairSitPos;

    bool isOccupied;

    bool localOccupancy;

    public Transform afterVacant;

    bool inRange;

    public Button btn1;
    public Button btn2;

    private void Start()
    {
        btn1.onClick.AddListener(buttonPress);
        btn2.onClick.AddListener(buttonPress);
    }

    private void Update()
    {
        if (inRange)
        {
            if (isOccupied == false)
            {
                if (!sittingUI.activeSelf)
                {
                    sittingUI.SetActive(true);
                    standingUI.SetActive(false);
                }

                if (Input.GetKeyDown(KeyCode.E) || isPressed)
                {

                    localOccupancy = true;
                    EntryData.inGame = true;

                    CameraController.Instance.Anchor.gameObject.GetComponent<SyncingAnimation>().animator.SetBool("IsSitting", true);
                    this.GetComponent<MeshCollider>().enabled = false;
                    CameraController.Instance.Anchor.gameObject.GetComponent<ThirdPersonController>().enabled = false;
                    this.GetComponent<ChangePlayerPosition>().changeLocation();
                    photonView.RPC("OccupancyStatus", RpcTarget.AllBuffered, true);

                }
            }
            else
            {
                if (!standingUI.activeSelf)
                {
                    sittingUI.SetActive(false);
                    standingUI.SetActive(true);
                }

                if (localOccupancy && (Input.GetKeyDown(KeyCode.E)|| isPressed))
                {
                    localOccupancy = false;

                    EntryData.inGame = false;

                    CameraController.Instance.Anchor.gameObject.GetComponent<SyncingAnimation>().animator.SetBool("IsSitting", false);
                    this.GetComponent<MeshCollider>().enabled = true;
                    CameraController.Instance.Anchor.gameObject.GetComponent<ThirdPersonController>().enabled = true;
                    CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;
                    //  this.GetComponent<ChangePlayerPosition>().changeLocation();
                    photonView.RPC("OccupancyStatus", RpcTarget.AllBuffered, false);

                    CameraController.Instance.Anchor.gameObject.transform.DOMove(afterVacant.position, 0);

                    Invoke("enableCharacterAfterDelay", .25f);

                }
            }
        }

        isPressed = false;
    }

    bool isPressed;

    public void buttonPress()
    {
        isPressed = true;
    }

    [PunRPC]
    public void OccupancyStatus(bool isTrue)
    {
        isOccupied = isTrue;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            inRange = false;

            sittingUI.SetActive(false);
            standingUI.SetActive(false);
        }
    }

    public void enableCharacterAfterDelay()
    {
        CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = true;

    }
}
