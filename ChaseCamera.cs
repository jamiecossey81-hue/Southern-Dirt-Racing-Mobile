using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 6.2f, -10.5f);
    public float followSharpness = 5f;
    private void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSharpness);
        Quaternion look = Quaternion.LookRotation((target.position + Vector3.up * 1.0f - transform.position).normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 6f);
    }
}
