using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ResearchManager : MonoBehaviour
{
    public static ResearchManager Instance;

    [Header("UI Panel")]
    public GameObject researchPanel;

    [Header("Research Buttons & Info")]
    public Button attackUnlockButton;
    public Button attackUpgradeButton;
    public TMP_Text attackInfoText;

    public Button healthUnlockButton;
    public Button healthUpgradeButton;
    public TMP_Text healthInfoText;

    public Button expUnlockButton;
    public Button expUpgradeButton;
    public TMP_Text expInfoText;

    [Header("Research Data")]
    public ResearchData attackResearch;
    public ResearchData healthResearch;
    public ResearchData expResearch;

    [Header("Global Bonus")]
    public int bonusAttack = 0;
    public int bonusHealth = 0;
    public float bonusExpPercent = 0f;

   private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        attackUnlockButton.onClick.AddListener(() => UnlockResearch(attackResearch));
        attackUpgradeButton.onClick.AddListener(() => UpgradeResearch(attackResearch));

        healthUnlockButton.onClick.AddListener(() => UnlockResearch(healthResearch));
        healthUpgradeButton.onClick.AddListener(() => UpgradeResearch(healthResearch));

        expUnlockButton.onClick.AddListener(() => UnlockResearch(expResearch));
        expUpgradeButton.onClick.AddListener(() => UpgradeResearch(expResearch));

        UpdateUI();
    }

    public void ToggleResearchPanel()
    {
        researchPanel.SetActive(!researchPanel.activeSelf);
        UpdateUI();
    }

    void Update()
    {
        // Jika panel aktif dan ESC ditekan
        if (researchPanel.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseResearchPanel();
        }
    }

    public void UnlockResearch(ResearchData research)
    {
        Debug.Log($"Coba unlock: {research.name}, Gold: {GoldManager.Instance.currentGold}");

        if (!research.unlocked && GoldManager.Instance.SpendGold(research.unlockCost))
        {
            Debug.Log($"Unlock berhasil: {research.name}");
            research.unlocked = true;
            research.currentLevel = 1;

            ApplyResearchEffect(research);
            UpdateUI();
        }
    }

    public void UpgradeResearch(ResearchData research)
    {
        if (research.unlocked && research.currentLevel < research.maxLevel)
        {
            int cost = research.baseUpgradeCost + ((research.currentLevel - 1) * research.costIncrement);
            if (GoldManager.Instance.SpendGold(cost))
            {
                research.currentLevel++;
                ApplyResearchEffect(research);
                UpdateUI();
            }
        }
    }

    void ApplyResearchEffect(ResearchData research)
    {
        if (research == attackResearch)
        {
            bonusAttack = (research.currentLevel) * research.statIncrement;
        }
        else if (research == healthResearch)
        {
            bonusHealth = (research.currentLevel) * research.statIncrement;
        }
        else if (research == expResearch)
        {
            bonusExpPercent = (research.currentLevel) * research.statIncrement;
        }
    }

    void UpdateUI()
    {
        // Attack UI
        if (!attackResearch.unlocked)
        {
            attackInfoText.text = $"Unlock Attack (+2 ATK)\nCost: {attackResearch.unlockCost}";
            attackUnlockButton.gameObject.SetActive(true);
            attackUpgradeButton.gameObject.SetActive(false);
        }
        else
        {
            int nextCost = attackResearch.baseUpgradeCost + ((attackResearch.currentLevel - 1) * attackResearch.costIncrement);
            attackInfoText.text = $"Attack Level {attackResearch.currentLevel}/{attackResearch.maxLevel}\nNext Cost: {nextCost}";
            attackUnlockButton.gameObject.SetActive(false);
            attackUpgradeButton.gameObject.SetActive(true);
        }

        // Health UI
        if (!healthResearch.unlocked)
        {
            healthInfoText.text = $"Unlock Health (+5 HP)\nCost: {healthResearch.unlockCost}";
            healthUnlockButton.gameObject.SetActive(true);
            healthUpgradeButton.gameObject.SetActive(false);
        }
        else
        {
            int nextCost = healthResearch.baseUpgradeCost + ((healthResearch.currentLevel - 1) * healthResearch.costIncrement);
            healthInfoText.text = $"Health Level {healthResearch.currentLevel}/{healthResearch.maxLevel}\nNext Cost: {nextCost}";
            healthUnlockButton.gameObject.SetActive(false);
            healthUpgradeButton.gameObject.SetActive(true);
        }

        // EXP UI
        if (!expResearch.unlocked)
        {
            expInfoText.text = $"Unlock EXP (+1%)\nCost: {expResearch.unlockCost}";
            expUnlockButton.gameObject.SetActive(true);
            expUpgradeButton.gameObject.SetActive(false);
        }
        else
        {
            int nextCost = expResearch.baseUpgradeCost + ((expResearch.currentLevel - 1) * expResearch.costIncrement);
            expInfoText.text = $"EXP Level {expResearch.currentLevel}/{expResearch.maxLevel}\nNext Cost: {nextCost}";
            expUnlockButton.gameObject.SetActive(false);
            expUpgradeButton.gameObject.SetActive(true);
        }
    }

    public void ResetResearch()
    {
        // Reset data setiap research
        attackResearch.unlocked = false;
        attackResearch.currentLevel = 0;

        healthResearch.unlocked = false;
        healthResearch.currentLevel = 0;

        expResearch.unlocked = false;
        expResearch.currentLevel = 0;

        // Reset bonus
        bonusAttack = 0;
        bonusHealth = 0;
        bonusExpPercent = 0f;

        // Update UI setelah reset
        UpdateUI();

        Debug.Log("[ResearchManager] Semua research direset (Game Over)");
    }

    public void CloseResearchPanel()
    {
        researchPanel.SetActive(false);
    }
}

[System.Serializable]
public class ResearchData
{
    public string name;
    public bool unlocked;
    public int currentLevel;
    public int maxLevel = 10;
    public int unlockCost;
    public int baseUpgradeCost;
    public int costIncrement;
    public int statIncrement; // Attack/Health = jumlah, EXP = persen
}
