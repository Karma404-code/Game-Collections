using UnityEngine;

public class Paddle : MonoBehaviour
{
    protected Rigidbody2D _rigidbody;
    public float speed = 10.0f;

    public void ResetPosition()
    {
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.position = new Vector2(_rigidbody.position.x, 0f);
    }
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
}
