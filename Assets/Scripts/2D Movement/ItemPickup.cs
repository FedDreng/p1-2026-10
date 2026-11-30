using UnityEngine;

public class ItemPickup : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        //tjekker om det er spilleren som rammer objektet
        if (other.CompareTag("Player"))
        {
            //fortæller ItemManager at player har samlet et item op
            if (ItemManager.Instance != null)
            {
                ItemManager.Instance.CollectItem();
            }

            //fjerner item fra bane, når det er samlet op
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
