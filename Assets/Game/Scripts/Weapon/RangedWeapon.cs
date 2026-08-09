using UnityEngine;

public class RangedWeapon : Weapon
{
    [SerializeField] private BulletSpawner _spawner;
    [SerializeField] private Transform _shootPoint;

    public override void Attack()
    {
        base.Attack();

        Bullet bullet = _spawner.Spawn(_shootPoint.position, _shootPoint.rotation);
        bullet.SetDamage(_damage);
    }
}