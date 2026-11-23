using UnityEngine;

public class DialogueBox : MonoBehaviour
{
   public Dialogue dialogue;
   private bool playerInRange;

   private void Update()
   {
      if (playerInRange && Input.GetKeyDown(KeyCode.E))
      {
         StartDialogue();
      }
   }
   public void StartDialogue()
   {
      FindFirstObjectByType<DialogueManager>().StartDialogue(dialogue);
   }
   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         print("player in");
         playerInRange = true;
         Debug.Log("Press E");
      }
   }

   private void OnTriggerExit(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         playerInRange = false;
      }
   }
}
