using UnityEngine;
using UnityEngine.UI;

public class HeroButton : MonoBehaviour
{
    public Image icon;
    private HeroRuntime heroData;
    private EquipmentUIManager manager;

    public void Setup(HeroRuntime hero, EquipmentUIManager uiManager)
    {
        heroData = hero;
        manager = uiManager;
        icon.sprite = hero.baseData.heroIcon;

        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(() => manager.SelectHero(heroData));
    }
}
