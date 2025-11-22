using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;  // скорость вперёд
    public float horizontalSpeed = 10f; // скорость влево/вправо

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");

        rb.velocity = new Vector3(
            move * horizontalSpeed,
            rb.velocity.y,
            forwardSpeed
        );
    }
}
