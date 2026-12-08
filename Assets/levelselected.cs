using System;
using UnityEngine;
using UnityEngine.UI;

public class levelselected : MonoBehaviour
{
    [SerializeField] private Image background;
    private Sprite oldBackground;
    [SerializeField] private Sprite newBackground;

    private void Start()
    {
        oldBackground = background.sprite;
    }

    public void LoadLevel(int level)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(level);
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
