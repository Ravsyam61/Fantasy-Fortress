using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    [Header("Starter Heroes")]
    public List<HeroData> starterHeroes = new List<HeroData>(); // Drag starter hero ScriptableObject di Inspector

    public List<HeroData> ownedHeroes = new List<HeroData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Tambahkan starter heroes ke ownedHeroes
        foreach (HeroData hero in starterHeroes)
        {
            if (!ownedHeroes.Contains(hero))
                ownedHeroes.Add(hero);
        }

        // Update UI saat game mulai
        HeroUIManager.Instance.UpdateHeroUI();
    }

    public void AddHero(HeroData hero)
    {
        if (!ownedHeroes.Contains(hero))
        {
            ownedHeroes.Add(hero);
            HeroUIManager.Instance.UpdateHeroUI();
        }
    }
}
