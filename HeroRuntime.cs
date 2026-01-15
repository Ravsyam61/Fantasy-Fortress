using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class HeroRuntime
{
    public HeroData baseData;
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 50;

    public List<EquipmentData> equippedItems = new List<EquipmentData>();

    public HeroRuntime(HeroData data)
    {
        baseData = data;
    }

    public string HeroName => baseData.heroName;
    public Sprite HeroIcon => baseData.heroIcon;
    public HeroRole Role => baseData.role;

    public int GetTotalAttack()
    {
        int total = baseData.baseAttack + (level - 1) * 2;

        // Tambahkan equipment bonus
        foreach (var eq in equippedItems)
            total += eq.attackBonus;

        // Tambahkan bonus dari Research
        if (ResearchManager.Instance != null)
            total += ResearchManager.Instance.bonusAttack;

        return total;
    }

    public int GetTotalHealth()
    {
        int total = baseData.baseHealth + (level - 1) * 5;

        foreach (var eq in equippedItems)
            total += eq.healthBonus;

        // Tambahkan bonus dari Research
        if (ResearchManager.Instance != null)
            total += ResearchManager.Instance.bonusHealth;

        return total;
    }

    public void AddExp(int amount)
    {
        float expMultiplier = 1f;

        // Bonus dari equipment
        foreach (var eq in equippedItems)
            expMultiplier += eq.expBonus;

        // Bonus dari Research (dalam %)
        if (ResearchManager.Instance != null)
            expMultiplier += ResearchManager.Instance.bonusExpPercent / 100f;

        int finalExp = Mathf.RoundToInt(amount * expMultiplier);
        currentExp += finalExp;

        Debug.Log($"{HeroName} dapat {finalExp} EXP (bonus termasuk research)");

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;
        expToNextLevel += 25;

        Debug.Log($"{HeroName} naik ke Level {level}!");
    }
}
