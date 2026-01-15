using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Linq;

public class MerchantUI : MonoBehaviour
{
    public static MerchantUI Instance;

    [Header("UI Elements")]
    public GameObject shopPanel;
    public Transform itemContainer;
    public GameObject shopItemPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseShop();
        }
    }

    public void OpenShop(int currentDay)
    {
        shopPanel.SetActive(true);

        foreach (Transform child in itemContainer)
        {
            Destroy(child.gameObject);
        }

        List<object> items = MerchantManager.Instance.GetMerchantItems(currentDay);

        foreach (var item in items)
        {
            GameObject obj = Instantiate(shopItemPrefab, itemContainer);
            ShopItemUI ui = obj.GetComponent<ShopItemUI>();

            if (item is EquipmentData eq)
            {
                ui.SetupEquipment(eq);
            }
            else if (item is HeroData hero)
            {
                ui.SetupHero(hero);
            }
        }
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }
}
