using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
public class PUNManager : MonoBehaviourPunCallbacks
{

    [Tooltip("Network Player prefab to spawn. Must be in a /Resources folder.")]
    [SerializeField] private GameObject networkPlayerPrefab = default;

    [SerializeField] private GameObject scoccerBallNetworked = default;

    [SerializeField]
    bool startMultiplayerOnAwake=true;


    ExitGames.Client.Photon.Hashtable playerProperties = new ExitGames.Client.Photon.Hashtable();


    

    private void Start()
    {
        if (startMultiplayerOnAwake)
        {
            connectMultiplayerModule();
        }
    }

    public void connectMultiplayerModule()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    public void OnJoinRoomEvent()
    {


        if (PhotonNetwork.InRoom)
        {
            Debug.Log("You are already in a room.");
            return;
        }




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

            playerProperties["PlayerName"] = "";



        }
        else
        {
            Debug.Log("AvatarURL_PUNManager" + EntryData.userCentralData.avatarUrl);
            playerProperties["AvatarURL"] = EntryData.userCentralData.avatarUrl;
            playerProperties["PlayerName"] = EntryData.userCentralData.name;
        }
        PhotonNetwork.SetPlayerCustomProperties(playerProperties);

        //PhotonNetwork.JoinRoom();
        joinRoom();
        // handle room name
        // string room = PlayerPrefs.GetString(roomNamePrefsKey);

    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
       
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

    public bool AlwaysStartWithDefinedPosition;
    public Vector3 positionOfPlayer;
    public Vector3 rotationOfPlayer;

    private void SpawnNetworkPrefab()
    {
       
        if (!networkPlayerPrefab)
        {
            Debug.LogError("No network prefab selected.", this);
            return;
        }
        if (AlwaysStartWithDefinedPosition == false)
        {
            if (PlayerPrefs.HasKey(SceneManager.GetActiveScene().name))
            {


                string json = PlayerPrefs.GetString(SceneManager.GetActiveScene().name);
                Vector3 position = JsonUtility.FromJson<Vector3>(json);
                transform.position = position;

                GameObject player = PhotonNetwork.Instantiate(networkPlayerPrefab.name, position, Quaternion.identity);

            }
            else
            {
                GameObject player = PhotonNetwork.Instantiate(networkPlayerPrefab.name, new Vector3(-128.0317f, 7.36f, 55.11f), Quaternion.identity);

            }
        }
        else
        {
            GameObject player = PhotonNetwork.Instantiate(networkPlayerPrefab.name, positionOfPlayer, 
                Quaternion.EulerAngles(rotationOfPlayer.x, rotationOfPlayer.y, rotationOfPlayer.z) );

        }

        if (scoccerBallNetworked != null)
        {
            PhotonNetwork.InstantiateSceneObject(scoccerBallNetworked.name, scoccerBallNetworked.transform.position, Quaternion.identity);
        }
        /*   BNG.NetworkPlayer np = player.GetComponent<BNG.NetworkPlayer>();
        if (np)
        {
            np.transform.name = "MyRemotePlayer";
            np.AssignPlayerObjects();
        }*/
    }

    #region PUN Overrides

    public override void OnConnectedToMaster()
    {
      
        Debug.Log("Connected to PUN server.");
        Invoke("OnJoinRoomEvent", PlayerSpawndelay);

       

    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected from PUN server.");
        if (PlayerPrefs.HasKey(SceneManager.GetActiveScene().name))
        {


            string json = PlayerPrefs.GetString(SceneManager.GetActiveScene().name);
            Vector3 position = JsonUtility.FromJson<Vector3>(json);
            transform.position = position;

            Instantiate(networkPlayerPrefab, position, Quaternion.identity);

        }
        else
        {
           Instantiate(networkPlayerPrefab, new Vector3(Random.RandomRange(0.1f, 2.1f), 0, Random.RandomRange(0.1f, 2.1f)), Quaternion.identity);

        }
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log("Join room failed: " + message);
        joinRoom();
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("Create room failed: " + message);
        joinRoom();
    }

    public UnityEvent playerJoinedRoom;
    public float PlayerSpawndelay=0;

    public override void OnJoinedRoom()
    {
        playerJoinedRoom.Invoke();
        Debug.Log("You joined a room: " + PhotonNetwork.CurrentRoom.Name);
        SpawnNetworkPrefab();
    }
    public override void OnLeftRoom()
    {
        
        Debug.Log("You left a room.");
            
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName + " joined the room.");
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log(otherPlayer.NickName + " left the room.");
    }

    public void joinRoom()
    {
        string room;
        if (!Application.isEditor)
        {
            room = GetLastPartOfUrl(Application.absoluteURL);
        }
        else
        {
            room = SceneManager.GetActiveScene().name.ToString() + Random.RandomRange(111, 999).ToString();
        }


        if (string.IsNullOrEmpty(name))
        {
            Debug.Log("Please input a room name to join.");
            return;
        }

        var roomOptions = new RoomOptions { MaxPlayers = 10 };
        PhotonNetwork.JoinOrCreateRoom(room, roomOptions, TypedLobby.Default);

    }


    #endregion

    string GetLastPartOfUrl(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogWarning("URL is empty or null.");
            return string.Empty;
        }

        // Find the last slash in the URL
        int lastSlashIndex = url.LastIndexOf('/');
        if (lastSlashIndex == -1)
        {
            Debug.LogWarning("No slashes found in the URL.");
            return string.Empty;
        }

        // Extract the part after the last slash
        return url.Substring(lastSlashIndex + 1);
    }
}
