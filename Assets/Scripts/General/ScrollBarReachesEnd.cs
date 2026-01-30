using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ScrollBarReachesEnd : MonoBehaviour
{

    public UnityEvent onScrollBarFull;

    public void CheckOnScrollBarFull()
    {
        if (this.gameObject.GetComponent<Scrollbar>().value == 0)
        {
            onScrollBarFull.Invoke();
        }
    }
}
