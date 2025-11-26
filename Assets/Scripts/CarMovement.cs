using UnityEngine;

public class CarMovement : MonoBehaviour



{

    private bool isMoving = true;

    [SerializeField]
    float fallspeed = 0.8f;

    void Start()
    {
         Destroy(this.gameObject, 20);
    }

    void Update()
    {
        if (!isMoving) return;
        Vector2 movement = Vector2.down * fallspeed;
        transform.Translate(movement * fallspeed * Time.deltaTime);
    }

        void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(this.gameObject);
    }

        public void StopMoving()
    {
        isMoving = false;
    }

}
