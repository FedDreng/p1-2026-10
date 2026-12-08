using UnityEngine;

public class Checkpoint : MonoBehaviour
{

    //static variable will store the checkpoint globally across the acene
    public static Vector3 lastCheckpointPosition;
    public static bool isCheckpointSet = false;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color activeColor = Color.green;

    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            //save checkpoint position
            lastCheckpointPosition = transform.position;
            isCheckpointSet = true;
            isActivated = true;

            //optional visual feedback - don norman :p
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activeColor;
            }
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
