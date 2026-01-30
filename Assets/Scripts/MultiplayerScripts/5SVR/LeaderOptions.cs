using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using com.ootii.Cameras;
using System.Linq;

public class LeaderOptions : MonoBehaviourPun
{
    public GameObject torch;

    [PunRPC]
    public void startTorch()
    {
        Debug.Log("torch");

        GameObject[] goArrayPlayer = GameObject.FindGameObjectsWithTag("Player");
        GameObject[] goArrayOtherPlayer = GameObject.FindGameObjectsWithTag("OtherPlayer");


        GameObject[] resultArray = goArrayPlayer.Concat(goArrayOtherPlayer).ToArray();



        foreach (var item in resultArray)
        {
            if ((string)item.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
            {
                torch.SetActive(true);
            }
        }

    }

   
    public void startLeaderTorch()
    {
        photonView.RPC("startTorch", RpcTarget.AllBuffered);

    }

}
