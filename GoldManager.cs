using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance;

    [Header("Gold Settings")]
    public int currentGold = 0;
    public int rewardPerDay = 4; // Gold bertambah 4 tiap hari

    [Header("UI")]
    public TMP_Text goldText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        UpdateUI();
    }

    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            UpdateUI();
            return true; // berhasil bayar
        }
        else
        {
            Debug.Log("Gold tidak cukup!");
            return false; // gagal bayar
        }
    }

    void UpdateUI()
    {
        if (goldText != null)
            goldText.text = $"Gold: {currentGold}";
    }

    // Panggil ini setiap hari selesai
    public void GiveDayReward(int day)
    {
        int reward = rewardPerDay * day; // 4 × hari
        AddGold(reward);
        Debug.Log($"Hari {day} selesai! Kamu dapat {reward} Gold (Total: {currentGold})");
    }
}
