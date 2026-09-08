using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    [SerializeField] private FighterStateMachine fsm;
    [SerializeField] private HitDetector hitDetector;

    public void EndAttack() => fsm.OnAttackEnd();
    public void EndHurt() => fsm.OnHurtEnd();
    public void EnableHitBox() => hitDetector.EnableHitbox();
    public void DisableHitBox() => hitDetector.DisableHitbox();
    public void EndDeath() => fsm.OnDeathEnd();
}
