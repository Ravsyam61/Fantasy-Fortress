using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentButton : MonoBehaviour
{
    public Image icon;
    public TMP_Text quantityText;

    private EquipmentInventoryItem equipmentItem;
    private EquipmentUIManager manager;

    public void Setup(EquipmentInventoryItem eqItem, EquipmentUIManager uiManager)
    {
        equipmentItem = eqItem;
        manager = uiManager;

        icon.sprite = eqItem.data.icon;
        quantityText.text = $"x{eqItem.quantity}";

        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(() => manager.SelectEquipment(equipmentItem));
    }
}
