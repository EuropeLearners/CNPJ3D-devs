using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using com.ootii.Cameras;


public class setInOrderManger : MonoBehaviour
{
    public static setInOrderManger Instance;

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

    public GameObject carrier;

    public GameObject localPlayerObject;

    public bool isCarrying;

 
    private void Start()
    {
      
    }

    public void spawnForPlayer()
    {
        if (localPlayerObject == null)
        {
            localPlayerObject = CameraController.Instance.Anchor.gameObject;

        }

        carrier.transform.SetParent(localPlayerObject.transform);

        carrier.transform.localPosition = new Vector3(0, 2, 0);
    }

    public UnityEvent onCarrying;
    public UnityEvent onDropping;

    private void Update()
    {
        if (isCarrying)
        {
            onCarrying.Invoke();
        }
        else
        {
            onDropping.Invoke();
        }
    }


    public GameObject parallelObject_Obj;
    public GameObject objectToCarry_Obj;
    public string area_toPut;

    public void CarryObject(GameObject objectToCarry,GameObject prallelObject,string area)
    {
        parallelObject_Obj = prallelObject;
        objectToCarry_Obj = objectToCarry;
        area_toPut = area;
        spawnForPlayer();

        objectToCarry.transform.SetParent(carrier.transform);

        objectToCarry.transform.localPosition = new Vector3(0, 0, 0);

        objectToCarry.transform.localScale = new Vector3(objectToCarry.transform.localScale.x / 3, objectToCarry.transform.localScale.y / 3, objectToCarry.transform.localScale.z / 3);

        isCarrying = true;
    }

    public GameObject wrongAreaToPut;
    public GameObject Completed2ndRound;

    public int numberOfObjects;
     int numberOfObjects_Count=0;

    public void DropObject(string area)
    {

        if (!parallelObject_Obj.activeSelf)
        {
            if (area_toPut == area)
            {
                isCarrying = false;
                parallelObject_Obj.SetActive(true);
                Destroy(objectToCarry_Obj);               

                numberOfObjects_Count++;    
              //  Debug.Log(numberOfObjects_Count);

                if (numberOfObjects_Count == numberOfObjects)
                {
                    Completed2ndRound.SetActive(true);
                }
            }
            else
            {
                wrongAreaToPut.SetActive(true);
            }
        }
    }

}
