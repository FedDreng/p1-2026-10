using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    [SerializeField] Transform target;
    [SerializeField] public float speed = 3f;
    [SerializeField] public float stoppingDistance = 1.2f; //stopper player2, så den ik er oveni player1

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            //måler distance mellem player1 og player2
            float distance = Vector2.Distance(transform.position, target.position);

            //går kun mod player1, hvis distancen er større end stoppe-distancen
            if (distance > stoppingDistance)
            {
                //
                transform.position = Vector3.Lerp(transform.position, target.position, speed * Time.deltaTime);
            }
        }
    }
}
