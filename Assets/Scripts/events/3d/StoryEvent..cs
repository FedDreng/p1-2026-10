using UnityEngine;
using UnityEngine.Events;

public class StoryEvent : MonoBehaviour
{
    public DialogueManager manager;
    public Dialogue dialogue;
    public UnityEvent onFinished;

    public bool automatic = false;
    public GameObject ePrompt;

    private bool playerInRange;
    private bool started;
    private bool completed;

    private void Start()
    {
        if (ePrompt != null)
            ePrompt.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
            PlayDialogue();

        if (started && !manager.dialoguePanel.activeSelf)
        {
            started = false;
            completed = true;
            onFinished.Invoke();
        }
    }

    public void PlayDialogue()
    {
        if (started || completed || manager.dialoguePanel.activeSelf)
            return;

        if (ePrompt != null)
            ePrompt.SetActive(false);

        manager.StartDialogue(dialogue);
        started = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || completed)
            return;

        playerInRange = true;

        if (automatic)
            PlayDialogue();
        else if (ePrompt != null && !started)
            ePrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (ePrompt != null)
            ePrompt.SetActive(false);
    }
}