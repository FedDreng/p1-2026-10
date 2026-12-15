using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class lightAdjust : MonoBehaviour
{
    
    public static lightAdjust lightAdjustInstance;
    
    public float alphaCutoff = 0.2f;      // base value: rises over time, 0.91 = death
    public float drainPerSecond = 0.01f;
    public float addAmount = 0.3f;

    public float breathAmount = 0.07f;
    public float breathSpeed = 1f;

    [Header("Size")]
    public float startCutoff = 0.2f;      // at or below this → full size
    public float deathCutoff = 0.91f;     // at or above this → smallest size, then death
    public float maxScale = 3.4f;
    public float minScale = 2.2f;

    [Header("Death")]
    public float fadeDuration = 1.5f;     // seconds to shrink from 2.2 to 0

    private SpriteMask lightMask;
    private bool dying;

    void Start()
    {
        lightMask = GetComponent<SpriteMask>();
        
        if (lightAdjustInstance == null)
        {
            lightAdjustInstance = this;
        }
    }

    void Update()
    {
        if (dying) return;

        // light fades: cutoff rises 0.01 per second
        alphaCutoff = Mathf.Min(1f, alphaCutoff + drainPerSecond * Time.deltaTime);

        float offset = Mathf.Sin(Time.time * breathSpeed * Mathf.PI * 2f) * breathAmount;
        lightMask.alphaCutoff = Mathf.Clamp01(alphaCutoff + offset);

        // size: 0.2 → 3.4, 0.91 → 2.2 (anything in between is blended)
        float t = Mathf.InverseLerp(startCutoff, deathCutoff, alphaCutoff);
        float scale = Mathf.Lerp(maxScale, minScale, t);
        transform.localScale = new Vector3(scale, scale, 1f);

        // death
        if (alphaCutoff >= deathCutoff)
        {
            StartCoroutine(DeathFade());
        }
    }

    public void AddLight()
    {
        if (dying) return;
        alphaCutoff = Mathf.Max(startCutoff, alphaCutoff - addAmount);
    }

    IEnumerator DeathFade()
    {
        dying = true;

        float startScale = transform.localScale.x;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float s = Mathf.Lerp(startScale, 0f, t * t); 
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        transform.localScale = Vector3.zero;
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}