using System;
using UnityEngine;


//This tower has an area attack
public class AreaTower : Tower
{
    protected override void UniqueDamage()
    {
        if (enemies.Length > 0)
        {

            foreach (var enemy in enemies)
            {
                if (enemy.TryGetComponent<IDamageable>(out IDamageable canDamage))
                {
                    canDamage.Damaging(tower.DamageDealt);
                }
            }
        }
    }

}
