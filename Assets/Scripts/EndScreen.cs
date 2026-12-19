using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    public static EndScreen Instance;
    public static bool IsOver;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private float showDelay = 1.5f;     // 죽는 모션을 보여주는 시간
    [SerializeField] private Color winColor = new Color(1f, 0.85f, 0f, 1f);
    [SerializeField] private Color loseColor = new Color(0.9f, 0.1f, 0.1f, 1f);
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        Instance = this;
        IsOver = false;
        panel.SetActive(false);
    }

    public void Show(bool win)
    {
        if (IsOver) return;
        IsOver = true;
        StartCoroutine(ShowRoutine(win));
    }

    private IEnumerator ShowRoutine(bool win)
    {
        yield return new WaitForSeconds(showDelay);

        titleText.text = win ? "CLEAR" : "GAME OVER";
        titleText.color = win ? winColor : loseColor;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}