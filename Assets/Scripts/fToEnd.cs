using UnityEngine;
using UnityEngine.SceneManagement;

public class fToEnd : MonoBehaviour
{
    public int nextSceen;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            SceneManager.LoadScene(nextSceen);
        }
    }
}
