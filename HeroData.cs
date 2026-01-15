using UnityEngine;


public enum HeroRole
{
    Heroes,
    Fighter,
    Healer,
    Mage
}

[CreateAssetMenu(fileName = "HeroData", menuName = "Game/Hero Data")]
public class HeroData : ScriptableObject
{
    public string heroName;
    public Sprite heroIcon;
    public GameObject heroPrefab;

    [Header("Base Stats")]
    public int baseHealth;
    public int baseAttack;
    public bool isRanged;

    [Header("Role Settings")]
    public HeroRole role; 

    [Header("Shop Settings")]
    public int price; 

    public float attackRange = 1.5f;

    [Header("Healer Settings")]
    public float healRange = 3f;
    public float healSpeed = 2f;

}
