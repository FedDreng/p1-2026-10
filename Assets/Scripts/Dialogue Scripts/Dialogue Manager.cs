using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
 private Queue<string> sentences;
 public TextMeshProUGUI textBox;
 public TextMeshProUGUI nameText;
 private string[] speakers;
 private int lineNumber;
 private string[] emotions;

 [SerializeField] private GameObject[] characterPotraits;
 [SerializeField] private Sprite[] VivianSprites;
 [SerializeField] private Sprite[] MiloSprites;

 private bool doEventOnEnd = false;
 private UnityEvent eventOnEnd;
 
 private void Start()
 {
     sentences = new Queue<string>();
     dialoguePanel.SetActive(false);
     HideAllPortraits();
 }

    public void StartDialogue(Dialogue dialogue)
    {
        dialoguePanel.SetActive(true);
        sentences.Clear();
        speakers = dialogue.speakers;
        lineNumber = 0;
        nameText.text = dialogue.speakers[0];
        emotions = dialogue.emotions;
        doEventOnEnd = dialogue.eventOnEnd;
        eventOnEnd = dialogue.onEnd;
        
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        Displaysentence();
    }

    private void HideAllPortraits()
    {
        foreach (GameObject portrait in characterPotraits)
        {
            portrait.SetActive(false);
        }
    }

    public void DisplayPortrait(string name)
    {
        HideAllPortraits();

        if (name == "Vivian")
        {
            characterPotraits[0].SetActive(true);
        }
        else if (name == "Milo")
        {
            characterPotraits[1].SetActive(true);
        }
    }

    public void Displaysentence()
    {
        HideAllPortraits();

        if (sentences.Count == 0)
        {
            dialoguePanel.SetActive(false);
            if (doEventOnEnd == true)
            {
                eventOnEnd.Invoke();
            }
            Debug.Log("Dialogue Ended");
            return;
        }
        StopAllCoroutines();
        textBox.text = "";
        string sentence = sentences.Dequeue();
        if (lineNumber < speakers.Length)
        {
            nameText.text = speakers[lineNumber]; // Show who is talking

            //Terrible code, but displays emotions for characters :D
            if (emotions.Length > lineNumber)
            {
                if (emotions[lineNumber] != "" && emotions.Length > lineNumber)
                {
                    print("still has emotions left!");
                    DisplayEmotion(emotions[lineNumber]);
                }
                else
                {
                    DisplayEmotion("neutral");
                }
            }
            else
            {
                DisplayEmotion("neutral");
            }
            
            DisplayPortrait(speakers[lineNumber]); //Display portrait if there is one
        }
        lineNumber++; // Moves on to the next speaker
        StartCoroutine(DisplayCharacter(sentence));
    }
    public void NextSentence()
    {
        Displaysentence();
    }

    public void DisplayEmotion(string emotion)
    {
        if (speakers[lineNumber] == "Vivian")
        {
            if (emotion == "neutral")
            {
                characterPotraits[0].GetComponent<Image>().sprite = VivianSprites[0];
            }
            
            if (emotion == "surprised")
            {
                characterPotraits[0].GetComponent<Image>().sprite = VivianSprites[1];
            }

            if (emotion == "crying")
            {
                characterPotraits[0].GetComponent<Image>().sprite = VivianSprites[2];
            }
            
            if (emotion == "angry")
            {
                characterPotraits[0].GetComponent<Image>().sprite = VivianSprites[3];
            }
        }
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
        HideAllPortraits();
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
