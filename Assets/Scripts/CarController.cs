using UnityEngine;
using System.Collections;

public class CarController : MonoBehaviour
{
    [SerializeField]
    float speed = 1;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float inputX = Input.GetAxisRaw("Horizontal");

        Vector2 movement = new Vector2(inputX * speed, 0);

        rb.linearVelocity = movement;
    }
}
