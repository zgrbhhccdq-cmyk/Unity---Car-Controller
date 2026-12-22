using UnityEngine;
using UnityEngine.InputSystem;

public class CarReset : MonoBehaviour
{
    private Rigidbody rb;

    private readonly Vector3 resetPosition =
        new Vector3(-2.036842f, 1.615282e-05f, 5.344514f);

    private Quaternion resetRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        resetRotation = rb.rotation;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetCar();
        }
    }

    void ResetCar()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = resetPosition;
        rb.rotation = resetRotation;

        rb.Sleep();

        Physics.SyncTransforms();
    }
}