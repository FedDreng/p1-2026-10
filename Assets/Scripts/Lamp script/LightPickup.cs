using UnityEngine;

public class LightPickup : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (LampController.instance  != null)
            {
                LampController.instance.AddLight();
                lightAdjust.lightAdjustInstance.AddLight();
            }

            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
