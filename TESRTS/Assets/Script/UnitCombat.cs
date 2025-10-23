using UnityEngine;
using UnityEngine.AI;

public class UnitCombat : MonoBehaviour
{
    public float attackRange = 10f;
    public float attackDamage = 10f;
    public float attackRate = 1f;

    [SerializeField] private GameObject projectilePrefab;
    public Transform firePoint;

    private Transform currentTarget;
    private float nextAttackTime;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (currentTarget == null)
        {
            FindTarget();
        }
        else
        {
            float dist = Vector3.Distance(transform.position, currentTarget.position);

            if (dist <= attackRange)
            {
                agent.isStopped = true;
                AttackTarget();
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(currentTarget.position);
            }
        }
    }

    void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closest = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < closest && dist <= attackRange * 2)
            {
                closest = dist;
                currentTarget = enemy.transform;
            }
        }
    }

    void AttackTarget()
    {
        if (Time.time >= nextAttackTime)
        {
            transform.LookAt(currentTarget);

            
            if (projectilePrefab != null)
            {
                Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up;
                GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
                Projectile projScript = proj.GetComponent<Projectile>();

                if (projScript != null)
                {
                    projScript.SetTarget(currentTarget, attackDamage);
                }
            }

            nextAttackTime = Time.time + attackRate;
        }
    }
}