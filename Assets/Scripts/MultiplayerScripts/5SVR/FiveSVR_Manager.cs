using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Photon.Pun;
using Photon.Realtime;
using com.ootii.Cameras;
using TMPro;
using DG.Tweening;



public class FiveSVR_Manager : MonoBehaviourPun
{

    
    public TMP_Text countDineTimer;
    public GameObject countDineTimerParent;

    private void Start()
    {
      

    }

    public void assignAllNameFunction()
    {
        StartCoroutine(assignAllName());
    }

    private bool isPlayerReady = false;
    public void OnReadyButtonPressed()
    {

        isPlayerReady = !isPlayerReady;
        photonView.RPC("UpdateReadyState", RpcTarget.AllBuffered, CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"], isPlayerReady);
    }

    bool player1ready;
    bool player2ready;
    bool player3ready;
    bool player4ready;


    public GameObject readyButton;
    
    string player1Status;
    string player2Status;
    string player3Status;
    string player4Status;

    [PunRPC]
    public void UpdateReadyState(int playerNumber, bool isReady)
    {
        StartCoroutine(checkForceStart());

        if (isReady)
        {
            if (playerNumber == 1)
            {
                player1ReadyStatus.text = "Ready";
                player1ready = true;
            }
            if (playerNumber == 2)
            {
                player2ReadyStatus.text = "Ready";
                player2ready = true;
            }
            if (playerNumber == 3)
            {
                player3ReadyStatus.text = "Ready";
                player3ready = true;
            }
            if (playerNumber == 4)
            {
                player4ReadyStatus.text = "Ready";
                player4ready = true;
            }
        }
        else
        {
            if (playerNumber == 1)
            {
                player1ReadyStatus.text = "Not Ready";
                player1ready = false;
            }
            if (playerNumber == 2)
            {
                player2ReadyStatus.text = "Not Ready";

                player2ready = false;
            }
            if (playerNumber == 3)
            {
                player3ReadyStatus.text = "Not Ready";

                player3ready = false;
            }
            if (playerNumber == 4)
            {
                player4ReadyStatus.text = "Not Ready";

                player4ready = false;
            }
        }

        CheckAllPlayersReady();

    }

    public GameObject forceReady_Button;

    IEnumerator checkForceStart()
    {
       
        if (PhotonNetwork.CurrentRoom != null)
        {
            if (PhotonNetwork.CurrentRoom.PlayerCount > 1 && (int)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 1)
            {
                forceReady_Button.SetActive(true);
            }
            else if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
            {
                forceReady_Button.SetActive(false);
            }
        }
        yield return new WaitForSeconds(1);

        if (!allReady)
        {
            StartCoroutine(checkForceStart());
        }
    }


    public void forceStart()
    {
        // hide button
        forceReady_Button.SetActive(false);

        // disable people from entering after force start
        PhotonNetwork.CurrentRoom.IsOpen = false;

        photonView.RPC("forceStart_PUN", RpcTarget.All);

    }


    [PunRPC]
    void forceStart_PUN()
    {
        
        if ( PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            allReady = true;
            StartCoroutine(countDownToStart());
        }
    }



    bool allReady;
  
    void CheckAllPlayersReady()
    {

        if (player1ready && player2ready && player3ready && player4ready)
        //if (player1ready && player2ready && player3ready )
      // if (player1ready && player2ready )
       // if (player1ready)
        {
            allReady = true;
            StartCoroutine(countDownToStart());
            //start countdown for play
        }
        else
        {
            allReady = false;
        }
    }

    public AudioClip countDownClip;
    
    IEnumerator countDownToStart()
    {
        FiveS_AudioManager.Instance.playAudioOneShot(countDownClip);
        float currentTime = 5;

        while (currentTime > 0 && allReady)
        {
            countDineTimerParent.SetActive(true);
            countDineTimer.gameObject.SetActive(true);
            countDineTimer.text = currentTime.ToString("0");
            yield return new WaitForSeconds(1f);
            currentTime--;
        }
        if (currentTime <= 0.2f)
        {
            
            countDineTimerParent.SetActive(false);
            countDineTimer.gameObject.SetActive(false);

            countDineTimer.text = "Countdown Complete!";
            startGame();
        }
        countDineTimerParent.SetActive(false);
        countDineTimer.gameObject.SetActive(false);
        // Countdown has finished, you can perform any action here

    }

    public Vector3 pos_1;
    public Vector3 pos_2;
    public Vector3 pos_3;
    public Vector3 pos_4;

    public Vector3 posExit_1;
    public Vector3 posExit_2;
    public Vector3 posExit_3;
    public Vector3 posExit_4;


    public GameObject notificationBody;
    public TMP_Text notificationText;
    public GameObject notificationForPlayerBody;

    public UnityEvent gameStartedLeader;
    public UnityEvent gameStartedHelper;

    public float lightValueInGame=0;

    public void startGame()
    {
        RenderSettings.ambientIntensity = lightValueInGame;

        notificationBody.SetActive(true);
        notificationForPlayerBody.SetActive(false);

        switch ((int)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] )
        {
            case 1:

                PunManger5S.playerProperties["Role"] = "Leader";

                notificationText.text = "You are "+ "Leader";
               
                DOVirtual.DelayedCall(2.5f, () => {
                    notificationBody.gameObject.SetActive(false);
                 //   gameStartedHelper.Invoke();

                    gameStartedLeader.Invoke();
                });

               // posExit_1 = CameraController.Instance.Anchor.gameObject.transform.position;

                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;
                CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_1,0);
          
                break;
            case 2:

                PunManger5S.playerProperties["Role"] = "Helper";


                notificationText.text = "You are " + "Helper";
                DOVirtual.DelayedCall(2.5f, () => {
                    notificationBody.gameObject.SetActive(false);
                    gameStartedHelper.Invoke();
                });

             //   posExit_2 = CameraController.Instance.Anchor.gameObject.transform.position;


                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_2, 0);
            
                break;
            case 3:

                PunManger5S.playerProperties["Role"] = "Helper";


                notificationText.text = "You are " + "Helper";
                DOVirtual.DelayedCall(2.5f, () => {
                    notificationBody.gameObject.SetActive(false);
                    gameStartedHelper.Invoke();
                });

              //  posExit_3 = CameraController.Instance.Anchor.gameObject.transform.position;


                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_3, 0);
             
                break; 
            case 4:

                PunManger5S.playerProperties["Role"] = "Helper";


                notificationText.text = "You are " + "Helper";
                DOVirtual.DelayedCall(2.5f, () => {
                    notificationBody.gameObject.SetActive(false);
                    gameStartedHelper.Invoke();
                });

               // posExit_4 = CameraController.Instance.Anchor.gameObject.transform.position;


                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_4, 0);
          
                break;
            default:
           //     notificationText.text = "Helper";
             //   CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_4, 0);
            //    Debug.Log("Invalid choice.");
                break;
        }
        PhotonNetwork.SetPlayerCustomProperties(PunManger5S.playerProperties);

        //Activate camera controller after some time
        DOVirtual.DelayedCall(.5f, () => {
            CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = true;
            
           

        });




        //Hide all the UI's necessary for starting
        player1Name.gameObject.SetActive(false);
        player1ReadyStatus.gameObject.SetActive(false);
        player2Name.gameObject.SetActive(false);
        player2ReadyStatus.gameObject.SetActive(false);
        player3Name.gameObject.SetActive(false);
        player3ReadyStatus.gameObject.SetActive(false);
        player4Name.gameObject.SetActive(false);
        player4ReadyStatus.gameObject.SetActive(false);

        countDineTimer.gameObject.SetActive(false);

        readyButton.SetActive(false);


    }

    public static GameObject player1Instance;
    public static GameObject player2Instance;
    public static GameObject player3Instance;
    public static GameObject player4Instance;

    public TMP_Text player1Name;
    public TMP_Text player2Name;
    public TMP_Text player3Name;
    public TMP_Text player4Name;

    public TMP_Text player1ReadyStatus;
    public TMP_Text player2ReadyStatus;
    public TMP_Text player3ReadyStatus;
    public TMP_Text player4ReadyStatus;



    IEnumerator assignAllName()
    {
       
        GameObject[] goArrayPlayer = GameObject.FindGameObjectsWithTag("Player");


        if (goArrayPlayer.Length > 0)
        {
            foreach (var item in goArrayPlayer)
            {
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 1)
                {
                    player1Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player1Instance = item.gameObject;
                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 2)
                {
                    player2Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player2Instance = item.gameObject;

                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 3)
                {
                    player3Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player3Instance = item.gameObject;

                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 4)
                {
                    player4Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player4Instance = item.gameObject;

                }
            }
        }


        GameObject[] goArrayOtherPlayer = GameObject.FindGameObjectsWithTag("OtherPlayer");

        if (goArrayOtherPlayer.Length > 0)
        {
            foreach (var item in goArrayOtherPlayer)
            {
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 1)
                {

                    player1Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player1Instance = item.gameObject;
                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 2)
                {

                    player2Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player2Instance = item.gameObject;

                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 3)
                {

                    player3Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player3Instance = item.gameObject;

                }
                if ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"] == 4)
                {
                    player4Name.text = (string)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerName"].ToString();

                    player4Instance = item.gameObject;

                }
            }
        }

        yield return new WaitForSeconds(1);

        if(player1Name.text=="" || player2Name.text == "" || player3Name.text == "" || player4Name.text == "")
        {
            StartCoroutine(assignAllName());
        }

    }

    public void sendPlayersBack()
    {
        switch ((int)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"])
        {
            case 1:

                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;
                CameraController.Instance.Anchor.gameObject.transform.DOMove(posExit_1, 0);

                break;
            case 2:
                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(posExit_2, 0);

                break;
            case 3:

                
                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(posExit_3, 0);

                break;
            case 4:

                CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = false;

                CameraController.Instance.Anchor.gameObject.transform.DOMove(posExit_4, 0);

                break;
            default:
                //     notificationText.text = "Helper";
                //   CameraController.Instance.Anchor.gameObject.transform.DOMove(pos_4, 0);
                //    Debug.Log("Invalid choice.");
                break;
        }
       

        //Activate camera controller after some time
        DOVirtual.DelayedCall(.5f, () => {
            CameraController.Instance.Anchor.gameObject.GetComponent<CharacterController>().enabled = true;



        });
    }


}
