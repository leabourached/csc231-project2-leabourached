using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EyeGlow : MonoBehaviour
{
    public Light2D eyeLight;

    public float minIntensity = 0.8f;
    public float maxIntensity = 2.5f;
    public float pulseSpeed = 2f;

    void Update()
    {
        if (eyeLight == null)
            return;

        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        eyeLight.intensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            pulse
        );
    }
}