using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Photon.Pun;

public class FiveS_Sorting : MonoBehaviourPun
{

    public static FiveS_Sorting Instance;

    public bool sortingDone;

    public void Awake()
    {
        //Making Singleton

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }


    private Dictionary<int, int> rightSortingOrder = new Dictionary<int, int>()
        {
    {1,0 },{2,0},{3,0},{4,0 },{5,0},{6,0},{7,0 },{8,0},{9,0},{10,0},{11,0},{12,0}      };

    private Dictionary<int, int> currentSortingOrder = new Dictionary<int, int>()
        {
    {1,-1},{2,-1},{3,-1},{4,-1 },{5,-1},{6,-1},{7,-1},{8,-1},{9,-1},{10,-1},{11,-1},{12,-1}       };


    public List<GameObject> sortingTags;
    public List<Material> colorMat;

    

    [PunRPC]
    public void changeCurrentSorting(int a , int b)
    {

        rightSortingOrder[a] = b;
      


        for (int i = 0; i < sortingTags.Count+1; i++)
        {
            if (i == a)
            {
                if (b == 1)
                {
                    currentSortingOrder[a ] = b - 1;
                    sortingTags[a - 1].gameObject.SetActive(true);
                    sortingTags[a - 1].GetComponent<Renderer>().material = colorMat[b-1];
                }
                if (b == 2)
                {
                    currentSortingOrder[a ] = b - 1;

                    sortingTags[a - 1].gameObject.SetActive(true);

                    sortingTags[a - 1].GetComponent<Renderer>().material = colorMat[b-1];

                }
                if (b == 3)
                {
                    currentSortingOrder[a ] = b - 1;

                    sortingTags[a - 1].gameObject.SetActive(true);

                    sortingTags[a - 1].GetComponent<Renderer>().material = colorMat[b-1];

                }

            }
        }

    }


    int keyOfItem;
    public void choosenObject(int choosenItemNumber)
    {
        keyOfItem = choosenItemNumber;
        Debug.Log(keyOfItem);
    }


    public void assignObjectSortingTags( int value)
    {
        photonView.RPC("changeCurrentSorting", RpcTarget.All,(int) keyOfItem, value);

    }





    private void Start()
    {
        foreach (var item in sortingTags)
        {
            item.SetActive(false);
        }

        //Making it true will make sure that it wont interrupt ongoin process e.g: if set in order in process then sort_put on place wont interupt
        FIveS_SetInOrder.Instance.setInOrderDone = true;
        FIveS_SetInOriginalOrder.Instance.setInOrderDone = true;
    }

    public void checkSorting()
    {
        photonView.RPC("evaluateSorting", RpcTarget.All);

    }

    public UnityEvent sortingCompleted;

    public UnityEvent sortingNotCompleted;


    [PunRPC]
    void evaluateSorting()
    {
        foreach (var key in currentSortingOrder.Keys)
        {
            Debug.Log(key.ToString()+ currentSortingOrder[key]);
        }


        if (!checkingDisctionaryZero())
        {
            Debug.Log("SortingCompleted");
            sortingDone = true;
            sortingCompleted.Invoke();
        }
        else
        {
            sortingNotCompleted.Invoke();
        }
    }

     bool checkingDisctionaryZero()
    {
        foreach (var key in currentSortingOrder.Keys)
        {
            if (currentSortingOrder[key] == -1)
            {
                return true;
            }
        }
        return false;
    }


    public bool AreDictionariesSame<TKey, TValue>(Dictionary<TKey, TValue> dict1, Dictionary<TKey, TValue> dict2)
    {
        if (dict1.Count != dict2.Count)
            return false;

        foreach (var key in dict1.Keys)
        {
            if (!dict2.ContainsKey(key) || !EqualityComparer<TValue>.Default.Equals(dict1[key], dict2[key]))
                return false;
        }
        return true;
    }
}
