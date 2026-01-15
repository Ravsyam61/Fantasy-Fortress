using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Basic Info")]
    public string enemyName;
    public Sprite enemySprite;

    [Header("Stats")]
    public int maxHealth;
    public int attack;
    public float moveSpeed;
    public float attackRange;
    public float attackSpeed;

    [Header("Animation")]
    public RuntimeAnimatorController animatorController; 

    [Header("Type")]
    public EnemyType enemyType; // Enum: Normal, MiniBoss, Boss
}

public enum EnemyType
{
    Normal,
    MiniBoss,
    Boss
}
