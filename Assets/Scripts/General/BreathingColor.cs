using UnityEngine;

public class BreathingColor : MonoBehaviour
{

    public Color breathInColor;
    public Color breathOutColor;

    public float breathDuration = 2.0f;

    private Renderer renderer;
    private float timer;

    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Calculate the lerp amount based on the timer and breath duration
        float lerp = Mathf.PingPong(timer, breathDuration) / breathDuration;

        // Lerp between breathInColor and breathOutColor based on the lerp amount
        renderer.material.color = Color.Lerp(breathInColor, breathOutColor, lerp);
    }
}
