using UnityEngine;
using System.Collections.Generic;

public class MerchantManager : MonoBehaviour
{
    public static MerchantManager Instance;

    [Header("Merchant Config")]
    public MerchantConfig config;

    [Header("Equipment Pools by Tier")]
    public List<EquipmentData> tier1Equip;
    public List<EquipmentData> tier2Equip;
    public List<EquipmentData> tier3Equip;
    public List<EquipmentData> tier4Equip;

    [Header("Hero Pools by Tier")]
    public List<HeroData> tier1Heroes;
    public List<HeroData> tier2Heroes;
    public List<HeroData> tier3Heroes;
    public List<HeroData> tier4Heroes;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void AdjustTierRates(int day)
    {
        int cycle = day / 7;

        config.tier1Rate = Mathf.Clamp01(1f - (cycle * 0.2f));
        config.tier2Rate = Mathf.Clamp01(cycle * 0.15f);
        config.tier3Rate = Mathf.Clamp01(cycle * 0.1f);
        config.tier4Rate = Mathf.Clamp01(cycle * 0.05f);
    }

    public List<object> GetMerchantItems(int currentDay)
    {
        List<object> shopItems = new List<object>();

        for (int i = 0; i < config.itemsToShow; i++)
        {
            bool isEquipment = Random.value > 0.4f || shopItems.FindAll(x => x is HeroData).Count >= config.maxHeroes; // 60% Equipment
            if (isEquipment && shopItems.FindAll(x => x is EquipmentData).Count < config.maxEquipment)
            {
                shopItems.Add(GetRandomEquipment(currentDay));
            }
            else
            {
                shopItems.Add(GetRandomHero(currentDay));
            }
        }

        return shopItems;
    }

    private EquipmentData GetRandomEquipment(int day)
    {
        int tier = GetTierByRate();
        return GetEquipmentByTier(tier);
    }

    private HeroData GetRandomHero(int day)
    {
        int tier = GetTierByRate();
        return GetHeroByTier(tier);
    }

    private int GetTierByRate()
    {
        float roll = Random.value;
        if (roll < config.tier1Rate) return 1;
        else if (roll < config.tier1Rate + config.tier2Rate) return 2;
        else if (roll < config.tier1Rate + config.tier2Rate + config.tier3Rate) return 3;
        else return 4;
    }

    private EquipmentData GetEquipmentByTier(int tier)
    {
        switch (tier)
        {
            case 1: return tier1Equip[Random.Range(0, tier1Equip.Count)];
            case 2: return tier2Equip[Random.Range(0, tier2Equip.Count)];
            case 3: return tier3Equip[Random.Range(0, tier3Equip.Count)];
            case 4: return tier4Equip[Random.Range(0, tier4Equip.Count)];
        }
        return null;
    }

    private HeroData GetHeroByTier(int tier)
    {
        switch (tier)
        {
            case 1: return tier1Heroes[Random.Range(0, tier1Heroes.Count)];
            case 2: return tier2Heroes[Random.Range(0, tier2Heroes.Count)];
            case 3: return tier3Heroes[Random.Range(0, tier3Heroes.Count)];
            case 4: return tier4Heroes[Random.Range(0, tier4Heroes.Count)];
        }
        return null;
    }
}
