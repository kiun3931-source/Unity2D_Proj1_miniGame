using UnityEngine;
using UnityEngine.UI;

public class SkillSlotUI : MonoBehaviour
{
    public enum SkillType { Attack, Parry, Ultimate }

    [SerializeField] private SkillType skillType;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private Image cooldownOverlay;

    private void Update()
    {
        float fill = 0f;

        switch (skillType)
        {
            case SkillType.Attack:
                fill = GetCooldownRatio(playerAttack.CooldownRemaining, playerAttack.CooldownTotal);
                break;

            case SkillType.Parry:
                fill = GetCooldownRatio(playerCombat.ParryCooldownRemaining, playerCombat.ParryCooldownTotal);
                break;

            case SkillType.Ultimate:
                // 스택이 쌓일수록 막이 내려가고, 3스택이면 사라짐
                fill = 1f - (float)playerCombat.Stack / playerCombat.UltimateNeedStack;
                break;
        }

        cooldownOverlay.fillAmount = fill;
    }

    private float GetCooldownRatio(float remaining, float total)
    {
        if (remaining <= 0f || total <= 0f) return 0f;
        return remaining / total;
    }
}