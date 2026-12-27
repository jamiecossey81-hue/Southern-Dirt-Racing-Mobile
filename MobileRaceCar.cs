using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MobileRaceCar : MonoBehaviour
{
    public Rigidbody body;
    public WheelCollider[] wheels = new WheelCollider[4];
    [Header("Dirt setup")]
    public float maxMotorTorque = 620f;
    public float maxBrakeTorque = 1900f;
    public float maxSteerAngle = 28f;
    public float downforce = 32f;
    public float lateralDirtGrip = 0.82f;
    public float handbrakeGrip = 0.45f;
    private float touchSteer, touchThrottle, touchBrake;

    public void SetTouchSteer(float v) { touchSteer = v; }
    public void SetTouchThrottle(bool v) { touchThrottle = v ? 1f : 0f; }
    public void SetTouchBrake(bool v) { touchBrake = v ? 1f : 0f; }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow)) touchSteer = 0;
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow)) touchThrottle = 0;
        if (Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow)) touchBrake = 0;
    }

    private void FixedUpdate()
    {
        float steer = Mathf.Clamp(Input.GetAxis("Horizontal") + touchSteer, -1f, 1f);
        float throttle = Mathf.Clamp01(Mathf.Max(Input.GetAxis("Vertical"), touchThrottle));
        float brakeInput = Mathf.Clamp01(Mathf.Max(-Input.GetAxis("Vertical"), touchBrake));
        bool handbrake = Input.GetKey(KeyCode.Space);
        float speedKph = body.velocity.magnitude * 3.6f;
        float speedSteerLimit = Mathf.Lerp(1f, 0.48f, Mathf.InverseLerp(35f, 150f, speedKph));
        wheels[0].steerAngle = steer * maxSteerAngle * speedSteerLimit;
        wheels[1].steerAngle = steer * maxSteerAngle * speedSteerLimit;
        float torque = throttle * maxMotorTorque * Mathf.Clamp01(1.15f - speedKph / 190f);
        wheels[2].motorTorque = torque * 0.52f; wheels[3].motorTorque = torque * 0.48f;
        for (int i = 0; i < wheels.Length; i++) wheels[i].brakeTorque = brakeInput * maxBrakeTorque;
        var rearFriction = wheels[2].sidewaysFriction; rearFriction.stiffness = handbrake ? handbrakeGrip : lateralDirtGrip; wheels[2].sidewaysFriction = rearFriction; wheels[3].sidewaysFriction = rearFriction;
        body.AddForce(-transform.up * downforce * body.velocity.magnitude, ForceMode.Force);
        // Mild dirt-racing yaw response: assists rotation without overriding the rigidbody.
        if (speedKph > 12f && Mathf.Abs(steer) > 0.05f) body.AddTorque(Vector3.up * steer * body.velocity.magnitude * 7.5f, ForceMode.Force);
    }
}
