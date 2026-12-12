using UnityEngine;

public class playAnimScript : MonoBehaviour
{
    [SerializeField] private Animator animator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void PlayAnimation()
    {
        //AIWJDOAIWJDOAJIWDOIAWJDOIAWJDOAIWJDJAOWDIDJ
        animator.SetTrigger("playFuckingAnim");
        
    }
}
