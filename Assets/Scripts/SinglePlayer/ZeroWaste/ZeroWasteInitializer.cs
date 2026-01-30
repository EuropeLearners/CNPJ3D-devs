using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ZeroWasteInitializer : MonoBehaviour
{
    public List<GameObject> objectsToActivateAtStart;
    public List<GameObject> objectsToDeactivateAtStart;

    public void InitializeGame()
    {
        foreach (GameObject obj in objectsToActivateAtStart)
        {
            obj.SetActive(true);
        }

        foreach (GameObject obj in objectsToDeactivateAtStart)
        {
            obj.SetActive(false);
        }
    }
}
