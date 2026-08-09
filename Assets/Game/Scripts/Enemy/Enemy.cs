using System;
using UnityEngine;

[RequireComponent (typeof(Health), typeof(EnemyAttacker))]
[RequireComponent (typeof(EnemyChaser), typeof(EnemyTargetFinder))]
public class Enemy : PoolObject, IDamageable
{
    [SerializeField] private Weapon _weapon;

    private Health _health;
    private EnemyAttacker _attacker;
    private EnemyChaser _chaser;
    private EnemyTargetFinder _targetFinder;
    private Transform _target;

    public event Action<Enemy> Died;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _attacker = GetComponent<EnemyAttacker>();
        _chaser = GetComponent<EnemyChaser>();
        _targetFinder = GetComponent<EnemyTargetFinder>();
    }

    private void OnEnable()
    {
        _health.Died += Die;
        _targetFinder.Found += StartChase;
        _chaser.Chased += StartAttack;
        _chaser.ChaseRequired += ContinueChase;
    }

    private void OnDisable()
    {
        _health.Died -= Die;
        _targetFinder.Found -= StartChase;
        _chaser.Chased -= StartAttack;
        _chaser.ChaseRequired -= ContinueChase;

        _attacker.Stop();
        _chaser.Stop();
    }

    private void Start()
    {
        _targetFinder.FindTarget();
        _attacker.SetWeapon(_weapon);
    }

    public void Initialize()
    {
        _targetFinder.FindTarget();
    }



    public void TakeDamage(float damage)
    {
        _health.TakeDamage(damage);
    }

    private void Die()
    {
        Died?.Invoke(this);
    }

    private void StartChase(Transform target)
    {
        _target = target;

        _attacker.Stop();
        _chaser.Begin(_target);
    }

    private void StartAttack()
    {
        _attacker.Attack();
    }

    private void ContinueChase()
    {
        _attacker.Stop();

        if (_target != null) 
            _chaser.Begin(_target);
    }
}