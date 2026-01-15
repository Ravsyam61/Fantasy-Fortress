using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class WaveRange
{
    public int startDay;
    public int endDay;
    public int waves;
}

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    [Header("UI Elements")]
    public TMP_Text dayText;
    public TMP_Text waveText;
    public Button startDayButton;

    [Header("Day Settings")]
    public int currentDay = 1;
    public int currentWave = 0;
    public int totalWaves = 2;

    [Header("Wave Config")]
    public WaveRange[] waveRanges;

    private bool dayActive = false;

    [Header("Warning UI")]
    public TMP_Text warningText;
    public float warningDuration = 2f; // durasi tampil

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
        startDayButton.onClick.AddListener(StartDay);
    }

    void UpdateUI()
    {
        dayText.text = "Day: " + currentDay;
        waveText.text = "Wave: " + currentWave + "/" + totalWaves;
    }

    public void StartDay()
    {
        if (!dayActive && !GameManager.Instance.isGameOver)
        {
            if (PlayerArmyManager.Instance.GetDeployedHeroCount() == 0)
            {
                Debug.LogWarning("⚠ Tidak bisa mulai hari, belum ada Hero di slot!");
                ShowWarning("Deploy heroes first!");
                return;
            }

            dayActive = true;
            currentWave = 0;

            PlayerArmyManager.Instance.LockDeploy();
            DeleteHeroUI.Instance.LockDelete(); 
            startDayButton.interactable = false;

            SetWaveCount();
            StartNextWave();
        }
    }

    void SetWaveCount()
    {
        foreach (var range in waveRanges)
        {
            if (currentDay >= range.startDay && currentDay <= range.endDay)
            {
                totalWaves = range.waves;
                return;
            }
        }
        totalWaves = 2;
    }

    public void StartNextWave()
    {
        if (currentWave < totalWaves)
        {
            currentWave++;
            UpdateUI();
            WaveManager.Instance.StartWave(currentWave);
        }
        else
        {
            EndDay();
        }
    }

    void EndDay()
    {
        dayActive = false;

        GoldManager.Instance.GiveDayReward(currentDay);

        foreach (var hero in InventoryManager.Instance.ownedHeroes)
        {
            hero.AddExp(25);
        }

        currentDay++;

        PlayerArmyManager.Instance.UnlockDeploy();
        DeleteHeroUI.Instance.UnlockDelete(); 
        startDayButton.interactable = true;

        EventManager.Instance.CheckEvent(currentDay);
        PlayerArmyManager.Instance.RemoveAllDeployedHeroes();
        UpdateUI();
    }

    public void ForceEndDay()
    {
        dayActive = false;
        startDayButton.interactable = false;
        Debug.Log("Hari dihentikan paksa karena Game Over.");
    }

    void ShowWarning(string message)
    {
        if (warningText != null)
        {
            warningText.text = message;
            warningText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideWarning)); 
            Invoke(nameof(HideWarning), warningDuration);
        }
    }

    void HideWarning()
    {
        if (warningText != null)
        {
            warningText.text = "";
            warningText.gameObject.SetActive(false);
        }
    }

}
