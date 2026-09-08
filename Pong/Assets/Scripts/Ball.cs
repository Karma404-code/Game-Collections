
using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    public float speed = 200f;

    void Awake()
    {
        this._rigidbody = GetComponent<Rigidbody2D>();
    }

    public void ResetPosition()
    {
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.position = Vector2.zero;
    }

    void Start()
    {
        AddStartingForce();
    }

    public void AddStartingForce()
    {
        float x = Random.value < 0.5f? 1f: -1f;
        float y = Random.value < 0.5f? Random.Range(-1f, 0.5f):
                                        Random.Range(0.5f, 1f);

        Vector2 direction = new Vector2(x,y);
        this._rigidbody.AddForce(direction * speed);
    }

    public void AddForce(Vector2 force)
    {
         this._rigidbody.AddForce(force * speed);
    }
}
