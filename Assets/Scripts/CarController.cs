using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class CarController : MonoBehaviour
{
    [SerializeField]
    public float speed = 1;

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

        ScrollingBackground bg = FindObjectOfType<ScrollingBackground>();
        if (bg != null)
            bg.StopScrolling();

        CarMovement cr = FindObjectOfType<CarMovement>();
        if (cr != null)
            cr.StopMoving();

        Destroy(this.gameObject);
    }
    
}
