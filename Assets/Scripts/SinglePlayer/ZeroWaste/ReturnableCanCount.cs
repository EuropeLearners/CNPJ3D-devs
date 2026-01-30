using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnableCanCount : MonoBehaviour
{
    private CanCollecter canCollector;

    private void Start()
    {
        canCollector = FindAnyObjectByType<CanCollecter>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Bad") || collision.gameObject.name.Contains("Good"))
        {
            canCollector.IncreseCounter();
            Destroy(collision.gameObject);
        }
        else
        {
            Destroy(collision.gameObject);
        }
    }
}
