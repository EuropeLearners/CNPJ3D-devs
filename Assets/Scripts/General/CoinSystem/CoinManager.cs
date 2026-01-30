using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    
    public static int CoinCounter;

    private void Start()
    {
        this.gameObject.transform.eulerAngles = new Vector3(90, 0, 0);
    }


    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            AudioManagerToJS.Instance.AudioToJS("coin_pick.mp3");

            CoinTracker.Instance.AddCoins(1);
            CoinTracker.Instance.onCollisionEffect(this.transform.position);

            Destroy(this.gameObject);
            
        }
    }

    private IEnumerator DisableGameObjectOnAnimPlayed()
    {
        yield return new WaitForSeconds(0.5f);
         
    }
}
