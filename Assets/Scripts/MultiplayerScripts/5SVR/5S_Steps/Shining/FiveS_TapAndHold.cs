using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FiveS_TapAndHold : MonoBehaviourPun, IPointerDownHandler, IPointerUpHandler
{

    public Button button;
    private bool isButtonHeld = false;
    public float value = 0f;

    public Image crackImage;

   
    void Start()
    {
        broom.SetActive(false);
    }

    public GameObject broom;
    // Max rotation angle

    public ParticleSystem thumbsUpParticle;

    public UnityEvent cleanCompleted;

    bool invokeOnce;
    void Update()
    {
        if (isButtonHeld)
        {
            //Debug.Log(value);

            photonView.RPC("changeValue", RpcTarget.All, value);
            // Increase value towards 1 while the button is held
            value = Mathf.MoveTowards(value, 1f, Time.deltaTime/4);
            crackImage.fillAmount = value;

            
            if (!broom.activeSelf && value<.5f)
            {
                broom.SetActive(true);
            }

            broom.GetComponent<Animator>().speed=1;
        }
        else
        {
            broom.GetComponent<Animator>().speed = 0;        
        }

        if (value == 1 && !invokeOnce)
        {
            invokeOnce = true;
            cleanCompleted.Invoke();

        }

    }



    [PunRPC]
    public void changeValue(float valueRemote)
    {
        
        value = valueRemote;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        
        if (button.interactable)
        {
            isButtonHeld = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isButtonHeld = false;
    }
}
