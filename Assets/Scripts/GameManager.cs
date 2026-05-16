using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("=== Lives ===")]
    public int totalLives = 3;
    private int currentLives;

    [Header("=== UI ===")]
    public TextMeshProUGUI livesText;
    public GameObject startScreen;
    public GameObject gameOverScreen;

    private bool gameStarted = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentLives = totalLives;
        UpdateLivesUI();
        startScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        startScreen.SetActive(false);
        gameOverScreen.SetActive(false);
        gameStarted = true;
        Time.timeScale = 1f;
        Debug.Log("[GameManager] Game Started!");
    }

    public void LoseLife()
    {
        if (!gameStarted) return;
        currentLives--;
        UpdateLivesUI();
        Debug.Log($"[GameManager] Lives left: {currentLives}");
        if (currentLives <= 0)
            GameOver();
        else
            StartCoroutine(RespawnDelay());
    }

    IEnumerator RespawnDelay()
    {
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void GameOver()
    {
        Debug.Log("[GameManager] GAME OVER!");
        Time.timeScale = 0f;
        gameOverScreen.SetActive(true);
    }

    public void RestartGame()
    {
        currentLives = totalLives;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + currentLives;
    }
}