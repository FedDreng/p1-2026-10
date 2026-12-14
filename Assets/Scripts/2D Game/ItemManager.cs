using UnityEngine;
using TMPro;
using UnityEngine.Rendering.Universal; //bruges når man ændre lys i Light2D

public class ItemManager : MonoBehaviour
{

    public static ItemManager Instance;

    [SerializeField] private TMP_Text itemText;
    [SerializeField] private Light2D playerLampLight;

    [Header("Light Radius & Intensity")]
    [SerializeField] public float startRadius = 3.0f;
    [SerializeField] public float startIntensity = 0.5f;
    [SerializeField] public float radiusPerItem = 8.0f;
    [SerializeField] public float intensityPerItem = 0.4f;
    private int itemCount = 0;
    private int maxItems = 4;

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
        UpdateLight(); //gør så lampen starter ved den mindste start-størrelse, når du starter 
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
        UpdateLight(); //gør lampens lys større
    }

    private void UpdateUI()
    {
        if (itemText != null)
        {
            itemText.text = "Light: " + itemCount + " / " + maxItems;
        }
    }

    private void UpdateLight()
    {
        if (playerLampLight != null)
        {
            //calculates en ny radius of lysstyrke ud fra antal opsamlede lys
            playerLampLight.pointLightOuterRadius = startRadius + (itemCount + radiusPerItem);
            playerLampLight.intensity = startIntensity + (itemCount + intensityPerItem);
        }
    }
}
