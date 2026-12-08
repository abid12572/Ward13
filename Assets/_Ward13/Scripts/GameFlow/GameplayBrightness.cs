using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
public class GameplayBrightness : MonoBehaviour
{
    private ColorAdjustments colorAdjustments;
    private float baselineExposure;

    private void Start()
    {
        Volume volume = GetComponent<Volume>();

        if (volume.profile.TryGet(out colorAdjustments))
        {
            baselineExposure = colorAdjustments.postExposure.value;

            float brightness = PlayerPrefs.GetFloat("Brightness", 0.5f);

            ApplyBrightness(brightness);
        }
        else
        {
            Debug.LogWarning("Color Adjustments override not found.");
        }
    }

    public void ApplyBrightness(float brightness)
    {
        if (colorAdjustments == null)
            return;

        brightness = Mathf.Clamp01(brightness);

        float exposureOffset = Mathf.Lerp(-1f, 1f, brightness);

        colorAdjustments.postExposure.Override(
            baselineExposure + exposureOffset
        );
    }
}