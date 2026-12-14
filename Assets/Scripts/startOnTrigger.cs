using UnityEngine;
using UnityEngine.Events;

public class StartOnTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent eventHappen;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Trigger entered by: " + other.name);

            eventHappen.Invoke();
        }
    }
}