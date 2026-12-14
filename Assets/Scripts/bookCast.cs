using UnityEngine;
using UnityEngine.SceneManagement;

public class bookCast : MonoBehaviour
{
    public float maxDistance = 100f;
    public GameObject forwardUI;
    [SerializeField] private int sceneChange;

    void Update()
    {
        CheckForColliders();
    }

    void CheckForColliders()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if (hit.collider.name == "Sketchbook")
            {
                print(hit.collider.name);
                forwardUI.SetActive(true);
                if (Input.GetKeyDown(KeyCode.F))
                {
                    SceneManager.LoadScene(sceneChange);
                }
            }
            else
            {
                forwardUI.SetActive(false);
            }
        }
    }
}