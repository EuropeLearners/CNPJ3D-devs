using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Photon.Pun;
using com.ootii.Cameras;
using TMPro;

public class FiveS_ScrolltoErase : MonoBehaviourPun
{


    public Image crackImage;
    public Image[] crackImageArray;
    public Slider sliderForImage;
    public ParticleSystem thumbsUpParticle;

    public AudioClip tapAndHoldSound;

    private void Start()
    {
        if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Leader")
        {
            sliderForImage.interactable = false;
        }
        if ((string)CameraController.Instance.Anchor.GetComponent<PhotonView>().Owner.CustomProperties["Role"] == "Helper")
        {
            sliderForImage.interactable = false;
        }
    }


    public void EraseImage()
    {
        photonView.RPC("EraseImagePUN", RpcTarget.AllBuffered, sliderForImage.value);

    }

    [PunRPC]
    public void EraseImagePUN(float sliderValue)
    {
        if(sliderValue>= sliderForImage.value)
        {
            sliderForImage.value = sliderValue;
            if (crackImage!= null)
            {
                crackImage.fillAmount = 1 - sliderValue;
            }
            if (crackImageArray.Length > 0)
            {
                foreach (var item in crackImageArray)
                {
                    item.fillAmount = 1 - sliderValue;
                }
            }
        }
        if (sliderValue >= 1)
        {
            FiveS_AudioManager.Instance.playAudioOneShot(tapAndHoldSound);


            thumbsUpParticle.gameObject.SetActive(true);
            thumbsUpParticle.Play();
            sliderForImage.gameObject.SetActive(false);
        }
          
    }

}
