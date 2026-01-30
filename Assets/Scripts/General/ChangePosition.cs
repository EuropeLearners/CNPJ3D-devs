using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class ChangePosition : MonoBehaviour
{

    public static ChangePosition Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    
    }

    public void changePosition(GameObject objectToMove,Vector3 endPosition)
    {
        objectToMove.transform.DOMove(endPosition,0);
    }
    public void changePosition(GameObject objectToMove, Vector3 endPosition, float timeToReach)
    {
        objectToMove.transform.DOMove(endPosition, timeToReach);
    }



}
