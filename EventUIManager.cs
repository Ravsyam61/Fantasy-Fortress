using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class EventUIManager : MonoBehaviour
{
    public static EventUIManager Instance;

    [Header("Event Panel UI")]
    public GameObject eventPanel;
    public TMP_Text eventTitleText;

    [Header("Reward Slots")]
    public GameObject rewardSlotPrefab; // Prefab untuk tiap reward
    public Transform rewardContainer;   // Tempat spawn slot (pakai Horizontal Layout Group / Grid Layout)

    private List<GameObject> activeSlots = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        eventPanel.SetActive(false);
    }

    /// <summary>
    /// Menampilkan popup dengan 3 pilihan reward
    /// </summary>
    public void ShowEventChoices(List<object> rewards)
    {
        ClearOldSlots();

        eventPanel.SetActive(true);
        Time.timeScale = 0;

        eventTitleText.text = "Pilih Hadiah!";

        foreach (var reward in rewards)
        {
            GameObject slot = Instantiate(rewardSlotPrefab, rewardContainer);
            activeSlots.Add(slot);

            Image icon = slot.transform.Find("Icon").GetComponent<Image>();
            TMP_Text nameText = slot.transform.Find("Name").GetComponent<TMP_Text>();
            TMP_Text statText = slot.transform.Find("Stat").GetComponent<TMP_Text>();
            Button selectButton = slot.transform.Find("SelectButton").GetComponent<Button>();

            if (reward is EquipmentData eq)
            {
                icon.sprite = eq.icon;
                nameText.text = eq.equipmentName;
                statText.text = $"ATK +{eq.attackBonus}\nHP +{eq.healthBonus}\nEXP +{eq.expBonus * 100}%";

                selectButton.onClick.AddListener(() =>
                {
                    InventoryManager.Instance.AddEquipment(eq);
                    ClosePanel();
                });
            }
            else if (reward is HeroData hero)
            {
                icon.sprite = hero.heroIcon;
                nameText.text = hero.heroName;
                statText.text = $"HP: {hero.baseHealth}\nATK: {hero.baseAttack}\nRole: {hero.role}";

                selectButton.onClick.AddListener(() =>
                {
                    InventoryManager.Instance.AddHero(hero);
                    ClosePanel();
                });
            }
            else if (reward is int goldAmount)
            {
                // Pakai icon gold khusus (drag ke prefab)
                icon.sprite = Resources.Load<Sprite>("UI/GoldIcon"); 
                nameText.text = $"{goldAmount} Gold";
                statText.text = "";

                selectButton.onClick.AddListener(() =>
                {
                    GoldManager.Instance.AddGold(goldAmount);
                    ClosePanel();
                });
            }
        }
    }

    void ClearOldSlots()
    {
        foreach (var slot in activeSlots)
            Destroy(slot);
        activeSlots.Clear();
    }

    public void ClosePanel()
    {
        eventPanel.SetActive(false);
        ClearOldSlots();
        Time.timeScale = 1; // ✅ Resume game
    }
}
