
using UnityEngine;

public class NPC_movements3D: MonoBehaviour
{
    public Transform[] walkPoints;
    public float speed = 2f;

    private int currentPoint = 0;

    void Update()
    {
        if (currentPoint >= walkPoints.Length)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            walkPoints[currentPoint].position,
            speed * Time.deltaTime
        );

            if (Vector3.Distance(transform.position, walkPoints[currentPoint].position) < 0.1f)
        {
            currentPoint++;
        }
    }
}
