using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    private Transform target;
    private int damage;
    public float speed = 5f;
    public GameObject hitEffect;

    public void Initialize(Transform target, int dmg)
    {
        this.target = target;
        damage = dmg;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        if (Vector2.Distance(transform.position, target.position) < 0.2f)
        {
            target.GetComponent<Enemy>().TakeDamage(damage);
            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
