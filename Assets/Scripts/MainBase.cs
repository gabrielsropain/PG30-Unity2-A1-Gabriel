using UnityEngine;
using UnityEngine.PlayerLoop;

public class MainBase : MonoBehaviour, IDamageable
{
    [SerializeField] public float initialHealth = 100;

    private float currentHealth;

    public void Awake()
    {
        currentHealth = initialHealth;
    }

    public void Damaging(float damage)
    {
        currentHealth -= damage;
        HealthCheck();
    }
    private void HealthCheck()
    {
        if (currentHealth <= 0)
        {
            //Destroy(gameObject);
            Debug.Log("Game over, the Base has been destroyed.");
        }
    }
}
