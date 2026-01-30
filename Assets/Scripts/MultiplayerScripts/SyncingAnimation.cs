using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SyncingAnimation : MonoBehaviourPun
{
    public Animator animator;

    int actorNumber;
    float speed=0;
    bool grounded;
    bool freefall;
    bool IsSitting;
    Vector3 playerRot;

    float tempSpeed;
    bool tempGrounded;
    bool tempFreefall;
    bool tempIsSitting;



    private void Start()
    {
      
    }

   public void assignAvatar()
    {
        Invoke("assignAvatarDelay", 2);
    }
    public void assignAvatarDelay()
    {
       
        animator = this.transform.GetChild(0).GetComponent<Animator>();
        animator = this.transform.GetChild(1).GetComponent<Animator>();
        animator = this.transform.GetChild(2).GetComponent<Animator>();
    }






    [PunRPC]
    void SyncAnimation(float setSpeed, bool grounded, bool freefall,bool IsSitting, Vector3 playerRot, int actorNumber)
    {
        Debug.Log("SyncAnimation:");
     //   Debug.Log("actorNumber:" + actorNumber);
       
        if(photonView.OwnerActorNr== actorNumber && !photonView.IsMine)
        {
            animator.SetFloat("MoveSpeed", setSpeed);
            animator.SetBool("IsGrounded", grounded);
            animator.SetBool("FreeFall", freefall);
            animator.SetBool("IsSitting", IsSitting);
            animator.gameObject.transform.eulerAngles = playerRot;

        }
       // animator.SetInteger("AnimationState", actorNumber);
    }

    private void FixedUpdate()
{

       
        if (animator != null )
        {
            
            speed = animator.GetFloat("MoveSpeed");
            grounded = animator.GetBool("IsGrounded");
            freefall = animator.GetBool("FreeFall");
            IsSitting = animator.GetBool("IsSitting");
            playerRot = animator.gameObject.transform.eulerAngles;

            TriggerAnimation();
        }
        else if(animator == null  )
        {
           

            assignAvatarDelay();
        }

    }

    float speedTemp;
    bool groundedTemp;
    bool freefallTemp;
    bool IsSittingTemp;
    Vector3 playerRotTemp;

    void TriggerAnimation()
    {
        actorNumber = photonView.OwnerActorNr; // Generate a unique animation state based on the player's ID


        #region checking Animator update to send data  to server

        /*     if (speedTemp != speed)
             {
                 Debug.Log("test1");
                 speedTemp = speed;
                 SendingAnimationData();
             }

             if(groundedTemp != grounded)
             {
                 Debug.Log("test2");
                 groundedTemp = grounded;
                 SendingAnimationData();
             }

             if(freefallTemp!= freefall)
             {
                 Debug.Log("test3");
                 freefallTemp = freefall;
                 SendingAnimationData();
             }

             if (playerRotTemp != playerRot)
             {
                 Debug.Log("test4");
                 playerRotTemp = playerRot;
                 SendingAnimationData();
             }

             if (IsSittingTemp != IsSitting)
             {
                 Debug.Log("test5");
                 IsSittingTemp = IsSitting;
                 SendingAnimationData();
             }
        */ 

        if ( ( (Mathf.Abs(speedTemp- speed)>.5f || (speedTemp == 0&& speedTemp!=speed)) || IsSittingTemp != IsSitting || groundedTemp != grounded || freefallTemp != freefall || (Vector3.Distance( playerRotTemp, playerRot) >5 )) && photonView.IsMine )
        {
          //  Debug.Log("Speed Player : " + speed.ToString());
            speedTemp = speed; groundedTemp = grounded; freefallTemp = freefall; playerRotTemp = playerRot; IsSittingTemp = IsSitting;

            SendingAnimationData();
        }

        #endregion

    }

    public void SendingAnimationData()
    {

      //  Debug.Log("SendingAnimationData:");
        
        photonView.RPC("SyncAnimation", RpcTarget.OthersBuffered, speed, grounded, freefall, IsSitting, playerRot, actorNumber);

    }
}




