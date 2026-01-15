using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Linq;

public class EquipmentUIManager : MonoBehaviour
{
    public static EquipmentUIManager Instance;

    [Header("Main Panels")]
    public GameObject panelEquipment;

    [Header("Scroll Containers")]
    public Transform equipmentListContainer;
    public Transform heroListContainer;

    [Header("Detail Panels")]
    public GameObject equipmentDetailPanel;
    public GameObject heroDetailPanel;

    [Header("Equipment Detail UI")]
    public Image equipmentIcon;
    public TMP_Text equipmentName;
    public TMP_Text equipmentStats;
    public Button equipButton;

    [Header("Hero Detail UI")]
    public Image heroIcon;
    public TMP_Text heroName;
    public TMP_Text heroStats;
    public Image[] heroEquipSlots;
    public Button unequipButton;

    [Header("Prefabs")]
    public GameObject equipmentButtonPrefab;
    public GameObject heroButtonPrefab;

    private EquipmentInventoryItem selectedEquipmentItem; 
    private HeroRuntime selectedHero;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        panelEquipment.SetActive(false);
        equipmentDetailPanel.SetActive(false);
        heroDetailPanel.SetActive(false);

        equipButton.onClick.AddListener(OnEquipClicked);
        unequipButton.onClick.AddListener(OnUnequipAllClicked);
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (equipmentDetailPanel.activeSelf)
            {
                CloseEquipmentDetail();
                return;
            }

            if (heroDetailPanel.activeSelf)
            {
                CloseHeroDetail();
                return;
            }

            if (panelEquipment.activeSelf)
            {
                ClosePanel();
            }
        }
    }

    public void OpenPanel()
    {
        panelEquipment.SetActive(true);
        RefreshUI();
        equipmentDetailPanel.SetActive(false);
        heroDetailPanel.SetActive(false);
    }

    public void ClosePanel()
    {
        panelEquipment.SetActive(false);
        selectedEquipmentItem = null;
        selectedHero = null;
        equipmentDetailPanel.SetActive(false);
        heroDetailPanel.SetActive(false);
    }

    void RefreshUI()
    {
        foreach (Transform child in equipmentListContainer) Destroy(child.gameObject);
        foreach (Transform child in heroListContainer) Destroy(child.gameObject);

        foreach (var eqItem in InventoryManager.Instance.ownedEquipment)
        {
            var btn = Instantiate(equipmentButtonPrefab, equipmentListContainer);
            btn.GetComponent<EquipmentButton>().Setup(eqItem, this);
        }

        foreach (var hero in InventoryManager.Instance.ownedHeroes)
        {
            var btn = Instantiate(heroButtonPrefab, heroListContainer);
            btn.GetComponent<HeroButton>().Setup(hero, this);
        }
    }

    public void SelectEquipment(EquipmentInventoryItem eqItem)
    {
        selectedEquipmentItem = eqItem;

        equipmentDetailPanel.SetActive(true);
        equipmentIcon.sprite = eqItem.data.icon;
        equipmentName.text = $"{eqItem.data.equipmentName} (x{eqItem.quantity})";
        equipmentStats.text = $"ATK +{eqItem.data.attackBonus}\nHP +{eqItem.data.healthBonus}\nEXP +{eqItem.data.expBonus * 100}%";

        equipButton.interactable = (selectedHero != null && eqItem.quantity > 0);
    }

    public void SelectHero(HeroRuntime hero)
    {
        selectedHero = hero;

        heroDetailPanel.SetActive(true);
        heroIcon.sprite = hero.baseData.heroIcon;
        heroName.text = $"{hero.baseData.heroName} (Lv {hero.level})";
        heroStats.text = $"HP: {hero.GetTotalHealth()}\nATK: {hero.GetTotalAttack()}";

        for (int i = 0; i < heroEquipSlots.Length; i++)
        {
            if (i < hero.equippedItems.Count)
                heroEquipSlots[i].sprite = hero.equippedItems[i].icon;
            else
                heroEquipSlots[i].sprite = null;
        }

        equipButton.interactable = (selectedEquipmentItem != null && selectedEquipmentItem.quantity > 0);
    }

    void OnEquipClicked()
    {
        if (selectedHero == null || selectedEquipmentItem == null) return;

        if (selectedHero.equippedItems.Count < 3)
        {
            selectedHero.equippedItems.Add(selectedEquipmentItem.data);
            selectedEquipmentItem.quantity--;

            if (selectedEquipmentItem.quantity <= 0)
            {
                InventoryManager.Instance.ownedEquipment.Remove(selectedEquipmentItem);
                Debug.Log($"Item {selectedEquipmentItem.data.equipmentName} habis, detail panel ditutup.");
                CloseEquipmentDetail(); 
            }

            Debug.Log("Item equipped. Quantity updated.");
            RefreshUI();
            SelectHero(selectedHero); 
        }
        else
        {
            Debug.Log("Slot penuh!");
        }
    }


    void OnUnequipAllClicked()
    {
        if (selectedHero == null || selectedHero.equippedItems.Count == 0) return;

        foreach (var eq in selectedHero.equippedItems)
        {
            // Cari item di inventory
            var existingItem = InventoryManager.Instance.ownedEquipment.FirstOrDefault(x => x.data == eq);
            if (existingItem != null)
            {
                existingItem.quantity++;
            }
            else
            {
                InventoryManager.Instance.ownedEquipment.Add(new EquipmentInventoryItem(eq, 1));
            }
        }

        selectedHero.equippedItems.Clear();
        Debug.Log("Unequipped all and returned to inventory.");

        RefreshUI();
        SelectHero(selectedHero);
    }

    void CloseEquipmentDetail()
    {
        equipmentDetailPanel.SetActive(false);
        selectedEquipmentItem = null;
    }

    void CloseHeroDetail()
    {
        heroDetailPanel.SetActive(false);
        selectedHero = null;
    }
}
