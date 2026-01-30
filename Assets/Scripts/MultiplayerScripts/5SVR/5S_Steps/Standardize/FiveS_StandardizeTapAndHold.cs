using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Photon.Pun;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FiveS_StandardizeTapAndHold : MonoBehaviourPun, IPointerDownHandler, IPointerUpHandler
{
    public Button button;
    private bool isButtonHeld = false;
    public float value = 0f;

    public Image BGImage;

    public GameObject[] AllGameObjectWhichNeedToSpawn;

    public ParticleSystem thumbsUpParticle;

    public UnityEvent cleanCompleted;

    public bool isLightControl;
    public bool isWallControl;

    public GameObject wallPaint;



    bool playOnce;

    void Update()
    {
        if (isButtonHeld)
        {


            photonView.RPC("changeValue", RpcTarget.All, value);


            value = Mathf.MoveTowards(value, 1f, Time.deltaTime / 4);
            foreach (var item in AllGameObjectWhichNeedToSpawn)
            {
                //  Color newColor = new Color(1, 0.9134181f, 0.1641509f, value);
                Color newColor = new Color(item.GetComponent<MeshRenderer>().material.color.r, item.GetComponent<MeshRenderer>().material.color.g, item.GetComponent<MeshRenderer>().material.color.b,value);
                item.GetComponent<MeshRenderer>().material.SetColor("_Color", newColor);
            }

            if (isLightControl)
            {
                RenderSettings.ambientIntensity = value*2;
            }
            if (isWallControl)
            {
                wallPaint.GetComponent<MeshRenderer>().material.SetFloat("_BumpScale",10-9*value);

            }

            BGImage.fillAmount = value;

            

        }

        if (value >= 1)
        {
            if (!playOnce)
            {
                playOnce = true;

                foreach (var item in AllGameObjectWhichNeedToSpawn)
                {
                    //  Color newColor = new Color(1, 0.9134181f, 0.1641509f, value);
                    Color newColor = new Color(item.GetComponent<MeshRenderer>().material.color.r, item.GetComponent<MeshRenderer>().material.color.g, item.GetComponent<MeshRenderer>().material.color.b, value);
                    item.GetComponent<MeshRenderer>().material.SetColor("_Color", newColor);
                }

                if (isLightControl)
                {
                    RenderSettings.ambientIntensity = value * 2;
                }
                if (isWallControl)
                {
                    wallPaint.GetComponent<MeshRenderer>().material.SetFloat("_BumpScale", 10 - 9 * value);

                }


                thumbsUpParticle.gameObject.transform.position = this.gameObject.transform.position;
                thumbsUpParticle.Play();

                cleanCompleted.Invoke();

            }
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
