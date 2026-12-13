using UnityEngine;
using UnityEngine.UI;

// Put this on a UI Slider (in the pause menu and the settings screen).
// Each slider changes the music OR the sound effects. The volume is saved.
public enum VolumeType { Music, Effects }

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    public VolumeType type;

    void Start()
    {
        Slider slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;

        // start at the saved volume
        if (AudioManager.instance != null)
        {
            slider.value = AudioManager.instance.GetVolume(type);
        }

        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    void OnSliderChanged(float value)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetVolume(type, value);
        }
    }
}
