using UnityEngine;


//This tower has a single attack.
public class SingleObjectiveTower : Tower
{
    //The currentEnemy calculation is in the Tower.cs script in case I want to implement another type of tower that uses it in the future.
    protected override void UniqueDamage()
    {
        if (enemies.Length > 0)
        {
            if (currentEnemy.TryGetComponent<IDamageable>(out IDamageable canDamage))
            {
                canDamage.Damaging(tower.DamageDealt);
            }
        }
    }
}
