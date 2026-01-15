using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public Button mainMenuButton;
    public string mainMenuSceneName = "MainMenu";

    public bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Start()
    {
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("⚠ GAME OVER! Semua hero mati!");

        //Stop wave & day
        if (DayManager.Instance != null)
            DayManager.Instance.ForceEndDay();

        if (WaveManager.Instance != null)
            WaveManager.Instance.ForceStopWave();

        if (ResearchManager.Instance != null)
            ResearchManager.Instance.ResetResearch();


        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f; 
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        InventoryManager.Instance.ResetAllData();
        PlayerArmyManager.Instance.ClearArmy();

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
