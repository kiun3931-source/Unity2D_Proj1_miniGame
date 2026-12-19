using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Color fullColor = new Color(0.86f, 0.12f, 0.12f, 1f);
    [SerializeField] private Color emptyColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    private void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].color = i < player.Hp ? fullColor : emptyColor;
        }
    }
}