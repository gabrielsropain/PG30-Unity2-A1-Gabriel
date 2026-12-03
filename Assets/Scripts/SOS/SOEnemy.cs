using UnityEngine;

[CreateAssetMenu(fileName = "SOEnemy", menuName = "Scriptable Objects/SOEnemy")]
public class SOEnemy : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string enemyName;

    [Header("Attributes")]
    [SerializeField] private float health = 100;
    [SerializeField] private float speed = 3;
    [SerializeField] private float damageDealt = 25;

    //Getters

    public string EnemyName => enemyName;
    public float Health => health;
    public float Speed => speed;
    public float DamageDealt => damageDealt;
}
