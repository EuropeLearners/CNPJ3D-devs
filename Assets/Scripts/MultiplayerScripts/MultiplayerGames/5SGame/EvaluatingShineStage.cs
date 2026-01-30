using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvaluatingShineStage : MonoBehaviour
{
  
    public int totalTask;

    int counter=0;

    public GameObject winningPanel;


    public void evaluate3rdStage()
    {
        if (coolDown)
        {
            counter++;

            coolDown = false;
            StartCoroutine(coolDownBool());

            if (counter == totalTask)
            {
                StartCoroutine(activateWinningPanel());
                PlayerJSONUpdate.Instance.LevelProgress("block1", 3);
            }
        }
    }

    bool coolDown=true;

    IEnumerator activateWinningPanel()
    {
        yield return new WaitForSeconds(3);
        winningPanel.SetActive(true);

    }

    IEnumerator coolDownBool()
    {
        yield return new WaitForSeconds(1);
        coolDown = true;
    }
}
