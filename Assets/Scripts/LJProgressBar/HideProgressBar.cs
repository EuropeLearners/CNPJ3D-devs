using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideProgressBar : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(hideProgressUI());
    }

    IEnumerator hideProgressUI()
    {
        yield return new WaitForSeconds(7);

        this.gameObject.SetActive(false);
    }
}
