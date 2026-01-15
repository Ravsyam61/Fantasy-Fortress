using UnityEngine;

public class EnemyTargetTracker : MonoBehaviour
{
    public int maxEnemies = 4; // Batas musuh yang bisa menyerang
    private int currentEnemies = 0;

    public bool CanAcceptEnemy()
    {
        return currentEnemies < maxEnemies;
    }

    public void AddEnemy()
    {
        currentEnemies++;
    }

    public void RemoveEnemy()
    {
        currentEnemies = Mathf.Max(0, currentEnemies - 1);
    }

    public int GetEnemyCount()
    {
        return currentEnemies;
    }
}
