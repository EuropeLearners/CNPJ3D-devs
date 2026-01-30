using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinMania_AIbotManager : MonoBehaviour
{


    public Vector3 startPos;
    public Vector3 endPos;

    public float speed;

    Vector3 currentTarget;


    bool isStartMovement;
    public void startMovement()
    {
        isStartMovement = true;
    }

    void Start()
    {
        currentTarget = RandomPointBetween(startPos, endPos);
        transform.LookAt(currentTarget);
    }

    void Update()
    {
        if (isStartMovement)
        {
            transform.position = Vector3.MoveTowards(transform.position, currentTarget, Time.deltaTime * 10 * speed);

            if (Vector3.Distance(transform.position, currentTarget) < 0.1f)
            {
                currentTarget = RandomPointBetween(startPos, endPos);
                transform.LookAt(currentTarget);
            }
        }
    }

    Vector3 RandomPointBetween(Vector3 start, Vector3 end)
    {
        float x = Random.Range(start.x, end.x);
        float y = Random.Range(start.y, end.y);
        float z = Random.Range(start.z, end.z);

        return new Vector3(x, y, z);
    }
}


