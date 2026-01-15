using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    public Image icon;
    public TMP_Text itemName;
    public TMP_Text priceText;
    public Button buyButton;

    private EquipmentData equipment;
    private HeroData hero;

    public void SetupEquipment(EquipmentData eq)
    {
        equipment = eq;
        icon.sprite = eq.icon;
        itemName.text = eq.equipmentName;
        priceText.text = eq.price.ToString();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(BuyEquipment);
    }

    public void SetupHero(HeroData heroData)
    {
        hero = heroData;
        icon.sprite = hero.heroIcon;
        itemName.text = hero.heroName;
        priceText.text = hero.price.ToString();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(BuyHero);
    }

    void BuyEquipment()
    {
        if (GoldManager.Instance.SpendGold(equipment.price))
        {
            InventoryManager.Instance.AddEquipment(equipment);
            SetSoldOut();
        }
    }

    void BuyHero()
    {
        if (GoldManager.Instance.SpendGold(hero.price))
        {
            InventoryManager.Instance.AddHero(hero);
            SetSoldOut();
        }
    }

    void SetSoldOut()
    {
        buyButton.interactable = false;
        icon.color = Color.black;
    }
}
