using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarRecovery : MonoBehaviour
{
    [Header("Recovery Settings")]
    public float rolloverAngle = 105f;
    public float rolloverWaitTime = 1.5f;
    public float recoveryDuration = 1.2f;

    [Header("References")]
    public Behaviour carController;

    private Rigidbody rb;

    private float rolloverTimer = 0f;
    private float recoveryTimer = 0f;

    private bool recovering = false;

    private Quaternion startRotation;
    private Quaternion targetRotation;

    private Vector3 savedVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (carController == null)
        {
            carController = GetComponent("CarController") as Behaviour;
        }
    }

    void FixedUpdate()
    {
        if (recovering)
        {
            RecoverVehicle();
            return;
        }

        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle >= rolloverAngle)
        {
            rolloverTimer += Time.fixedDeltaTime;

            if (rolloverTimer >= rolloverWaitTime)
            {
                StartRecovery();
            }
        }
        else
        {
            rolloverTimer = 0f;
        }
    }

    void StartRecovery()
    {
        recovering = true;
        recoveryTimer = 0f;

        // 現在の進行方向を水平面に投影
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        );

        if (forward.sqrMagnitude < 0.01f)
        {
            forward = Vector3.ProjectOnPlane(
                transform.right,
                Vector3.up
            );
        }

        // 起き上がった後の姿勢
        targetRotation = Quaternion.LookRotation(
            forward.normalized,
            Vector3.up
        );

        startRotation = rb.rotation;

        savedVelocity = rb.linearVelocity;

        // 車両制御を一時停止
        if (carController != null)
        {
            carController.enabled = false;
        }

        rb.angularVelocity = Vector3.zero;
    }

    void RecoverVehicle()
    {
        recoveryTimer += Time.fixedDeltaTime;

        float t = Mathf.Clamp01(
            recoveryTimer / recoveryDuration
        );

        // 滑らかな補間
        float smoothT = Mathf.SmoothStep(0f, 1f, t);

        Quaternion newRotation = Quaternion.Slerp(
            startRotation,
            targetRotation,
            smoothT
        );

        rb.MoveRotation(newRotation);

        // 復帰中の余計な回転を抑制
        rb.angularVelocity = Vector3.zero;

        if (t >= 1f)
        {
            FinishRecovery();
        }
    }

    void FinishRecovery()
    {
        recovering = false;
        rolloverTimer = 0f;

        rb.angularVelocity = Vector3.zero;

        // 水平方向の速度を維持
        rb.linearVelocity = new Vector3(
            savedVelocity.x,
            0f,
            savedVelocity.z
        );

        // 車両制御を再開
        if (carController != null)
        {
            carController.enabled = true;
        }
    }
}