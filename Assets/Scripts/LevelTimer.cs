
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 60f;

    [Header("UI")]
    public TMP_Text timerText;

    private float timeRemaining;
    private bool timerEnded = false;

    void Start()
    {
        timeRemaining = timeLimit;
        UpdateTimerUI();
    }

    void Update()
    {
        if (timerEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerEnded = true;

            UpdateTimerUI();

            RestartLevel();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
