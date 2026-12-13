using System;
using UnityEngine;

public class DialogueBox : MonoBehaviour
{
   public Dialogue dialogue;
   private bool playerInRange;
   public GameObject ePrompt;  // Shows the "E" button when player is near NPC

   private void Start()
   {
      ePrompt.SetActive(false);
   }

   private void Update()
   {
      if (playerInRange && Input.GetKeyDown(KeyCode.E))
      {
         StartDialogue();
      }
   }
   public void StartDialogue()
   {
      ePrompt.SetActive(false); // Hides the "E" button when conversation starts
      FindFirstObjectByType<DialogueManager>().StartDialogue(dialogue);
   }
   
   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         print("player in");
         playerInRange = true;
         ePrompt.SetActive(true);
         Debug.Log("Press E");
      }
   }

   private void OnTriggerExit(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         playerInRange = false;
         ePrompt.SetActive(false);
         FindFirstObjectByType<DialogueManager>().EndDialogue();
      }
   }

   private void OnTriggerEnter2D(Collider2D other)
   {
      if (other.CompareTag("Player"))
      {
         print("player in");
         playerInRange = true;
         ePrompt.SetActive(true);
         Debug.Log("Press E");
      }
   }

   private void OnTriggerExit2D(Collider2D other)
   {
      if (other.CompareTag("Player"))
      {
         playerInRange = false;
         ePrompt.SetActive(false);
         FindFirstObjectByType<DialogueManager>().EndDialogue();
      }
   }
}
