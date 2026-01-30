using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

public class AssigningPlayerName : MonoBehaviourPun
{
    public GameObject nameTag;

    public TMP_Text nameText;

    // Start is called before the first frame update
    void Start()
    {
        PhotonView PV = GetComponent<PhotonView>();
        if (PV.IsMine)
        {
            nameText.text = (string)PV.Owner.CustomProperties["PlayerName"];
            nameTag.SetActive(false);
            
            return;
        }

        nameText.text= (string)PV.Owner.CustomProperties["PlayerName"]; 

    }

}
