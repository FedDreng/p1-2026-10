using System;
using UnityEngine;

public class Deathzonesfixed : MonoBehaviour
{
    public Transform respawnPoint;
    public Transform player2;

    public Vector2 player2Offset = new Vector2(1.5f, 0f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Respawns player 1
            other.transform.position = respawnPoint.position;
            
            //Respawns player 2 next to player 1
            player2.position = (Vector2)respawnPoint.position + player2Offset;
        }
        
       
        
    }
}
