using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{

    [Header("Scene Settings")]
    [SerializeField] public string SceneToLoad = "Classroom"; //which scene it changes to
    [SerializeField] public float delayBeforeSceneChange = 2f; //delay in seconds before scene change
    [SerializeField] public int levelCompleteNum;

    [Header("UI Fade")]
    [SerializeField] public CanvasGroup fadeCanvasGroup; //drag a UI canvas in here for screen fade

    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            flags.Complete(levelCompleteNum);
            StartCoroutine(WinRoutine());
        }
    }

    public void winFunc()
    {
        print("faggot");
        isTriggered = true;
        flags.Complete(levelCompleteNum);
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        Debug.Log("Win item collected. Loading scene change");

        //hides the item visually, so it looks collected
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite == null)
        {
            sprite.enabled = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }

        //fades to black over time - if a canvasgroup is assigned
        if (fadeCanvasGroup != null)
        {
            float timer = 0f;
            while (timer < delayBeforeSceneChange)
            {
                timer += Time.deltaTime;
                fadeCanvasGroup.alpha = timer / delayBeforeSceneChange;
                yield return null; //wait for next frame
            }
        }

        else
        {
            //simple delay if no canvas is assigned
            yield return new WaitForSeconds(delayBeforeSceneChange);
        }

        //load the chosen scene 
        SceneManager.LoadScene(SceneToLoad);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
