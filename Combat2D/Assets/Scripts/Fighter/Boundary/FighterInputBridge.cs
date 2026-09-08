using UnityEngine;

public class FighterInputBridge : MonoBehaviour
{
    [SerializeField] private InputReader input;
    private FighterStateMachine fsm;

    void Awake()
    {
        fsm = GetComponent<FighterStateMachine>();
        input.OnPunch.AddListener(fsm.OnAttack);
        input.OnJump.AddListener(fsm.OnJump);
    }

    void Update()
    {
        // if (!GameManager.Instance.CanAct) return;
        fsm.SetMoveInput(input.MoveInput);
    }
}
