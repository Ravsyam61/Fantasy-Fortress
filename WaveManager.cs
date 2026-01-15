using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Spawn Settings")]
    public Transform spawnPoint;
    public GameObject enemyPrefab;
    public float spawnInterval = 1f;

    [Header("Enemy Data Lists")]
    public List<EnemyData> normalEnemies;
    public List<EnemyData> miniBossEnemies; // Ubah jadi list agar bisa punya banyak mini boss
    public EnemyData bossEnemy;

    private bool spawning = false;
    private int enemiesAlive = 0;
    private Queue<EnemyData> enemyQueue = new Queue<EnemyData>();

    // Tambahkan index untuk rotasi mini boss
    private int miniBossIndex = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartWave(int waveNumber)
    {
        if (spawning || GameManager.Instance.isGameOver) return;

        int currentDay = DayManager.Instance.currentDay;
        enemyQueue.Clear();

        int enemiesToSpawn = GetEnemiesPerWave(currentDay);

        // Tambahkan musuh normal default
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            EnemyData enemyToAdd = GetEnemyForDay(currentDay);
            enemyQueue.Enqueue(enemyToAdd);
        }

        // PRIORITAS BOSS & MINI BOSS
        if (currentDay == 100 && waveNumber == DayManager.Instance.totalWaves)
        {
            // Hapus musuh biasa → spawn hanya Boss
            enemyQueue.Clear();
            enemyQueue.Enqueue(bossEnemy);
            Debug.Log("BOSS muncul di Day 100 (wave terakhir)!");
        }
        else if (currentDay % 10 == 0 && waveNumber == DayManager.Instance.totalWaves)
        {
            // Pilih Mini Boss secara berurutan dari List
            if (miniBossEnemies.Count > 0)
            {
                enemyQueue.Clear();
                enemyQueue.Enqueue(miniBossEnemies[miniBossIndex]);

                Debug.Log($"MINI BOSS muncul di Day {currentDay}: {miniBossEnemies[miniBossIndex].name}");

                // Update index agar rotasi
                miniBossIndex++;
                if (miniBossIndex >= miniBossEnemies.Count)
                {
                    miniBossIndex = 0; // Reset ke awal
                }
            }
        }

        enemiesAlive = enemyQueue.Count;

        Debug.Log($"Wave {waveNumber} - Spawn {enemiesAlive} musuh (Day {currentDay})");
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        spawning = true;

        while (enemyQueue.Count > 0)
        {
            if (GameManager.Instance.isGameOver)
            {
                Debug.Log("[WaveManager] Game Over - Hentikan spawn wave");
                yield break;
            }

            EnemyData enemyData = enemyQueue.Dequeue();

            // Spawn Enemy
            GameObject enemyObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            enemyObj.tag = "Enemy";

            Enemy enemyScript = enemyObj.GetComponent<Enemy>();
            enemyScript.enemyData = enemyData;
            enemyScript.onDeath += EnemyDied;

            yield return new WaitForSeconds(spawnInterval);
        }

        spawning = false;
    }

    void EnemyDied()
    {
        enemiesAlive--;

        // Cek apakah wave sudah habis & game belum over
        if (enemiesAlive <= 0 && !GameManager.Instance.isGameOver)
        {
            // Cek apakah masih ada hero hidup
            if (PlayerArmyManager.Instance.GetDeployedHeroCount() == 0)
            {
                Unit[] allHeroes = Object.FindObjectsByType<Unit>(FindObjectsSortMode.None);
                bool anyAlive = false;

                foreach (var hero in allHeroes)
                {
                    if (hero.healthSystem.currentHealth > 0)
                    {
                        anyAlive = true;
                        break;
                    }
                }

                if (!anyAlive)
                {
                    Debug.Log("[WaveManager] Semua hero mati saat wave selesai → GameOver()");
                    GameManager.Instance.GameOver();
                    return; 
                }
            }

            // Jika masih ada hero → lanjut wave berikutnya
            DayManager.Instance.StartNextWave();
        }
    }

    int GetEnemiesPerWave(int day)
    {
        if (day <= 5) return 4;
        else if (day <= 10) return 6;
        else if (day <= 20) return 9;
        else if (day <= 50) return 11;
        else return 12;
    }

    EnemyData GetEnemyForDay(int day)
    {
        if (day <= normalEnemies.Count)
        {
            int range = Mathf.Min(day, normalEnemies.Count);
            return normalEnemies[Random.Range(0, range)];
        }
        else
        {
            return normalEnemies[Random.Range(0, normalEnemies.Count)];
        }
    }

    public void ForceStopWave()
    {
        StopAllCoroutines();
        spawning = false;
        enemyQueue.Clear();
        enemiesAlive = 0;
        Debug.Log("[WaveManager] Semua wave dihentikan karena Game Over.");
    }
}
