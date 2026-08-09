using System;
using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Bullet : PoolObject
{
    [SerializeField] private float _lifeTime = 3f;

    private Mover _mover;
    private float _timer;
    private float _damage;
    private float _outOfTime = 0f;

    public event Action<Bullet> Released;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
    }

    private void OnEnable()
    {
        _timer = _lifeTime;
    }

    private void Update()
    {
        if (gameObject.activeInHierarchy)
        {
            _mover.Move(Vector3.forward);

            _timer -= Time.deltaTime;

            if (_timer <= _outOfTime)
                Released?.Invoke(this);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out IDamageable damageable))
            damageable.TakeDamage(_damage);

        if (gameObject.activeInHierarchy)
            Released?.Invoke(this);
    }

    public void SetDamage(float damage)
    {
        _damage = damage;
    }
}