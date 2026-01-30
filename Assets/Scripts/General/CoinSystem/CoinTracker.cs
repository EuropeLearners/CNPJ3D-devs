using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CoinTracker : MonoBehaviour
{
    public Text counterText;
    private int _counterValue;
    public GameObject CoinCounter_UI;
    public ParticleSystem onCollideParticleSystem;

    public static CoinTracker Instance;


    public RectTransform addCoin_indication;
    public RectTransform subtractCoin_indication;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        counterText.text = "0";
    }
     public int counter
     {
         get { return _counterValue; }
         set
         {
             _counterValue = value;
             callFucntion();
         }
     }


    public UnityEvent coinReachThanTen;
    bool playOnce;
  
    public void callFucntion()
    {
        if(counter >= 0)
        {
            CoinCounter_UI.SetActive(true);
            counterText.gameObject.SetActive(true);
        }
        counterText.text = counter.ToString();
        

        if(counter>9 && counter < 12 && !playOnce)
        {
            coinReachThanTen.Invoke();
            playOnce = true;
        }
    }

    public void onCollisionEffect(Vector3 coinPosition)
    {
        onCollideParticleSystem.transform.position = coinPosition;
        onCollideParticleSystem.Play();
    }

    public void AddCoins(int numberOfCoin)
    {
        counter += numberOfCoin;

        //Addition indication fr coin counter
        StartCoroutine(AnimateScaleOnce(0.5f, addCoin_indication));

        counterText.text = counter.ToString();
        PlayerJSONUpdate.Instance.sendCoinData(counter);
        CNPJ3DApiManager.Instance.SaveCoins(counter);
    }

    private void OnTriggerEnter(Collider collision)
    {
      /*  if (collision.gameObject.CompareTag("Player"))
        {
            counter++;
            counterText.text = counter.ToString();

            PlayerJSONUpdate.Instance.sendCoinData(counter);
        }*/
    }

    public void SubtractCoins(int subtractValue)
    {
        counter = counter - subtractValue;

        //Substraction indication fr coin counter
        StartCoroutine(AnimateScaleOnce(0.5f, subtractCoin_indication));

        if (counter > 0)
        {
            PlayerJSONUpdate.Instance.sendCoinData(counter);
        }
        if (counter <= 0)
        {
            counter = 0;
            PlayerJSONUpdate.Instance.sendCoinData(counter);
        }

    }

    IEnumerator AnimateScaleOnce(float duration,RectTransform targetRect)
    {
        float halfDuration = duration / 2f;
        float timer = 0.0f;

        // First half of the animation (scale up)
        while (timer < halfDuration)
        {
            float scale = Mathf.Lerp(0f, 1f, timer / halfDuration);
            targetRect.localScale = new Vector3(scale, scale, 1);
            timer += Time.deltaTime;
            yield return null;
        }

        // Ensure it hits exactly scale 1 mid-point
        targetRect.localScale = new Vector3(1, 1, 1);

        // Second half of the animation (scale down)
        timer = 0.0f; // Reset timer for the second half
        while (timer < halfDuration)
        {
            float scale = Mathf.Lerp(1f, 0f, timer / halfDuration);
            targetRect.localScale = new Vector3(scale, scale, 1);
            timer += Time.deltaTime;
            yield return null;
        }

        // Ensure it returns to scale 0
        targetRect.localScale = new Vector3(0, 0, 1);
    }
}