using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OnGameEnd : MonoBehaviour
{
    public Text TotalCansText;
    public Text missedCans;
    public Text faultysorts;

    private int totalFaults;
    private int totalmissed;
    private int totalwastedCans;

    private CanCollecter canCollector;


    // Start is called before the first frame update
    void Start()
    {
        canCollector = FindAnyObjectByType<CanCollecter>();
    }
    public void CalculateEndResult()
    {
        totalFaults = canCollector.counter;
        totalmissed = canCollector.missedCounter;
        totalwastedCans = totalFaults + totalmissed;
        missedCans.text = "Missed Cans : " + totalmissed;
        faultysorts.text = "Wrongly Sorted Cans : " + totalFaults;
        TotalCansText.text = "Possible Customer Complains in a day are: " + totalwastedCans*8*52;
    }
}
