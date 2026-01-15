using UnityEngine;
using UnityEngine.EventSystems;
using System.Linq;
using System.Collections.Generic;

public class Unit : MonoBehaviour, IPointerClickHandler
{
    public HeroRuntime heroData;

    [Header("Health System")]
    public HealthSystem healthSystem;
    public HealthBarUI healthBarUI;

    [Header("Attack Settings")]
    public GameObject fireballPrefab; // untuk Mage
    public Transform firePoint;       // posisi spawn fireball (wand)
    public GameObject healEffectPrefab; // efek heal untuk Healer

    [Header("Audio Settings")]
    public AudioSource audioSource;    // Komponen AudioSource
    public AudioClip fireballSFX;      // Suara Fireball untuk Mage
    public AudioClip healSFX;          // Suara Heal untuk Healer
    public AudioClip attackSFX;        // Suara Attack untuk Fighter/Heroes

    private int attackDamage;
    private float attackRange;
    private float attackSpeed = 1f;
    private float nextAttackTime;

    // Healer
    private float healRange;
    private float healSpeed;
    private float nextHealTime;
    private Transform currentTarget;

    private GridSlotHighlight currentSlot;
    private Animator animator;

    public void Initialize(HeroRuntime data)
    {
        heroData = data;

        attackDamage = heroData.GetTotalAttack();
        attackRange = heroData.baseData.attackRange;

        if (heroData.Role == HeroRole.Healer)
        {
            healRange = heroData.baseData.healRange;
            healSpeed = heroData.baseData.healSpeed;
        }

        healthSystem.UpdateMaxHealth(heroData.GetTotalHealth());
        healthSystem.onHealthChanged.AddListener(UpdateHealthBar);
        healthSystem.onDeath.AddListener(HandleDeath);

        animator = GetComponent<Animator>(); // Aman walau kosong

        Debug.Log($"{heroData.baseData.heroName} masuk battle! HP: {heroData.GetTotalHealth()}, ATK: {attackDamage}");
    }

    public void AssignSlot(GridSlotHighlight slot)
    {
        currentSlot = slot;
    }

    void Update()
    {
        if (heroData.Role == HeroRole.Healer)
            HandleHealing();
        else
            HandleAttack();
    }

    void HandleAttack()
    {
        if (Time.time < nextAttackTime) return;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                nextAttackTime = Time.time + attackSpeed;

                if (animator != null)
                    animator.SetTrigger("Attack");

                // Play attack sound for Fighter/Heroes immediately
                if (heroData.Role != HeroRole.Mage && attackSFX != null && audioSource != null)
                {
                    audioSource.PlayOneShot(attackSFX);
                }

                if (heroData.Role == HeroRole.Mage)
                {
                    currentTarget = enemy.transform;
                }
                else
                {
                    enemy.GetComponent<Enemy>().TakeDamage(attackDamage);
                }
                break;
            }
        }
    }

    void HandleHealing()
    {
        if (Time.time < nextHealTime) return;

        Collider2D[] heroes = Physics2D.OverlapCircleAll(transform.position, healRange);
        var healableHeroes = heroes
            .Where(h => h.CompareTag("Hero") && h.gameObject != this.gameObject)
            .Select(h => h.GetComponent<Unit>())
            .Where(u => u != null && u.healthSystem.currentHealth < u.healthSystem.maxHealth)
            .ToList();

        if (healableHeroes.Count > 0)
        {
            Unit target = healableHeroes[Random.Range(0, healableHeroes.Count)];
            currentTarget = target.transform;

            // Jika animator & state animasi Heal ada → pakai animasi
            if (animator != null && animator.HasState(0, Animator.StringToHash("Heal")))
            {
                animator.SetTrigger("Heal");
                Debug.Log("Trigger Heal via animasi");
            }
            else
            {
                // alau animasi atau event tidak ada → langsung heal
                HealInstant(target);
                Debug.Log("Healer langsung heal tanpa animasi");
            }

            nextHealTime = Time.time + healSpeed;
        }
    }

    // Fungsi baru untuk heal langsung tanpa animasi
    void HealInstant(Unit targetUnit)
    {
        if (targetUnit != null)
        {
            targetUnit.healthSystem.Heal(attackDamage);

            if (healEffectPrefab != null)
                Instantiate(healEffectPrefab, targetUnit.transform.position, Quaternion.identity);

           
            if (healSFX != null && audioSource != null)
            {
                audioSource.PlayOneShot(healSFX);
            }

            Debug.Log($"{heroData.baseData.heroName} menyembuhkan {targetUnit.heroData.baseData.heroName} sebesar {attackDamage} HP (Instant)");
        }
    }

    // Animation Event Mage
    public void SpawnFireball()
    {
        if (heroData.Role != HeroRole.Mage || currentTarget == null || fireballPrefab == null) return;

        GameObject fb = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
        FireballProjectile projectile = fb.GetComponent<FireballProjectile>();
        projectile.Initialize(currentTarget, attackDamage);

       
        if (fireballSFX != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireballSFX);
        }
    }

    // Animation Event Healer
    public void HealEffectTrigger()
    {
        if (heroData.Role != HeroRole.Healer || currentTarget == null) return;

        Unit targetUnit = currentTarget.GetComponent<Unit>();
        if (targetUnit != null)
        {
            targetUnit.healthSystem.Heal(attackDamage);

            if (healEffectPrefab != null)
                Instantiate(healEffectPrefab, targetUnit.transform.position, Quaternion.identity);

            if (healSFX != null && audioSource != null)
            {
                audioSource.PlayOneShot(healSFX);
            }

            Debug.Log($"{heroData.baseData.heroName} menyembuhkan {targetUnit.heroData.baseData.heroName} sebesar {attackDamage} HP");
        }
    }

    public void TakeDamage(int dmg)
    {
        healthSystem.TakeDamage(dmg);
    }

    void UpdateHealthBar(int current, int max)
    {
        if (healthBarUI != null)
            healthBarUI.SetHealth(current, max);
    }

    public void RefreshHeroHealth()
    {
        healthSystem.UpdateMaxHealth(heroData.GetTotalHealth());
    }

    public void RemoveFromSlot()
    {
        if (currentSlot != null)
            currentSlot.SetHero(null);

        PlayerArmyManager.Instance.CheckArmyStatus();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        DeleteHeroUI.Instance.ShowDeleteButton(this);
    }

    void HandleDeath()
    {
        PlayerArmyManager.Instance.RemoveHeroFromArmy(heroData);
        RemoveFromSlot();

        PlayerArmyManager.Instance.CheckArmyStatus();
    }
}
