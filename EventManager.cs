using UnityEngine;
using System.Collections.Generic;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    [Header("Reward Pools")]
    public EquipmentData[] equipmentPool; // Semua Equipment
    public HeroData[] heroPool;           // Semua Hero

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CheckEvent(int day)
    {
        if (day % 5 == 0)
        {
            Debug.Log($"Event Hari ke-{day}: Pilih hadiah!");
            ShowRandomRewardChoices(); // ✅ Ganti ke versi baru
        }

        if (day % 7 == 0)
        {
            Debug.Log("Merchant datang! Bisa beli item spesial.");
            MerchantButtonUI.Instance.ShowButton();
        }

        if (day % 10 == 0)
            Debug.Log("⚠ Mini Boss Muncul!");

        if (day % 15 == 0)
            Debug.Log("Special Shop! Bisa rekrut unit Tier Tinggi.");

        if (day == 100)
            Debug.Log("inal Boss: Raja Iblis!");
    }

    void ShowRandomRewardChoices()
    {
        List<object> rewards = new List<object>();

        for (int i = 0; i < 3; i++) // Tiga pilihan hadiah
        {
            int roll = Random.Range(0, 3); // 0 = Equipment, 1 = Gold, 2 = Hero

            if (roll == 0 && equipmentPool.Length > 0)
            {
                rewards.Add(equipmentPool[Random.Range(0, equipmentPool.Length)]);
            }
            else if (roll == 1)
            {
                int goldAmount = Random.Range(10, 51); // 10 - 50 gold
                rewards.Add(goldAmount);
            }
            else if (roll == 2 && heroPool.Length > 0)
            {
                rewards.Add(heroPool[Random.Range(0, heroPool.Length)]);
            }
        }

        // Panggil EventUIManager untuk menampilkan pilihan hadiah
        EventUIManager.Instance.ShowEventChoices(rewards);
    }
}
