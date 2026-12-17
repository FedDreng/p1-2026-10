using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitButton : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void Options()
    {
        optionsCanvas.SetActive(!optionsCanvas.activeSelf);
    }
    
    public void Exit()
    {
        print("such exit");
        Application.Quit();
    }
}
