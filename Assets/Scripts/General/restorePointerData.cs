using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class restorePointerData : MonoBehaviour
{
    public GameObject initialPointerClone =null;  // Assign the Pointer prefab in the Inspector
    public Transform pointerTransform=null;
    private Transform initialPointerTransform;
    private string initialPointerTag;

    
    void OnEnable()
    {
        Debug.Log("TestCase 3");

        try
        {
            pointerTransform = GameObject.FindWithTag("MapPointer").transform;

            if (pointerTransform == null)
            {
                throw new System.Exception("Object with tag 'YourTag' not found");
            }

            // Use the found object
            Debug.Log("Object found: " + pointerTransform.name);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error: " + e.Message);
        }


      


        if (initialPointerClone!=null )
        {
          //  Debug.Log("TestCase 2");
            CheckAndRestorePointer();
            SaveInitialPointerProperties(pointerTransform);
        }
        if (pointerTransform != null  )
        {
         //   Debug.Log("TestCase 1");
            SaveInitialPointerProperties(pointerTransform);
            //pointerTransform = null;
        }
       
    }

    void SaveInitialPointerProperties(Transform pointerTransform)
    {
        initialPointerTransform = pointerTransform;
        initialPointerTag = pointerTransform.tag;

        initialPointerClone = Instantiate(pointerTransform.gameObject, this.transform);
        initialPointerClone.SetActive(false);

        Debug.Log("Saved initial properties of Pointer");
    }

    void CheckAndRestorePointer()
    {
        initialPointerClone.SetActive(true);
    }
}
