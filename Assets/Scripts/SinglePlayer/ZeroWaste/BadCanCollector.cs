using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BadCanCollector : MonoBehaviour
{
    private CanCollecter canCollecter;

    private void Start()
    {
        canCollecter = FindAnyObjectByType<CanCollecter>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Returnable") || collision.gameObject.name.Contains("Good"))
        {
            canCollecter.IncreseCounter();
            Destroy(collision.gameObject);
        }
        else
        {
            Destroy(collision.gameObject);
        }
    }
}
