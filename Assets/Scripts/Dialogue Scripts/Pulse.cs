using System;
using UnityEngine;

public class Pulse : MonoBehaviour
{
    private Vector3 startscale;

    private void Awake()
    {
        startscale = transform.localScale;
        
    }

    private void Update()
    {
        transform.localScale = startscale * (1f + Mathf.Sin(Time.time * 2f)*0.05f); // Makes the button slowly grown and shrink
    }
}
