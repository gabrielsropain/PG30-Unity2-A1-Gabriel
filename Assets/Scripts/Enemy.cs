using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] protected SOEnemy enemy;


    [SerializeField] public Transform mainBase; 

    [SerializeField] private NavMeshAgent _agent;
    private float health;
    void Awake()
    {
        health = enemy.Health;
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = enemy.Speed;
    }
    void Start()
    {
        if (mainBase != null)
        {
            _agent.SetDestination(mainBase.position);
        }
    }

    void Update()
    {
        if (mainBase  != null)
        {
            DistanceCheck();
        }
    }
    private void HealthCheck()
    {
        if (enemy != null)
        {
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
   
    public void Damaging(float damage)
    {
        health -= damage;
        HealthCheck();
    }


    //The enemy will attack from behind the Base.
    private void Attack()
    {
        if (mainBase.TryGetComponent<IDamageable>(out IDamageable canDamage)) {
            Debug.Log("The enemy is attacking");
                canDamage.Damaging(enemy.DamageDealt);
                Destroy(gameObject);
        }
    }
    private void DistanceCheck()
    {
        float dist = Vector3.Distance(transform.position, mainBase.position);
        if (dist <= 10)
        {
            Attack();
        }
       
    }
}
