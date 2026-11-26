using System;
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
 private string[] speakers;
 private int lineNumber;

 private void Start()
 {
     sentences = new Queue<string>();
     dialoguePanel.SetActive(false);
 }

    public void StartDialogue(Dialogue dialogue)
    {
        dialoguePanel.SetActive(true);
        sentences.Clear();
        speakers = dialogue.speakers;
        lineNumber = 0;
        nameText.text = dialogue.speakers[0];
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
        if(lineNumber < speakers.Length)
            nameText.text = speakers[lineNumber]; // Show who is talking
        lineNumber++; // Moves on to the next speaker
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

    public void EndDialogue()
    {
        StopAllCoroutines();
        sentences.Clear();
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (dialoguePanel.activeSelf && Input.GetKeyDown(KeyCode.F))
        {
            NextSentence();
        }
    }
}
