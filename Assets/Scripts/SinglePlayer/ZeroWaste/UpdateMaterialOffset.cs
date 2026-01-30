using UnityEngine;

public class UpdateMaterialOffset : MonoBehaviour
{
    public Vector2 startOffset = Vector2.zero; // The starting offset values
    public Vector2 targetOffset = new Vector2(1f, 1f); // The target offset values
    public float intervalDuration = 2f; // The duration of the interval in seconds

    private Renderer renderer;
    private Material material;

    private void Start()
    {
        renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            material = renderer.material;
        }
    }

    public void MoveConveyerBelt()
    {
        StartCoroutine(UpdateOffsetCoroutine());
    }

    public void StopOffsetUpdate()
    {
        StartCoroutine(CancelOffsetUpdate());
    }

    private System.Collections.IEnumerator UpdateOffsetCoroutine()
    {
        float elapsedTime = 0f;
        Vector2 currentOffset = startOffset;

        while (elapsedTime < intervalDuration)
        {
            // Calculate the lerp value based on the elapsed time and interval duration
            float t = elapsedTime / intervalDuration;

            // Update the current offset by lerping between the start and target offsets
            currentOffset = Vector2.Lerp(startOffset, targetOffset, t);

            // Set the updated offset to the material
            material.mainTextureOffset = currentOffset;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final offset is set to the target offset
        material.mainTextureOffset = targetOffset;
    }

    private System.Collections.IEnumerator CancelOffsetUpdate()
    {
        yield return new WaitForSeconds(2);
        StopAllCoroutines();
    }
}
