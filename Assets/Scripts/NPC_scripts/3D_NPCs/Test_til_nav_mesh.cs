
using UnityEngine;
using UnityEngine.AI;

public class Test_til_nav_mesh : MonoBehaviour
{
    public Transform groupPoint;
    public float speed = 2f;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        if (groupPoint != null)
        {
            agent.SetDestination(groupPoint.position);
        }
    }
}
