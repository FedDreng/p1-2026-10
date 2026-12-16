using UnityEngine;
using UnityEngine.Rendering;

public class globalVolumeScript : MonoBehaviour
{
    [SerializeField] Volume volume;
    [SerializeField] private float amount;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volume.weight = amount;
    }
}
