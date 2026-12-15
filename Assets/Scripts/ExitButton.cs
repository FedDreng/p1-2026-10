using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitButton : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void Options()
    {
        print("such options");
    }
    
    public void Exit()
    {
        print("such exit");
        Application.Quit();
    }
}
