using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class brightness : MonoBehaviour
{
    public Slider slider;
    public Volume volume;
    ColorAdjustments colorAdjustments;

    void Start()
    {
        volume.profile.TryGet(out colorAdjustments);
        slider.onValueChanged.AddListener(SetBrightness);
    }

    public void SetBrightness(float value)
    {
        colorAdjustments.postExposure.value = value;
    }
}