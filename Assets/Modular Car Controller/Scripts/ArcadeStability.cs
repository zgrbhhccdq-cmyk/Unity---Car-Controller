using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArcadeStability : MonoBehaviour
{
    [Header("Upright Assistance")]
    public float uprightStrength = 12f;
    public float uprightDamping = 5f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 車体の傾きを検出
        Vector3 tilt =
            Vector3.Cross(transform.up, Vector3.up);

        // ヨー回転を除いた角速度
        Vector3 angularVelocity =
            rb.angularVelocity -
            Vector3.Project(rb.angularVelocity, Vector3.up);

        // 姿勢を水平に戻す
        Vector3 torque =
            tilt * uprightStrength -
            angularVelocity * uprightDamping;

        rb.AddTorque(torque, ForceMode.Acceleration);
    }
}