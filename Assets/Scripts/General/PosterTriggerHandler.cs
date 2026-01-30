using UnityEngine;
using DG.Tweening;

public class PosterTriggerHandler : MonoBehaviour
{
    public Transform poster;               // The poster object
    public float scaleDuration = 0.5f;     // Time to scale in/out
    public float rotateDuration = 0.5f;    // Time to rotate
    public Vector3 forwardOffset = Vector3.zero; // Use this if your poster doesn't face Z+

    private Transform player;

    private void Start()
    {
        if (poster != null)
            poster.localScale = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            if (poster != null)
            {
                // Scale up
                poster.DOScale(Vector3.one, scaleDuration).SetEase(Ease.OutBack);

                // Compute flat forward direction (only Y rotation)
              /*  Vector3 direction = (player.position - poster.position);
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    // Apply a manual offset if your model doesn't face Z+
                    lookRotation *= Quaternion.Euler(forwardOffset);
                    poster.DORotateQuaternion(lookRotation, rotateDuration).SetEase(Ease.OutSine);
                }*/
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;

            if (poster != null)
                poster.DOScale(Vector3.zero, scaleDuration).SetEase(Ease.InBack);
        }
    }
}
