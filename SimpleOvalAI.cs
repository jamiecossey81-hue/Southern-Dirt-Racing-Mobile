using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleOvalAI : MonoBehaviour
{
    private Rigidbody rb; private float angle;
    public float radiusX = 20f, radiusZ = 37f, speed = 19f;
    private Vector3 lastTarget;
    private void Awake() { rb = GetComponent<Rigidbody>(); rb.mass = 1250; }
    private void FixedUpdate()
    {
        angle += speed / Mathf.Max(radiusX, radiusZ) * Time.fixedDeltaTime;
        Vector3 target = new Vector3(Mathf.Sin(angle) * radiusX, 0.65f, Mathf.Cos(angle) * radiusZ);
        Vector3 delta = target - transform.position; delta.y = 0;
        if (delta.sqrMagnitude > 0.1f)
        {
            Quaternion desired = Quaternion.LookRotation(delta.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, desired, Time.fixedDeltaTime * 2.2f));
            rb.AddForce(transform.forward * 8500f, ForceMode.Force);
        }
        lastTarget = target;
    }
}
