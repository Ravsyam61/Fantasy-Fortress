using System.Collections.Generic;
using UnityEngine;

public class PlayerArmyManager : MonoBehaviour
{
    public static PlayerArmyManager Instance;

    [Header("UI Settings")]
    public GameObject heroUIPanel;

    private bool canDeploy = true;
    private List<HeroRuntime> deployedHeroes = new List<HeroRuntime>();
    public int maxDeploySlots = 3;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void LockDeploy()
    {
        canDeploy = false;
        if (heroUIPanel != null)
            heroUIPanel.SetActive(false);
    }

    public void UnlockDeploy()
    {
        canDeploy = true;
        if (heroUIPanel != null)
            heroUIPanel.SetActive(true);
    }

    public bool CanDeploy()
    {
        return canDeploy;
    }

    public void AddHeroToArmy(HeroRuntime hero)
    {
        if (!deployedHeroes.Contains(hero))
        {
            deployedHeroes.Add(hero);
            Debug.Log($"Hero {hero.baseData.heroName} ditambahkan ke army. Total: {deployedHeroes.Count}");
        }
    }

    public void RemoveHeroFromArmy(HeroRuntime hero)
    {
        if (deployedHeroes.Contains(hero))
        {
            deployedHeroes.Remove(hero);
            Debug.Log("[PlayerArmyManager] Hero dihapus. Total sisa: " + deployedHeroes.Count);

            // Cek langsung setelah hapus
            CheckArmyStatus();
        }
    }

    public void CheckArmyStatus()
    {
        if (GameManager.Instance.isGameOver) return;

        if (deployedHeroes.Count == 0)
        {
            Unit[] allHeroes = Object.FindObjectsByType<Unit>(FindObjectsSortMode.None);
            foreach (var hero in allHeroes)
            {
                if (hero.healthSystem.currentHealth > 0)
                    return; // Masih ada yang hidup → jangan Game Over
            }

            Debug.Log("[DEBUG] Semua hero mati! Memanggil GameOver()");
            GameManager.Instance.GameOver();
        }
    }


    public int GetDeployedHeroCount()
    {
        return deployedHeroes.Count;
    }

    public void ClearArmy()
    {
        deployedHeroes.Clear();
        Debug.Log("Army direset (roguelike).");
    }
    
    public void RemoveAllDeployedHeroes()
    {
        // Hapus semua Unit dari scene
        Unit[] allUnits = Object.FindObjectsByType<Unit>(FindObjectsSortMode.None);
        foreach (var unit in allUnits)
        {   
            // Pastikan ini hero, bukan musuh
            if (unit.CompareTag("Hero"))
            {
                unit.RemoveFromSlot(); // kosongkan slot UI
                Destroy(unit.gameObject); // hapus dari scene
            }
        }

        // Bersihkan daftar deployedHeroes
        deployedHeroes.Clear();
        Debug.Log("[PlayerArmyManager] Semua hero di slot dihapus karena hari baru dimulai.");
    }
}
