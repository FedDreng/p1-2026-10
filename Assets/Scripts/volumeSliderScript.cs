using UnityEngine;
using UnityEngine.UI;

public class volumeSliderScript : MonoBehaviour
{
    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();
        
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat("volume", 1f);   // load the saved value (default 1)
        slider.onValueChanged.AddListener(SetVolume);
        SetVolume(slider.value);
    }

    void SetVolume(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat("volume", v);                     // keeps it between sessions
    }
}