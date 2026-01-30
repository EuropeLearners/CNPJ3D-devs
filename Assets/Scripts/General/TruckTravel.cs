using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Linq;

public class TruckTravel : MonoBehaviourPunCallbacks
{

    public List<Transform> waypoints; // Array to store the waypoints
    public float moveSpeed = 5f; // Speed at which the object moves
    public float rotationSpeed = 2f; // Speed at which the object rotates
    private int currentWaypointIndex = 0; // Index of the current waypoint


    private void Start()
    {
        //if (GetComponent<PhotonView>().AmOwner)
        {
            GameObject wayPoint = GameObject.Find("wayPoints");
            for (int i = 0; i < wayPoint.transform.childCount; i++)
            {
                waypoints.Add(wayPoint.transform.GetChild(i));
            }
        }
    }



    void Update()
    {
        // Check if there are waypoints in the array
        if (waypoints.Count > 0 /*&& GetComponent<PhotonView>().AmOwner*/)
        {
            // Calculate the direction to the current waypoint
            Vector3 direction = waypoints[currentWaypointIndex].position - transform.position;

            // Rotate towards the current waypoint
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Move towards the current waypoint
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

            // Check if the object is close to the current waypoint
            if (Vector3.Distance(transform.position, waypoints[currentWaypointIndex].position) < 0.3f)
            {
                // Move to the next waypoint in the array
                currentWaypointIndex++;

                // If reached the end of the array, loop back to the beginning
                if (currentWaypointIndex >= waypoints.Count)
                {
                    currentWaypointIndex = 0;
                }
            }
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CoinTracker.Instance.SubtractCoins(50);
        }
    }

}
