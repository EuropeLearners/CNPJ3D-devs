using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeetinRoomLateSpawn : MonoBehaviour
{

    public GameObject obj1;
    public GameObject obj2;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(startAfterDealy());
    }

    IEnumerator startAfterDealy()
    {
        yield return new WaitForSeconds(3);
        obj1.SetActive(true);
        obj2.SetActive(true);
    }

    
}
