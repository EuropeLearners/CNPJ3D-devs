using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using com.ootii.Cameras;
using System.Linq;
public class EmergencyLights : MonoBehaviourPun
{
    public AudioClip EmergencyLightSound;
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" &&  Input.GetKey(KeyCode.E))
        {
            FiveS_AudioManager.Instance.playAudioOneShot(EmergencyLightSound);

            photonView.RPC("emergencyLights", RpcTarget.AllBuffered);
        }
    }
   
   

    public Renderer[] tubeLights;
    public Light[] pointLights;

    [PunRPC]
    public void emergencyLights()
    {
        foreach (var item in tubeLights)
        {
            item.sharedMaterial.SetColor("_EmissionColor", Color.white);
        }
        foreach (var item in pointLights)
        {
            item.enabled = true;
        }
    }
}
