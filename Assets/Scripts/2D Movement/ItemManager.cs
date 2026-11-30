using UnityEngine;
using TMPro;

public class ItemManager : MonoBehaviour
{

    public static ItemManager Instance;

    [SerializeField] private TMP_Text itemText;
    private int itemCount = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //kaldes hver gang player samler et item op
    public void CollectItem()
    {
        itemCount++; //adder 1 item til counteren
        UpdateUI(); //opdaterer UI text
    }

    private void UpdateUI()
    {
        if (itemText != null)
        {
            itemText.text = "Items: " + itemCount + " / 10";
        }
    }
}
