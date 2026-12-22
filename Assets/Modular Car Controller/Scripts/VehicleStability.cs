using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleStability : MonoBehaviour
{
    [Header("Center of Mass")]
    public Vector3 centerOfMass = new Vector3(0f, -0.4f, 0f);

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMass;
    }
}