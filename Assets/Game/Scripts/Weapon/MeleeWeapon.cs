using UnityEngine;

public class MeleeWeapon : Weapon
{
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _radius = 2f;
    [SerializeField] private LayerMask _targetLayer;

    public override void Attack()
    {
        base.Attack();

        Collider[] hits = Physics.OverlapSphere(_attackPoint.position, _radius, _targetLayer);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable damageable))
                damageable.TakeDamage(_damage);
        }
    }
}