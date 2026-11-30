using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        //tjekker om det er player som falder ned
        if (other.CompareTag("Player"))
        {
            //genstarter level, hvis du falder ned
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
