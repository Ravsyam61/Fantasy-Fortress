using UnityEngine;
using UnityEngine.UI;

public class DeleteHeroUI : MonoBehaviour
{
    public static DeleteHeroUI Instance;

    public GameObject deleteButton; 
    private Unit selectedUnit;
    private bool canDelete = true; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        deleteButton.SetActive(false);
    }

    public void ShowDeleteButton(Unit unit)
    {
        if (!canDelete) return; 
        selectedUnit = unit;
        deleteButton.SetActive(true);
    }

    public void OnDeleteClicked()
    {
        if (selectedUnit != null)
        {
            selectedUnit.RemoveFromSlot();
            Destroy(selectedUnit.gameObject);
            PlayerArmyManager.Instance.CheckArmyStatus();
        }
        deleteButton.SetActive(false);
    }

    
    public void LockDelete()
    {
        canDelete = false;
        deleteButton.SetActive(false); 
    }

    public void UnlockDelete()
    {
        canDelete = true;
    }
}
