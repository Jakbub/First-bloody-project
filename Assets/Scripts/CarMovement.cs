using UnityEngine;

public class CarMovement : MonoBehaviour
{

    [SerializeField]
    float fallspeed = 0.8f;

    void Start()
    {
         Destroy(this.gameObject, 20);
    }

    void Update()
    {
        Vector2 movement = Vector2.down * fallspeed;
        transform.Translate(movement * fallspeed * Time.deltaTime);
    }

        void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(this.gameObject);
    }
}
