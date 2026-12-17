using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class bookCast : MonoBehaviour
{
    public float maxDistance = 100f;
    public GameObject forwardUI;
    [SerializeField] private UnityEvent transition;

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
                    transition.Invoke();
                }
            }
            else
            {
                forwardUI.SetActive(false);
            }
        }
    }
}