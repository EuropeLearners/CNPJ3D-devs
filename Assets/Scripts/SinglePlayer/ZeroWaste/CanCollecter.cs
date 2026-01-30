using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanCollecter : MonoBehaviour
{
    public int counter;
    public Text FaultText;

    public Text MissedText;
    public int missedCounter;


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name.Contains("Bad") || (collision.gameObject.name.Contains("Returnable")))
        {
            missedCounter++;
            MissedText.text = "Missed Cans : " + missedCounter.ToString();
        }
    }

    public void IncreseCounter()
    {
        counter++;
        FaultText.text = "Wrongly Sorted : " + counter.ToString();
    }

    public void ResetCounters()
    {
        counter = 0;
        missedCounter = 0;
        FaultText.text = "Wrongly Sorted : " + counter.ToString();
        MissedText.text = "Missed Cans : " + missedCounter.ToString();
    }
}
