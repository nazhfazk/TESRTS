using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public float damage = 10f;

    private Transform target;

    public void SetTarget(Transform newTarget, float dmg)
    {
        target = newTarget;
        damage = dmg;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = target.position - transform.position;
        float distThisFrame = speed * Time.deltaTime;

        if (dir.magnitude <= distThisFrame)
        {
            HitTarget();
            return;
        }

        transform.Translate(dir.normalized * distThisFrame, Space.World);
    }

    void HitTarget()
    {
        UnitStats stats = target.GetComponent<UnitStats>();
        if (stats != null)
        {
            stats.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}