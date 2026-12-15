using System;
using UnityEngine;
using UnityEngine.UI;

public class mouseSensSlider : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseSensitivity");
        if (!PlayerPrefs.HasKey("mouseSensitivity"))
            PlayerPrefs.SetFloat("mouseSensitivity", 0.6f);
    }

    public void changeMouseSensitivity()
    {
        PlayerPrefs.SetFloat("mouseSensitivity", GetComponent<Slider>().value);
    }
}
