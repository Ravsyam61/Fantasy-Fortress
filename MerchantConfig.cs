using UnityEngine;

[CreateAssetMenu(fileName = "MerchantConfig", menuName = "Game/Merchant Config")]
public class MerchantConfig : ScriptableObject
{
    [Header("Tier Rate per Cycle (7 days)")]
    [Range(0, 1)] public float tier1Rate = 1f;
    [Range(0, 1)] public float tier2Rate = 0f;
    [Range(0, 1)] public float tier3Rate = 0f;
    [Range(0, 1)] public float tier4Rate = 0f;

    [Header("Item Count Settings")]
    public int itemsToShow = 10; // Total item di shop
    public int maxEquipment = 6; // Batas equipment
    public int maxHeroes = 4; // Batas hero
}
