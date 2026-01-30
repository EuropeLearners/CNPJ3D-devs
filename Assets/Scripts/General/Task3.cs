using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Task3 : MonoBehaviour
{
    public GameObject PostPurchaseInfoPanel;
    public GameObject CorePanel;
    public GameObject InstructionsPanel;

    public UnityEvent onComplete;

    public void EnergyPanelCloser()
    {
        PostPurchaseInfoPanel.SetActive(true);
        StartCoroutine(InfoPanelCloser());
    }

    public float delayBeforeClose;

    IEnumerator InfoPanelCloser()
    {
        yield return new WaitForSeconds(delayBeforeClose);
        CorePanel.SetActive(false);
        InstructionsPanel.SetActive(false);

        // sending stage 1 completion data

       /* PlayerJSONUpdate.Instance.LevelProgress("block1", 1);
        LevelProgressBar.Instance.CheckLevelProgress(1);
        LevelProgressBar.Instance.ProgressInitializer();*/
        onComplete.Invoke();

    }
}
