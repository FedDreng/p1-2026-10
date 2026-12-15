using UnityEngine;
using UnityEngine.UI;

public class crossScript : MonoBehaviour
{
    [SerializeField] private int levelDoorNum;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flags.Complete(1);
        flags.Complete(2);
        checkFlags();
    }

    void checkFlags()
    {
        if (flags.IsComplete(levelDoorNum - 1))
        {
            if (flags.IsComplete(levelDoorNum))
            {
                GetComponent<Image>().color = new Color(1, 1, 1, 0);
                return;
            }

            GetComponent<Image>().enabled = false;
        }
    }
}
