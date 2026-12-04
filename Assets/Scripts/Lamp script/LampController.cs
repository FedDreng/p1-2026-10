using UnityEngine;

public class LampController : MonoBehaviour
{

    public static LampController instance;

    [Header("Komponenter & Billeder")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] lampSprites;

    private int currentLightLevel = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLampSprite();
    }

    //method kaldes hver gang du samler et lys op
    public void AddLight()
    {
        if (currentLightLevel < lampSprites.Length - 1)
        {
            currentLightLevel++;
            UpdateLampSprite();
        }
    }

    private void UpdateLampSprite()
    {
        if (spriteRenderer != null && lampSprites.Length > 0)
        {
            //skifter lamp sprite ud i sprite renderen 
            spriteRenderer.sprite = lampSprites[currentLightLevel];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
