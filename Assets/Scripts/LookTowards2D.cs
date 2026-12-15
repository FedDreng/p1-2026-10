using UnityEngine;

public class LookTowards2D : MonoBehaviour
{
    public Transform target;            // leave empty to follow the mouse
    public Transform player;
    public float rotationOffset = 0f;   // adjust if the sprite doesn't face right by default
    public float turnSpeed = 0f;        // 0 = snap instantly, otherwise degrees per second

    void Update()
    {
        Vector3 targetPos;

        if (target != null)
            targetPos = target.position;
        else
            targetPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = targetPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + rotationOffset;
        Quaternion goal = Quaternion.Euler(0f, 0f, angle);

        if (turnSpeed <= 0f)
            transform.rotation = goal;
        else
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);

        transform.position = player.position;
    }
}
