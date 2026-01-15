using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class EquipmentPanelManager : MonoBehaviour
{
    public static EquipmentPanelManager Instance;

    [Header("Main Panels")]
    public GameObject panelEquipment;
    public Button openPanelButton;

    [Header("Lists")]
    public Transform equipmentListContainer;
    public Transform heroListContainer;
    public GameObject equipmentItemPrefab;
    public GameObject heroItemPrefab;

    [Header("Equipment Detail")]
    public Image eqIcon;
    public TMP_Text eqName;
    public TMP_Text eqStats;
    public Button equipButton;

    [Header("Hero Detail")]
    public Image heroIcon;
    public TMP_Text heroName;
    public TMP_Text heroStats;
    public TMP_Text heroLevel;
    public Slider heroExpBar;
    public Transform heroSlotContainer; // 3 slot Image
    public Button unequipButton; 

    private EquipmentInventoryItem selectedEquipmentItem; 
    private HeroRuntime selectedHero;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        openPanelButton.onClick.AddListener(OpenPanel);
        panelEquipment.SetActive(false);
        RefreshUI();
    }

    void OpenPanel()
    {
        panelEquipment.SetActive(true);
        RefreshUI();
    }

    public void RefreshUI()
    {
        // Bersihkan list lama
        foreach (Transform child in equipmentListContainer) Destroy(child.gameObject);
        foreach (Transform child in heroListContainer) Destroy(child.gameObject);

        // ✅ Populate Equipment (pakai EquipmentInventoryItem)
        foreach (var eqItem in InventoryManager.Instance.ownedEquipment)
        {
            GameObject item = Instantiate(equipmentItemPrefab, equipmentListContainer);
            item.GetComponentInChildren<TMP_Text>().text = $"{eqItem.data.equipmentName} x{eqItem.quantity}";
            item.GetComponent<Image>().sprite = eqItem.data.icon;

            item.GetComponent<Button>().onClick.AddListener(() => ShowEquipmentDetail(eqItem));
        }

        // ✅ Populate Heroes
        foreach (var hero in InventoryManager.Instance.ownedHeroes)
        {
            GameObject item = Instantiate(heroItemPrefab, heroListContainer);
            item.GetComponentInChildren<TMP_Text>().text = hero.baseData.heroName;
            item.GetComponent<Image>().sprite = hero.baseData.heroIcon;

            item.GetComponent<Button>().onClick.AddListener(() => ShowHeroDetail(hero));
        }

        ClearEquipmentDetail();
        ClearHeroDetail();
    }

    void ShowEquipmentDetail(EquipmentInventoryItem eqItem)
    {
        selectedEquipmentItem = eqItem;
        eqIcon.sprite = eqItem.data.icon;
        eqName.text = $"{eqItem.data.equipmentName} (x{eqItem.quantity})";
        eqStats.text = $"ATK: +{eqItem.data.attackBonus}\nHP: +{eqItem.data.healthBonus}\nEXP Bonus: {eqItem.data.expBonus * 100}%";

        equipButton.interactable = selectedHero != null && eqItem.quantity > 0;
        equipButton.onClick.RemoveAllListeners();
        equipButton.onClick.AddListener(() => EquipToHero(eqItem));
    }

    void ShowHeroDetail(HeroRuntime hero)
    {
        selectedHero = hero;
        heroIcon.sprite = hero.baseData.heroIcon;
        heroName.text = hero.baseData.heroName;
        heroStats.text = $"HP: {hero.GetTotalHealth()}\nATK: {hero.GetTotalAttack()}";
        heroLevel.text = $"Level {hero.level}";
        heroExpBar.maxValue = hero.expToNextLevel;
        heroExpBar.value = hero.currentExp;

        // Update slot icons
        for (int i = 0; i < heroSlotContainer.childCount; i++)
        {
            var slot = heroSlotContainer.GetChild(i).GetComponent<Image>();
            if (i < hero.equippedItems.Count)
                slot.sprite = hero.equippedItems[i].icon;
            else
                slot.sprite = null; // Kosongkan jika belum ada equipment
        }

        if (selectedEquipmentItem != null)
            equipButton.interactable = selectedEquipmentItem.quantity > 0;

        // ✅ Setup tombol Unequip All
        unequipButton.onClick.RemoveAllListeners();
        unequipButton.onClick.AddListener(() => UnequipAll(hero));
    }

    void EquipToHero(EquipmentInventoryItem eqItem)
    {
        if (selectedHero == null || eqItem.quantity <= 0) return;

        if (selectedHero.equippedItems.Count < 3)
        {
            selectedHero.equippedItems.Add(eqItem.data);
            eqItem.quantity--; 
            if (eqItem.quantity <= 0)
                InventoryManager.Instance.ownedEquipment.Remove(eqItem);

            Debug.Log($"{eqItem.data.equipmentName} equipped to {selectedHero.baseData.heroName}");
        }
        else
        {
            Debug.Log("Slot full!");
        }

        RefreshUI(); 
        ShowHeroDetail(selectedHero); 
    }

    void UnequipAll(HeroRuntime hero)
    {
        foreach (var eq in hero.equippedItems)
        {
            InventoryManager.Instance.AddEquipment(eq); 
        }
        hero.equippedItems.Clear();
        RefreshUI();
        ShowHeroDetail(hero);
    }

    void ClearEquipmentDetail()
    {
        eqIcon.sprite = null;
        eqName.text = "";
        eqStats.text = "";
        equipButton.interactable = false;
    }

    void ClearHeroDetail()
    {
        heroIcon.sprite = null;
        heroName.text = "";
        heroStats.text = "";
        heroLevel.text = "";
        heroExpBar.value = 0;

        for (int i = 0; i < heroSlotContainer.childCount; i++)
        {
            heroSlotContainer.GetChild(i).GetComponent<Image>().sprite = null;
        }
    }
}
