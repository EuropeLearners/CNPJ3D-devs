using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
public class CoinCollection_CoinManager : MonoBehaviourPun
{

    public ParticleSystem explosionParticle;
    public GameObject coinModel;

    private void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.tag == "MultiplayerPlayingPlayers")
        {
            GetComponent<Collider>().enabled = false;
            this.transform.GetChild(0).gameObject.SetActive(false) ;
            CoinCollectionGameManager.Instance.increaseCoin();

            explosionParticle.Play();
            AudioManagerToJS.Instance.AudioToJS("coin_pick.mp3");
            Debug.Log("coin collected");
        }

        else if (other.gameObject.name == "AI Bot 1")
        {
            GetComponent<Collider>().enabled = false;
            this.transform.GetChild(0).gameObject.SetActive(false);

            CoinCollectionGameManager.Instance.AIBot1SCore();
        }
        else if(other.gameObject.name == "AI Bot 2")
        {
            GetComponent<Collider>().enabled = false;
            this.transform.GetChild(0).gameObject.SetActive(false);

            CoinCollectionGameManager.Instance.AIBot2SCore();
        }

        else if(other.gameObject.name == "AI Bot 3")
        {
            GetComponent<Collider>().enabled = false;
            this.transform.GetChild(0).gameObject.SetActive(false);

            CoinCollectionGameManager.Instance.AIBot2SCore();
        }

        if (other.gameObject.layer == 3)
        {
            Destroy(coinModel.gameObject);
            StartCoroutine(delayToDestroy());
            
        }

        IEnumerator delayToDestroy()
        {
            yield return new WaitForSeconds(1);
            PhotonNetwork.Destroy(photonView.gameObject);

        }

    }
}
