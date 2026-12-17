using UnityEngine;
using UnityEngine.InputSystem;

public class optionsScript : MonoBehaviour
{
    private bool menuShown = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            menuShown = !menuShown;
        }

        if (menuShown)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            transform.GetChild(0).gameObject.SetActive(false);
        }

        
    }
}
