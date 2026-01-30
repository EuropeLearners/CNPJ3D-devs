using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Photon.Pun;
using com.ootii.Cameras;
using DG.Tweening;
using ReadyPlayerMe.Samples.QuickStart;

public class CoinCollectionGameManager : MonoBehaviourPun
{


    #region Public Var

    public static CoinCollectionGameManager Instance;



    public string thisLocalPlayerColor;

    bool isGreenReady;
    bool isBlueReady;
    bool isYellowReady;

    public Text countdown_Text;

    [SerializeField]
    GameObject GreenReadyIndicator;
    [SerializeField]
    GameObject BlueReadyIndicator;
    [SerializeField]
    GameObject YellowReadyIndicator;
    
 


    [SerializeField]
    GameObject GreenSpawnPos;
    [SerializeField]
    GameObject YellowSpawnPos;
    [SerializeField]
    GameObject BlueSpawnPos;


    [SerializeField]
    GameObject GreenEndPos;
    [SerializeField]
    GameObject YellowEndPos;
    [SerializeField]
    GameObject BlueEndPos;

    public string bluePlayer_Name;
    public string yellowPlayer_Name;
    public string greenPlayer_Name;


    GameObject localPlayerObject;


    public UnityEvent onGameInitialized;
    public UnityEvent onGameStarted;
    public UnityEvent onGameEnded;

    public Text GameEndCounter;

    //Public coin variable trackers

    int blueCoin_Count;
    int GreenCoin_Count;
    int YellowCoin_Count;

    public Text blueCoin_CountText;
    public Text GreenCoin_CountText;
    public Text YellowCoin_CountText;
    
    public Text blueCoin_NameText;
    public Text GreenCoin_NameText;
    public Text YellowCoin_NameText;




    #endregion


    string tempTag;
    LayerMask tempLayer;
    
    void InitializeGame()
    {      
        if (thisLocalPlayerColor != "")
        {
            Debug.Log("InitializeGame");

             if (isGreenReady && isBlueReady && isYellowReady )
           
            {
                tempTag = localPlayerObject.tag;
                tempLayer = localPlayerObject.layer;
                localPlayerObject.tag = "MultiplayerPlayingPlayers";
                //   localPlayerObject.layer = 7;

                if (thisLocalPlayerColor == "Green")
                {
                    Debug.Log("Green");
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Green", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    localPlayerObject.transform.DOMove(GreenSpawnPos.transform.position, 0);
                    //    localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }
                if (thisLocalPlayerColor == "Blue")
                {
                    Debug.Log("Blue");
                    localPlayerObject.transform.DOMove(BlueSpawnPos.transform.position, 0);
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    //  localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }
                if (thisLocalPlayerColor == "Yellow")
                {
                    localPlayerObject.transform.DOMove(YellowSpawnPos.transform.position, 0);
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Yellow", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    //   localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }

                // Starting Countdown
                countdown_Text.gameObject.SetActive(true);
                StartCoroutine("Countdown", 7);


                onGameInitialized.Invoke();

                CameraController.Instance.transform.rotation = Quaternion.EulerAngles(0, 180, 0);

                GetRandomPositions(70, 10, 23.3f, 66.7f, 117.7f, 148.8f);
            }
        
                
             else if (isAIGameVS2 || isAIGameVS1)
            {

                isAIGameVS2 = false;
                isAIGameVS1 = false;
                tempTag = localPlayerObject.tag;
                tempLayer = localPlayerObject.layer;
                localPlayerObject.tag = "MultiplayerPlayingPlayers";               
               

                if (thisLocalPlayerColor == "Green")
                {
                    Debug.Log("Green");
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Green", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    localPlayerObject.transform.DOMove(GreenSpawnPos.transform.position, 0);
                    //    localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }
                if (thisLocalPlayerColor == "Blue")
                {
                    Debug.Log("Blue");
                    localPlayerObject.transform.DOMove(BlueSpawnPos.transform.position, 0);
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    //  localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }
                if (thisLocalPlayerColor == "Yellow")
                {
                    localPlayerObject.transform.DOMove(YellowSpawnPos.transform.position, 0);
                    photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Yellow", CameraController.Instance.Anchor.GetComponent<AssigningPlayerName>().nameText.text.ToString());

                    //   localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;

                }

                countdown_Text.gameObject.SetActive(true);
                StartCoroutine("Countdown", 7);
                onGameInitialized.Invoke();

                CameraController.Instance.transform.rotation = Quaternion.EulerAngles(0, 180, 0);

                GetRandomPositions(70, 10, 23.3f, 66.7f, 117.7f, 148.8f);
            }
        
           
        }      
    }


    public GameObject dome3DModel;


    public void ActivateDomeTrigger(bool isTrue)
    {
        photonView.RPC("activateDome", RpcTarget.AllBuffered,isTrue);
    }

    [PunRPC]
    public void activateDome(bool isTrue)
    {
        dome3DModel.SetActive(isTrue);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    private void Update()
    {
        if (CameraController.Instance.Anchor != null)
        {
            localPlayerObject = CameraController.Instance.Anchor.gameObject;
        }
    }

    public void increaseCoin()
    {
        if (thisLocalPlayerColor == "Blue")
        {
            photonView.RPC("IncreaseBlueCoin", RpcTarget.AllBuffered);
        }
         if (thisLocalPlayerColor == "Yellow")
        {
            photonView.RPC("IncreaseYellowCoin", RpcTarget.AllBuffered);
        } 
         if (thisLocalPlayerColor == "Green")
        {
            photonView.RPC("IncreaseGreenCoin", RpcTarget.AllBuffered);
        }

        //Checking if coin

    }


    [PunRPC]
    public void assigningPlayerName(string color, string name)
    {
        if (color == "Green")
        {
            greenPlayer_Name = name;
            GreenCoin_CountText.text =  "0";
            GreenCoin_NameText.text = greenPlayer_Name ;
        }
        else if (color == "Yellow")
        {
            yellowPlayer_Name = name;
            YellowCoin_CountText.text =  "0";
            YellowCoin_NameText.text =  yellowPlayer_Name;

        }
        else if (color == "Blue")
        {
            bluePlayer_Name = name;
            blueCoin_CountText.text =   "0";
            blueCoin_NameText.text = bluePlayer_Name;

        }


    }


    [PunRPC]
    public void IncreaseBlueCoin()
    {
        blueCoin_Count ++;
        blueCoin_CountText.text =  blueCoin_Count.ToString();
    }

    [PunRPC]
    public void IncreaseGreenCoin()
    {
        GreenCoin_Count++;
        GreenCoin_CountText.text = GreenCoin_Count.ToString();

    }

    [PunRPC]
    public void IncreaseYellowCoin()
    {
        YellowCoin_Count++;
        YellowCoin_CountText.text =  YellowCoin_Count.ToString();

    }


    [PunRPC]
    public void callingBoolToggle(string isColor, bool isTrue )
    {
        if (isColor == "Green")
        {
            isGreenReady=(isTrue);
            GreenReadyIndicator.SetActive(isTrue);
        }
        else if(isColor == "Blue")
        {
            isBlueReady=(isTrue);
            BlueReadyIndicator.SetActive(isTrue);

        }
        else if (isColor == "Yellow")
        {
            isYellowReady=(isTrue);
            YellowReadyIndicator.SetActive(isTrue);

        }
        InitializeGame();
        
    }

    public void StartGame()
    {
        StartCoroutine("CountdownGameEnd",30);
    }

    public void changeGreenToggle(bool isTrue)
    {
        //Disabling and Enabling player movement

        if (isTrue)
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            thisLocalPlayerColor = "Green";
        }
        else
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
            thisLocalPlayerColor = "";
        }

        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Green", isTrue);
    }

    public void changeBlueToggle(bool isTrue)
    {
        //Disabling and Enabling player movement

        if (isTrue)
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            thisLocalPlayerColor = "Blue";
        }
        else
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
            thisLocalPlayerColor = "";
        }

        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Blue", isTrue);

    }

    public void changeYellowToggle(bool isTrue)
    {
        //Disabling and Enabling player movement

        if (isTrue)
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            thisLocalPlayerColor = "Yellow";
        }
        else
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
            thisLocalPlayerColor = "";
        }

        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Yellow", isTrue);
    }

    IEnumerator Countdown(int countdownTime)
    {
        Debug.Log("countdownTime started");

        while (countdownTime > 0)
        {
         
           yield return new WaitForSeconds(1);
            countdownTime--;
            countdown_Text.text = countdownTime.ToString();

            if (countdownTime == 0) 
            {

                AudioManagerToJS.Instance.AudioToJS("Coin_MANIA_BG.mp3");

                localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
                onGameStarted.Invoke();
                StartGame();

                if (AI_Bot1 != null)
                {
                    AI_Bot1.GetComponent<CoinMania_AIbotManager>().startMovement();
                  
                }
                if(AI_Bot2 != null)
                {
                    AI_Bot2.GetComponent<CoinMania_AIbotManager>().startMovement();
                }
                if(AI_Bot3 != null)
                {
                    AI_Bot3.GetComponent<CoinMania_AIbotManager>().startMovement();

                }

            }
        }
       
    }


    IEnumerator CountdownGameEnd(int countdownTime)
    {
        

        while (countdownTime > 0)
        {

            yield return new WaitForSeconds(1);
            countdownTime--;
            GameEndCounter.text =countdownTime.ToString();

            if (countdownTime == 0)
            {
                GameEnded();
            }
        }

    }


  


    public void GameEnded()
    {

        ResetAllVariableNetworked();
        onGameEnded.Invoke();
        FinalScoreDisplay();

        localPlayerObject.tag = tempTag;
        localPlayerObject.layer = tempLayer;


        // Destroying AI bot after game ends
        if (AI_Bot1 != null)
        {
            PhotonNetwork.Destroy(AI_Bot1.GetComponent<PhotonView>().gameObject);

        }
        if (AI_Bot2 != null)
        {
            PhotonNetwork.Destroy(AI_Bot2.GetComponent<PhotonView>().gameObject);
        }
        if (AI_Bot3 != null)
        {
            PhotonNetwork.Destroy(AI_Bot3.GetComponent<PhotonView>().gameObject);

        }

        foreach (var item in allInstantiatedCoins)
        {
            if (item != null)
            {
                PhotonNetwork.Destroy(item.GetComponent<PhotonView>().gameObject);
            }
        }

        if (thisLocalPlayerColor == "Blue")
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            localPlayerObject.transform.DOMove(BlueEndPos.transform.position, 0);
            Invoke("EnableControler",.3f );
        }
        if (thisLocalPlayerColor == "Yellow")
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            localPlayerObject.transform.DOMove(YellowEndPos.transform.position, 0);
            Invoke("EnableControler", .3f);
        }
        if (thisLocalPlayerColor == "Green")
        {
            localPlayerObject.GetComponent<ThirdPersonController>().enabled = false;
            localPlayerObject.transform.DOMove(GreenEndPos.transform.position, 0);
            Invoke("EnableControler", .3f);
        }

        thisLocalPlayerColor = "";
        blueCoin_Count = 0;
        GreenCoin_Count = 0;
        YellowCoin_Count = 0;

        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Green", false);
        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Yellow", false);
        photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "Blue", false);

        

    }

    void EnableControler()
    {
        localPlayerObject.GetComponent<ThirdPersonController>().enabled = true;
       
    }


    [SerializeField] private GameObject coinPrefab = default;
    [SerializeField] private GameObject ai_Bot = default;


    List<GameObject> allInstantiatedCoins = new List<GameObject>();

    Vector3[] GetRandomPositions(int numPositions, float minDistance, float negzRange, float poszRange, float negxRange, float posxRange)
    {
        Vector3[] positions = new Vector3[numPositions];
        float y = 0.5f; // Constant y position

        // Generate first position randomly
        positions[0] = new Vector3(UnityEngine.Random.Range(negxRange, posxRange), y, UnityEngine.Random.Range(negzRange, poszRange));

        for (int i = 1; i < numPositions; i++)
        {
            // Generate random position
            Vector3 newPos;
            do
            {
                newPos = new Vector3(UnityEngine.Random.Range(negxRange, posxRange), y, UnityEngine.Random.Range(negzRange, poszRange));
            }
            // Check if minimum distance from previous points is met
            while (Vector3.SqrMagnitude(newPos - positions[i - 1]) < minDistance * minDistance);



            allInstantiatedCoins.Add(PhotonNetwork.InstantiateSceneObject(coinPrefab.name, newPos,Quaternion.identity));


            // Add position
            positions[i] = newPos;
        }
      
        return positions;
    }


    public Text rank1_Name;
    public Text rank2_Name;
    public Text rank3_Name;

    public Text rank1_Score;
    public Text rank2_Score;
    public Text rank3_Score;

    

  
    public void FinalScoreDisplay()
    {
      

        int[] array1 = { blueCoin_Count, GreenCoin_Count, YellowCoin_Count };
       
        string[] array2 = { bluePlayer_Name, greenPlayer_Name, yellowPlayer_Name };
     
        // Get the sorted indices
        for (int i = 0; i < array1.Length; i++)
        {
            for (int j = i + 1; j < array1.Length; j++)
            {
                if (array1[i] > array1[j])
                {
                    // Swap the numbers
                    int temp = array1[i];
                    array1[i] = array1[j];
                    array1[j] = temp;

                    // Swap the corresponding chars
                    string tempChar = array2[i];
                    array2[i] = array2[j];
                    array2[j] = tempChar;
                }
            }
        }


        if (rank1_Score != null)
        {
            rank1_Score.text = array1[2].ToString();
        }
        if (rank2_Score != null)
        {
            rank2_Score.text = array1[1].ToString();
        }
        if (rank3_Score != null)
        {
            rank3_Score.text = array1[0].ToString();
        }

        if (rank1_Name != null)
        {
            rank1_Name.text = array2[2];
        }
        if (rank2_Name != null)
        {
            rank2_Name.text = array2[1];
        }
        if (rank3_Name != null)
        {
            rank3_Name.text = array2[0];
        }

    }


    // If game will be against AI player

    public GameObject AI_Bot1;
    public GameObject AI_Bot2;
    public GameObject AI_Bot3; // Need when 2 players are available

    bool isAIGameVS2;
    bool isAIGameVS1;


    public void StartAnywayNetworked()
    {
        photonView.RPC("startAnyway", RpcTarget.AllBuffered);

    }


    [PunRPC]
    public void startAnyway()
    {
        Debug.Log(isGreenReady);
        Debug.Log(isBlueReady);
        if(isGreenReady && isBlueReady)
        {
            AI_Bot3 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, YellowSpawnPos.transform.position, Quaternion.identity);
            if (AI_Bot3 != null)
            {
                AI_Bot3.name = "AI Bot 3";            
            yellowPlayer_Name = AI_Bot3.name;
            }
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Yellow", yellowPlayer_Name);
            isAIGameVS1 = true;


            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);
      //      InitializeGame();

        }
        else if (isGreenReady&& isYellowReady)
        {
            AI_Bot3 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, BlueSpawnPos.transform.position, Quaternion.identity);
            if (AI_Bot3 != null)
            {
                AI_Bot3.name = "AI Bot 3";
                bluePlayer_Name = AI_Bot3.name;
            }
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", bluePlayer_Name);
            isAIGameVS1 = true;
            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);

            //   InitializeGame();
        }
        else if (isYellowReady && isBlueReady)
        {
            AI_Bot3 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, GreenSpawnPos.transform.position, Quaternion.identity);
            if (AI_Bot3 != null)
            {
                AI_Bot3.name = "AI Bot 3";
                greenPlayer_Name = AI_Bot3.name;
            }
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", greenPlayer_Name);
            isAIGameVS1 = true;
            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);

           // InitializeGame();
        }
        else if (isGreenReady)
        {
            AI_Bot1=PhotonNetwork.InstantiateSceneObject(ai_Bot.name, BlueSpawnPos.transform.position , Quaternion.identity);
            AI_Bot2=PhotonNetwork.InstantiateSceneObject(ai_Bot.name, YellowSpawnPos.transform.position, Quaternion.identity);

            if (AI_Bot1 != null)
            {
                AI_Bot1.name = "AI Bot 1";
                bluePlayer_Name = AI_Bot1.name;
            }
            if (AI_Bot2 != null)
            {
                AI_Bot2.name = "AI Bot 2";
                yellowPlayer_Name = AI_Bot2.name;
            }
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Yellow", yellowPlayer_Name);
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", bluePlayer_Name);





            isAIGameVS2 = true;
            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);

            //InitializeGame();
        }
        else if (isBlueReady)
        {

            AI_Bot1 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, GreenSpawnPos.transform.position, Quaternion.identity);
            AI_Bot2 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, YellowSpawnPos.transform.position, Quaternion.identity);

            if (AI_Bot1 != null)
            {
                AI_Bot1.name = "AI Bot 1";
                greenPlayer_Name = AI_Bot1.name;

            }
            if (AI_Bot2 != null)
            {
                AI_Bot2.name = "AI Bot 2";
                yellowPlayer_Name = AI_Bot2.name;
            }
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Green", greenPlayer_Name);
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Yellow", yellowPlayer_Name);



            isAIGameVS2 = true;
            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);

            // InitializeGame();
        }
        else if (isYellowReady)
        {
            AI_Bot1 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, GreenSpawnPos.transform.position, Quaternion.identity);
            AI_Bot2 = PhotonNetwork.InstantiateSceneObject(ai_Bot.name, BlueSpawnPos.transform.position, Quaternion.identity);
            if (AI_Bot1 != null)
            {
                AI_Bot1.name = "AI Bot 1";
                greenPlayer_Name = "AI Bot 1";

            }
            if (AI_Bot2 != null)
            {
                AI_Bot2.name = "AI Bot 2";
                bluePlayer_Name = "AI Bot 2";
            }

            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Green", greenPlayer_Name);
            photonView.RPC("assigningPlayerName", RpcTarget.AllBuffered, "Blue", bluePlayer_Name);

            GreenCoin_NameText.text = bluePlayer_Name;
            blueCoin_NameText.text = bluePlayer_Name;


            isAIGameVS2 = true;
            photonView.RPC("callingBoolToggle", RpcTarget.AllBuffered, "", true);

            //InitializeGame();
        }


    }

    public void AIBot1SCore()
    {
        

         if (isGreenReady)
        {
            photonView.RPC("IncreaseBlueCoin", RpcTarget.AllBuffered);
        }
        else if (isBlueReady)
        {
            photonView.RPC("IncreaseGreenCoin", RpcTarget.AllBuffered);
        }
        else if (isYellowReady)
        {
            photonView.RPC("IncreaseBlueCoin", RpcTarget.AllBuffered);
        }
    }
    public void AIBot2SCore()
    {
        if (isGreenReady)
        {
            photonView.RPC("IncreaseYellowCoin", RpcTarget.AllBuffered);
        }
        else if (isBlueReady)
        {
            photonView.RPC("IncreaseYellowCoin", RpcTarget.AllBuffered);
        }
        else if (isYellowReady)
        {
            photonView.RPC("IncreaseGreenCoin", RpcTarget.AllBuffered);
        }
    }

    public void AIBot3SCore()
    {
        if (isGreenReady && isBlueReady)
        {
            photonView.RPC("IncreaseYellowCoin", RpcTarget.AllBuffered);
        }
        else if (isBlueReady&& isYellowReady)
        {
            photonView.RPC("IncreaseGreenCoin", RpcTarget.AllBuffered);
        }
        else if (isYellowReady&&isGreenReady)
        {
            photonView.RPC("IncreaseBlueCoin", RpcTarget.AllBuffered);
        }
    }

    public void ResetAllVariableNetworked()
    {
        photonView.RPC("ResetAllVariable", RpcTarget.AllBuffered);

    }

    [PunRPC]
    public void ResetAllVariable()
    {
         isGreenReady = false;
         isBlueReady = false;
         isYellowReady = false;


         isAIGameVS2 = false;
         isAIGameVS1 = false;
    }



}
