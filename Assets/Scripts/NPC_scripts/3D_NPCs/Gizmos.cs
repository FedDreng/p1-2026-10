
using UnityEngine;

public class GroupArea : MonoBehaviour
{
    public float radius = 2f;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
