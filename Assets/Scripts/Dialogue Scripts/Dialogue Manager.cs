using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
 private Queue<string> sentences;
 public TextMeshProUGUI textBox;
 public TextMeshProUGUI nameText;

 private void Start()
 {
     sentences = new Queue<string>();
 }

    public void StartDialogue(Dialogue dialogue)
    {
        dialoguePanel.SetActive(true);
        sentences.Clear();
        nameText.text = dialogue.npcName;
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        Displaysentence();
    }

    public void Displaysentence()
    {
        if (sentences.Count == 0)
        {
            dialoguePanel.SetActive(false);
            Debug.Log("Dialogue Ended");
            return;
        }
        StopAllCoroutines();
        textBox.text = "";
        string sentence = sentences.Dequeue();
        StartCoroutine(DisplayCharacter(sentence));
    }
    public void NextSentence()
    {
        Displaysentence();
    }

    IEnumerator DisplayCharacter(string sentence)
    {
        textBox.text = "";
        foreach (char character in sentence)
        {
            textBox.text += character;
            yield return new WaitForSeconds (0.03f);
        }
    }
}
