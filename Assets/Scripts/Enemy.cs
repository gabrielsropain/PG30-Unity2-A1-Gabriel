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
}
