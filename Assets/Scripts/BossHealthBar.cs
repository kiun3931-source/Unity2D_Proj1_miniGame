using TMPro;
using UnityEngine;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private BossHealth boss;
    [SerializeField] private RectTransform fill;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private float smoothSpeed = 5f;

    private float displayRatio = 1f;

    private void Update()
    {
        float target = (float)boss.Hp / boss.MaxHp;

        displayRatio = Mathf.Lerp(displayRatio, target, smoothSpeed * Time.unscaledDeltaTime);

        fill.anchorMax = new Vector2(displayRatio, 1f);
        hpText.text = boss.Hp + "/" + boss.MaxHp;
    }
}
