using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levelselected : MonoBehaviour
{
    [SerializeField] private Image background;
    private Sprite oldBackground;
    [SerializeField] private Sprite newBackground;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        oldBackground = background.sprite;
    }

    public void LoadLevel(int level)
    {
        StartCoroutine(LoadLevelDelayed(level));
    }

    private IEnumerator LoadLevelDelayed(int level)
    {
        yield return  new WaitForSeconds(3);
        SceneManager.LoadScene(level);
    }

    public void showBackgroundImage()
    {
        print("shiii");
        background.sprite = newBackground;
    }

    public void hideBackgroundImage()
    {
        background.sprite = oldBackground;
    }
    
    
}
