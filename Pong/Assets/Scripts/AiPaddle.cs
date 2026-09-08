using UnityEngine;

public class AiPaddle : Paddle
{
    [SerializeField]
    private Rigidbody2D ball;


    void FixedUpdate()
    {
    // Ball moving toward AI paddle (assuming AI is on right)
        if (ball.linearVelocityX > 0.0f)
        {
            // Compare POSITIONS, not velocity to position
            if (ball.position.y > _rigidbody.position.y)
            {
                _rigidbody.AddForce(Vector2.up * speed);
            }
            else if (ball.position.y < _rigidbody.position.y)
            {
                _rigidbody.AddForce(Vector2.down * speed);
            }
        }
        else
        {
            // Return to center when ball moving away
            if (_rigidbody.position.y > 0f)
                _rigidbody.AddForce(Vector2.down * speed);
            else if (_rigidbody.position.y < 0f)
                _rigidbody.AddForce(Vector2.up * speed);
        }
    }
}
