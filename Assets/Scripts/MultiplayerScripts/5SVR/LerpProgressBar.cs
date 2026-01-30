using UnityEngine;
using UnityEngine.UI;

public class LerpProgressBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private float lerpDuration = 2.0f;

    private float startFill;
    private float startTime;

    public void StartLerp(float Targetfill)
    {
        startTime = Time.time;
        startFill = slider.value;
        StartCoroutine(LerpFill(Targetfill));
    }

    private System.Collections.IEnumerator LerpFill(float targetFill)
    {
        float elapsedTime = 0;

        while (elapsedTime < lerpDuration)
        {
            float t = elapsedTime / lerpDuration;
            slider.value = Mathf.Lerp(startFill, targetFill, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        slider.value = targetFill;
    }
}
