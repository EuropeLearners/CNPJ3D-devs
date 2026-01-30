using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using com.ootii.Cameras;



    public class DisableUnneededScriptsForOtherPlayers : MonoBehaviourPun
    {
        void Start()
        {
            PhotonView PV = GetComponent<PhotonView>();

            if (PV.IsMine)
            {
                gameObject.tag = "Player";

                // Look for  player follow camera
               GameObject obj  = GameObject.Find("Camera Rig");
            //   Debug.Log(obj.name);
            obj.GetComponent<CameraController>().Anchor = this.transform;
            
            }
            else
            {
                //   Destroy(canvas.gameObject);
                //  Destroy(usercont);
               /*  Destroy(GetComponent<ReadyPlayerMe.QuickStart.ThirdPersonController>());
                Destroy(GetComponent<ReadyPlayerMe.QuickStart.ThirdPersonMovement>());
                Destroy(GetComponent<ReadyPlayerMe.QuickStart.ThirdPersonLoader>());
           
                Destroy(GetComponent<ReadyPlayerMe.QuickStart.PlayerInput>());
                Destroy(GetComponent<CharacterController>());
                Destroy(GetComponent<GroundCheck>());  */
            }
        }
    }

