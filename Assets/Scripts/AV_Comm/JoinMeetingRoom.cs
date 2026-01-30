using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class JoinMeetingRoom : MonoBehaviour
{
    

    [SerializeField]
  //  AgoraScreenSharingClientManager agoraController;

    public UnityEvent insideRoom;
    public UnityEvent leftRoom;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            insideRoom.Invoke();
        }

        if (other.gameObject.tag == "Player" /*&& !agoraController.joinedChannel*/ )
        {
           

            StartCoroutine(joinChannel());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            insideRoom.Invoke();
        }
        if (other.gameObject.tag == "Player" /*&& !agoraController.joinedChannel*/)
        {
            insideRoom.Invoke();
            StartCoroutine(joinChannel());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            leftRoom.Invoke();
       //     agoraController.LeaveChannel();

        }
    }

    IEnumerator joinChannel()
    {
      //  agoraController.JoinChannel();
        yield return new WaitForSeconds(3);

      //  if (!agoraController.joinedChannel)
        {
            StartCoroutine(joinChannel());
        }


    }


}
