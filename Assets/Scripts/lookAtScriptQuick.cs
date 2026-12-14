using UnityEngine;

public class lookAtScriptQuick : MonoBehaviour
{
    public Transform target;
    public float turnSpeed = 5f;      // 0 = snap instantly
    public bool lockYAxis = false;    // true = only rotate left/right

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        if (lockYAxis) direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = turnSpeed <= 0f
            ? targetRotation
            : Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
}
