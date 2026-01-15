using UnityEngine;
using UnityEngine.UI;

public class HeroUIManager : MonoBehaviour
{
    public static HeroUIManager Instance;

    public GameObject deployGrid;

    [Header("UI Settings")]
    public Transform heroUIContainer;        // Panel untuk icon hero
    public GameObject heroUIIconPrefab;      // Prefab icon hero (harus ada Image + HeroDragHandler + CanvasGroup)

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UpdateHeroUI()
    {
        // Hapus semua icon lama
        foreach (Transform child in heroUIContainer)
        {
            Destroy(child.gameObject);
        }

        // Buat icon dari runtime hero
        foreach (HeroRuntime hero in InventoryManager.Instance.ownedHeroes)
        {
            GameObject icon = Instantiate(heroUIIconPrefab, heroUIContainer);
            icon.GetComponent<Image>().sprite = hero.baseData.heroIcon;

            HeroDragHandler dragScript = icon.GetComponent<HeroDragHandler>();
            dragScript.heroData = hero; 
            dragScript.deployGrid = deployGrid;
        }
    }
}
