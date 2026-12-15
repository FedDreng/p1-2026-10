using UnityEngine;
using UnityEngine.UI;

public class hasCompletedFirst : MonoBehaviour
{
    [SerializeField] private GameObject blocker;
    
    void Start()
    {
        if (flags.IsComplete(1))
        {
            GetComponent<Button>().enabled = false;
            blocker.SetActive(true);
        }
    }
}
