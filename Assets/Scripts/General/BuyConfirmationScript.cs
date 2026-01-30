using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuyConfirmationScript : MonoBehaviour
{
    int deductValue;

    public void UpdateDeductValue(int deductionValue)
    {
        deductValue = deductionValue;
    }

    public void DeductCoins()
    {
        CoinTracker.Instance.SubtractCoins(deductValue);
    }
}
