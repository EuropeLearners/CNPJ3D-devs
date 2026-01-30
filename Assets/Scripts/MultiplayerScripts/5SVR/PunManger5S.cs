using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using UnityEngine.SceneManagement;

using TMPro;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class PunManger5S : MonoBehaviourPunCallbacks
{


    [Tooltip("Network Player prefab to spawn. Must be in a /Resources folder.")]
    [SerializeField] private GameObject networkPlayerPrefab = default;

    [SerializeField] private GameObject scoccerBallNetworked = default;

    [SerializeField]
    bool startMultiplayerOnAwake = true;


    public static ExitGames.Client.Photon.Hashtable playerProperties = new ExitGames.Client.Photon.Hashtable();


    public UnityEvent callOnStart;
    public UnityEvent callOnLeaderLeft;
    public UnityEvent callOnHelperLeft;

    private void Start()
    {
        callOnStart.Invoke();

        if (startMultiplayerOnAwake)
        {
            connectMultiplayerModule();
        }

        EntryData.inGame = true;
    }

    public void connectMultiplayerModule()
    {
        PhotonNetwork.ConnectUsingSettings();

    }


    public void AvatarSelection()
    {
        //assigning Avatar
        int a = Random.RandomRange(0, 2);


        if (Application.isEditor)
        {
            // TESTING RPM avatar sync
            if (a == 0)
            {
                playerProperties["AvatarURL"] = "https://models.readyplayer.me/644e9dc5041fc9df4fa62c94.glb";
            }
            else
            {
                playerProperties["AvatarURL"] = "https://models.readyplayer.me/644e9dee6656464ed109c11e.glb";
            }

            playerProperties["PlayerName"] = "User" + Random.RandomRange(0, 588).ToString();
        }
        else
        {

            playerProperties["AvatarURL"] = EntryData.userCentralData.avatarUrl;
            playerProperties["PlayerName"] = EntryData.userCentralData.name;
        }
        PhotonNetwork.SetPlayerCustomProperties(playerProperties);
    }


   
    public void OnJoinRoomEvent()
    {


        if (PhotonNetwork.InRoom)
        {
            Debug.Log("You are already in a room.");
            return;
        }

        // handle room name
        // string room = PlayerPrefs.GetString(roomNamePrefsKey);
        string room = SceneManager.GetActiveScene().name.ToString() + Random.RandomRange(100, 999).ToString();

        if (string.IsNullOrEmpty(name))
        {
            Debug.Log("Please input a room name to join.");
            return;
        }

        var roomOptions = new RoomOptions { MaxPlayers = 4,PlayerTtl=-1};

        //  PhotonNetwork.JoinRandomRoom();
        PhotonNetwork.JoinOrCreateRoom(room, roomOptions, TypedLobby.Default);
    }

    public void OnLeaveRoomEvent()
    {
        if (!PhotonNetwork.InRoom)
        {
            Debug.Log("You are not in a room.");
            return;
        }

        PhotonNetwork.LeaveRoom();
    }

    public void spawnObject(GameObject gameObject, Vector3 position, Quaternion rotation)
    {
        PhotonNetwork.Instantiate(gameObject.name, position, rotation);
    }

    private void SpawnNetworkPrefab()
    {

        if (!networkPlayerPrefab)
        {
            Debug.LogError("No network prefab selected.", this);
            return;
        }

        if (PlayerPrefs.HasKey(SceneManager.GetActiveScene().name))
        {
            string json = PlayerPrefs.GetString(SceneManager.GetActiveScene().name);
            Vector3 position = JsonUtility.FromJson<Vector3>(json);
            transform.position = position;

            GameObject player = PhotonNetwork.Instantiate(networkPlayerPrefab.name, position, Quaternion.identity);

        }
        else
        {
            GameObject player = PhotonNetwork.Instantiate(networkPlayerPrefab.name, new Vector3(Random.RandomRange(-0.27f, .27f), Random.RandomRange(-2f, -3f), Random.RandomRange(-3.3f, -3.4f)), Quaternion.identity);

        }

        if (scoccerBallNetworked != null)
        {
            PhotonNetwork.InstantiateSceneObject(scoccerBallNetworked.name, new Vector3(115.418f, 6.236594f, 3.328983f), Quaternion.identity);
        }
        /*   BNG.NetworkPlayer np = player.GetComponent<BNG.NetworkPlayer>();
        if (np)
        {
            np.transform.name = "MyRemotePlayer";
            np.AssignPlayerObjects();
        }*/
    }

    #region PUN Overrides


    public UnityEvent connectedToMaster;
    public override void OnConnectedToMaster()
    {

        Debug.Log("Connected to PUN server.");
        AvatarSelection();

        connectedToMaster.Invoke();

      //  PhotonNetwork.JoinRandomRoom();

    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        

        Debug.Log("Disconnected from PUN server.");
    }
    public TMP_Text errorText;

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log("Join room failed: " + message+":"+ returnCode);
        errorText.text = message;
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("Join room failed: " + message);
     
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("Create room failed: " + message);
    }

   

    bool commonElement;
    public UnityEvent connectedToRoom;


    public TMP_InputField inputTextForRoomNumber;

    public override void OnJoinedRoom()
    {
        Debug.Log("You joined a room: " + PhotonNetwork.CurrentRoom.Name);

        //Assign name
        fiveSVR_Manager.assignAllNameFunction();

        Debug.Log("post  fiveSVR_Manager.assignAllNameFunction()");

        inputTextForRoomNumber.text = PhotonNetwork.CurrentRoom.Name;

        connectedToRoom.Invoke();
        // Player joined room

        StartCoroutine(delayStart());
    }

    public void changeRoomName()
    {
        inputTextForRoomNumber.text = PhotonNetwork.CurrentRoom.Name;
    }

    IEnumerator delayStart()
    {
        yield return new WaitForSeconds(1);
        GameObject[] goArrayPlayer = GameObject.FindGameObjectsWithTag("Player");
        GameObject[] goArrayOtherPlayer = GameObject.FindGameObjectsWithTag("OtherPlayer");

        GameObject[] resultArray = goArrayPlayer.Concat(goArrayOtherPlayer).ToArray();

        Debug.Log(resultArray.Length);

        int[] playerStorageArray = new int[4];
        int[] playerNumber = { 1, 2, 3, 4 };

        int m = 0;
        foreach (var item in resultArray)
        {
            m++;
            playerStorageArray[m] = ((int)item.GetComponent<PhotonView>().Owner.CustomProperties["PlayerNumber"]);
        }

       /* if (resultArray.Length == 0)
        {
            playerProperties["PlayerNumber"] = 1;
            Debug.Log("result");

        }
        else*/
        {
            for (int i = 0; i < playerNumber.Length; i++)
            {
                for (int j = 0; j < playerStorageArray.Length; j++)
                {
                    if (playerStorageArray[j] == playerNumber[i])
                    {
                        commonElement = true;
                        break;
                    }

                }
                if (!commonElement)
                {
                    playerProperties["PlayerNumber"] = playerNumber[i];

                    Debug.Log(playerNumber[i]);
                    break;
                }

                commonElement = false;
            }

        }

        PhotonNetwork.SetPlayerCustomProperties(playerProperties);

        SpawnNetworkPrefab();

    }

    public override void OnLeftRoom()
    {

        Debug.Log("You left a room.");

    }

    public FiveSVR_Manager fiveSVR_Manager;

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        fiveSVR_Manager.assignAllNameFunction();
        Debug.Log(newPlayer.NickName + " joined the room.");
    }

    public TMP_Text helperText;
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if ((int)otherPlayer.CustomProperties["PlayerNumber"] == 1)
        {
            callOnLeaderLeft.Invoke();
        }
        else
        {
            callOnHelperLeft.Invoke();
            helperText.text = (string)otherPlayer.CustomProperties["PlayerName"] + " has left the experience";
            
        }
        Debug.Log(otherPlayer.NickName + " left the room.");
    }

    #endregion

    public TMP_InputField roomName;
    public void joinExistingGame()
    {
        PhotonNetwork.JoinRoom(roomName.text.ToString());
    }

    public void createGame()
    {
        OnJoinRoomEvent();
    }

    public void reconnectAfterDisconnected()
    {
        PhotonNetwork.Reconnect();
    }

    public void disconnectPlayer()
    {
        PhotonNetwork.Disconnect();
    }

    public void keepPUN2Engaged()
    {
        StartCoroutine(KeepAliveCoroutine());
    }

    private IEnumerator KeepAliveCoroutine()
    {
        
        PhotonNetwork.SendAllOutgoingCommands(); // Force a network operation
        yield return new WaitForSeconds(3);
     //  Debug.Log("Engage");
        StartCoroutine(KeepAliveCoroutine());
            
    }


}
