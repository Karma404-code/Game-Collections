using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private FighterStateMachine target;
    [SerializeField] private Image healthFill;

    void LateUpdate()
    {
        healthFill.fillAmount = target.data.currentHealth / target.data.maxHealth;
    }
}
