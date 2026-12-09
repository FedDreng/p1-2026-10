using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Dialogue
{
    public string[] sentences; // what is said
    public string[] speakers; // who say each sentence
    public string[] emotions;
    public bool eventOnEnd;
    public UnityEvent onEnd;
}
