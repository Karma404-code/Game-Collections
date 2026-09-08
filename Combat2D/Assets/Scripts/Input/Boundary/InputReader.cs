using UnityEngine;
using UnityEngine.Events;

public class InputReader : MonoBehaviour
{
    public float MoveInput {get; private set;}
    public bool JumpPressed {get; private set;}
    public bool BlockHeld {get; private set;}

    public UnityEvent OnPunch;
    public UnityEvent OnKick;
    public UnityEvent OnJump;

    void Update()
    {
        MoveInput = Input.GetAxisRaw("Horizontal");
        BlockHeld = Input.GetButton("Fire2");

        if (Input.GetButtonDown("Jump"))
        {
            JumpPressed = true;
            OnJump?.Invoke();
        }

        if (Input.GetButtonDown("Fire1"))
        {
            OnPunch?.Invoke();
        }

        if (Input.GetButtonDown("Fire3"))
        {
            OnKick?.Invoke();
        }
    }

    void LateUpdate()
    {
        JumpPressed = false;

    }
}
