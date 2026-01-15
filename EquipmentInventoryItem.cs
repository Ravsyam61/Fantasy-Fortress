[System.Serializable]
public class EquipmentInventoryItem
{
    public EquipmentData data;
    public int quantity;

    public EquipmentInventoryItem(EquipmentData data, int quantity = 1)
    {
        this.data = data;
        this.quantity = quantity;
    }
}
