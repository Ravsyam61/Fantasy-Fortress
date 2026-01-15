using UnityEngine;

[CreateAssetMenu(fileName = "NewEquipment", menuName = "Game/Equipment")]
public class EquipmentData : ScriptableObject
{
    public string equipmentName;
    public Sprite icon;

    public EquipmentType type;   // Sword / Armor / Necklace
    public int tier;             // T1, T2, T3

    [Header("Stats Bonus")]
    public int attackBonus;
    public int healthBonus;
    public float expBonus; // pakai persen (contoh: 0.2 = 20%)

    [Header("Shop Settings")]
    public int price; 
}

public enum EquipmentType
{
    Sword,
    Armor,
    Necklace
}
