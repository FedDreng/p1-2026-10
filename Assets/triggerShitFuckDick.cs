using System;
using UnityEngine;
using UnityEngine.Events;

public class triggerShitFuckDick : MonoBehaviour
{
    [SerializeField] private UnityEvent shitEventFUCK;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            print("player in");
            shitEventFUCK.Invoke();
        }
    }
}
