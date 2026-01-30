using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinRotation : MonoBehaviour
{
    public Vector3 rotationAmount;
    public float rotationDuration = 1f;
    public float delayBetweenRotations;

    private void Start()
    {
        // Start the rotation loop coroutine
        StartCoroutine(RotateLoop());
    }

    private System.Collections.IEnumerator RotateLoop()
    {
        while (true)
        {
            // Rotate the GameObject on its current position
            Quaternion startRotation = transform.rotation;
            Quaternion targetRotation = startRotation * Quaternion.Euler(rotationAmount);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / rotationDuration;
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
                yield return null;
            }

            yield return new WaitForSeconds(delayBetweenRotations);
        }
    }
}
