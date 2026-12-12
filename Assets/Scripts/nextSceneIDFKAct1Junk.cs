using UnityEngine;
using UnityEngine.SceneManagement;

public class nextSceneIDFKAct1Junk : MonoBehaviour
{
    [SerializeField] private int sceneNum;

    public void nextScene()
    {
        SceneManager.LoadScene(sceneNum);
    }
}
