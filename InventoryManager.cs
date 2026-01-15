using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Starter Heroes")]
    public List<HeroData> starterHeroes = new List<HeroData>();

    public List<EquipmentInventoryItem> ownedEquipment = new List<EquipmentInventoryItem>();
    public List<HeroRuntime> ownedHeroes = new List<HeroRuntime>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Tambahkan starter heroes ke runtime list
        foreach (var hero in starterHeroes)
        {
            AddHero(hero);
        }

        HeroUIManager.Instance.UpdateHeroUI();
    }

    public void AddEquipment(EquipmentData eq)
    {
        // Cari item di inventory
        EquipmentInventoryItem existingItem = ownedEquipment.Find(item => item.data == eq);

        if (existingItem != null)
        {
            // Kalau sudah ada, tambah jumlah
            existingItem.quantity++;
        }
        else
        {
            // Kalau belum ada, buat baru
            ownedEquipment.Add(new EquipmentInventoryItem(eq));
        }
    }

    public void AddHero(HeroData heroData)
    {
        // Cek kalau belum punya hero ini
        bool alreadyOwned = ownedHeroes.Exists(h => h.baseData == heroData);
        if (!alreadyOwned)
        {
            ownedHeroes.Add(new HeroRuntime(heroData));

            if (HeroUIManager.Instance != null)
            {
                HeroUIManager.Instance.UpdateHeroUI();
            }
        }
    }

    public void ResetAllData()
    {
        // Dipanggil kalau game restart (roguelike)
        ownedEquipment.Clear();
        ownedHeroes.Clear();

        // Tambahkan starter hero lagi
        foreach (var hero in starterHeroes)
        {
            AddHero(hero);
        }
    }
}
