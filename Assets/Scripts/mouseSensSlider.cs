using System;
using UnityEngine;
using UnityEngine.UI;

public class mouseSensSlider : MonoBehaviour
{
    private void Start()
    {
        PlayerPrefs.SetFloat("mouseSensitivity", 0.6f);
        GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseSensitivity");
    }

    public void changeMouseSensitivity()
    {
        PlayerPrefs.SetFloat("mouseSensitivity", GetComponent<Slider>().value);
    }
}
