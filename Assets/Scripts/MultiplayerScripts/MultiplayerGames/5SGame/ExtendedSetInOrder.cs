using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ExtendedSetInOrder : MonoBehaviour
{

    int counter = 0;

    public UnityEvent onCompleteingExtendedTask;

    public void counterForTask()
    {
        counter++;

        if (counter == 2)
        {
            onCompleteingExtendedTask.Invoke(); 
        }
    }
}
