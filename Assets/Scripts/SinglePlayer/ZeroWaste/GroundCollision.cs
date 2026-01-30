using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCollision : MonoBehaviour
{
    private CanCollecter canCollector;

    private void Start()
    {
        canCollector = FindAnyObjectByType<CanCollecter>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Can"))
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
