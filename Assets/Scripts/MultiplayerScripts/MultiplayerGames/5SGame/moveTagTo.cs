using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveTagTo : MonoBehaviour
{
    public GameObject[] tags = new GameObject[0];
    public GameObject[] parentObject = new GameObject[0];

   public void assignParent()
    {
        for (int i = 0; i < tags.Length; i++)
        {
            tags[i].transform.SetParent(parentObject[i].transform);
        }

    }
}
