using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 8f;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        if (inputX < 0)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        } else if (inputX > 0)
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        } else if (inputY > 0)
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        } else if (inputY < 0)
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
    }
}
