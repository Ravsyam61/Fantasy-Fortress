using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    [Header("Data")]
    public EnemyData enemyData;

    [Header("Health System")]
    public HealthSystem healthSystem;
    public HealthBarUI healthBarUI;

    public Action onDeath;

    private float nextAttackTime;
    private Animator animator;

    private Unit currentTarget;
    private EnemyTargetTracker targetTracker;

    void Start()
    {
        // Init health
        healthSystem.UpdateMaxHealth(enemyData.maxHealth);
        healthSystem.onHealthChanged.AddListener(UpdateHealthBar);

        animator = GetComponent<Animator>();
        if (animator != null && enemyData.animatorController != null)
        {
            animator.runtimeAnimatorController = enemyData.animatorController;
        }
    }

    void Update()
    {
        
        if (currentTarget == null)
        {
            FindNewTarget();
        }

        if (currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

            
            FlipToTarget();

            if (distance > enemyData.attackRange)
            {
                animator.SetBool("isWalking", true);
                Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
                transform.position += (Vector3)(direction * enemyData.moveSpeed * Time.deltaTime);
            }
            else
            {
                animator.SetBool("isWalking", false);

                if (Time.time >= nextAttackTime)
                {
                    animator.SetTrigger("Attack");
                    currentTarget.TakeDamage(enemyData.attack);
                    Debug.Log($"{gameObject.name} menyerang {currentTarget.name}");
                    nextAttackTime = Time.time + enemyData.attackSpeed;
                }
            }
        }
        else
        {
            // Jika tidak ada target sama sekali, maju terus
            animator.SetBool("isWalking", true);
            transform.Translate(Vector3.right * enemyData.moveSpeed * Time.deltaTime);
        }
    }

    void FlipToTarget()
    {
        if (currentTarget != null)
        {
            
            if (currentTarget.transform.position.x > transform.position.x)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
    }

    void FindNewTarget()
    {
        GameObject[] heroes = GameObject.FindGameObjectsWithTag("Hero");
        float minDistance = Mathf.Infinity;
        Unit chosenHero = null;
        EnemyTargetTracker tracker = null;

        foreach (GameObject hero in heroes)
        {
            float distance = Vector2.Distance(transform.position, hero.transform.position);
            var unit = hero.GetComponent<Unit>();
            var heroTracker = hero.GetComponent<EnemyTargetTracker>();

            if (unit != null && heroTracker != null && heroTracker.CanAcceptEnemy())
            {
                if (distance < minDistance)
                {
                    minDistance = distance;
                    chosenHero = unit;
                    tracker = heroTracker;
                }
            }
        }

        if (chosenHero != null)
        {
            currentTarget = chosenHero;
            targetTracker = tracker;
            targetTracker.AddEnemy();
            Debug.Log($"{gameObject.name} memilih target {chosenHero.name}. Sekarang {targetTracker.GetEnemyCount()} musuh menyerang dia.");
        }
    }

    public void TakeDamage(int dmg)
    {
        healthSystem.TakeDamage(dmg);

        if (healthSystem.currentHealth <= 0)
        {
            if (targetTracker != null) targetTracker.RemoveEnemy();
            onDeath?.Invoke();

            
            if (enemyData == WaveManager.Instance.bossEnemy && DayManager.Instance.currentDay == 100)
            {
                Debug.Log("🔥 Boss terakhir (Day 100) mati! Kembali ke Main Menu...");
                GameManager.Instance.GoToMainMenu(); 
            }

            Destroy(gameObject);
        }
    }

    void UpdateHealthBar(int current, int max)
    {
        if (healthBarUI != null)
            healthBarUI.SetHealth(current, max);
    }

    private void OnDestroy()
    {
        if (targetTracker != null)
            targetTracker.RemoveEnemy();
    }
}
