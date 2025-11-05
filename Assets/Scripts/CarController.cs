using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class CarController : MonoBehaviour
{
    [SerializeField]
    float speed = 1;

    [SerializeField]
    GameObject boomPrefab;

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

    void OnTriggerEnter2D(Collider2D collision)
    {
        Instantiate(boomPrefab, transform.position, quaternion.identity);
        Destroy(this.gameObject);
    }
}
