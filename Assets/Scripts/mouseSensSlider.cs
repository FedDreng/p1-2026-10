using System;
using UnityEngine;
using UnityEngine.UI;

public class mouseSensSlider : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Slider>().value = PlayerPrefs.GetFloat("mouseSensitivity");
    }

    public void changeMouseSensitivity()
    {
        PlayerPrefs.SetFloat("mouseSensitivity", GetComponent<Slider>().value);
    }
}
