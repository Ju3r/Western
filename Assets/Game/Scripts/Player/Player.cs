using System;
using UnityEngine;

[RequireComponent (typeof(PlayerInput), typeof(Mover), typeof(Rotater))]
[RequireComponent(typeof(Attacker), typeof(WeaponSwapper), typeof(Health))]
public class Player : MonoBehaviour, IDamageable
{
    private PlayerInput _input;
    private Mover _mover;
    private Rotater _rotater;
    private Attacker _attacker;
    private WeaponSwapper _weaponSwapper;
    private Health _health;

    private float _outOfMouseDirection = 0f;

    public event Action Died;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _mover = GetComponent<Mover>();
        _rotater = GetComponent<Rotater>();
        _attacker = GetComponent<Attacker>();
        _weaponSwapper = GetComponent<WeaponSwapper>();
        _health = GetComponent<Health>();
    }

    private void Start()
    {
        int startWeaponIndex = 0;

        if (_weaponSwapper.TryGetWeapon(startWeaponIndex, out Weapon weapon))
            _attacker.SetWeapon(weapon);
    }

    private void OnEnable()
    {
        _health.Died += Die;
        _input.AttackButtonClicked += Attack;
        _input.SwapWeaponButtonClicked += SwapWeapon;
    }

    private void OnDisable()
    {
        _health.Died -= Die;
        _input.AttackButtonClicked -= Attack;
        _input.SwapWeaponButtonClicked -= SwapWeapon;
    }

    private void Update()
    {
        if (_input.MoveDirection != Vector3.zero)
            _mover.Move(_input.MoveDirection);

        if (_input.MouseDirectionX != _outOfMouseDirection)
            _rotater.Rotate(_input.MouseDirectionX);
    }

    public void DisableInput()
    {
        _input.Disable();
    }

    public void TakeDamage(float damage)
    {
        _health.TakeDamage(damage);
    }

    private void Attack()
    {
        _attacker.Attack();
    }

    private void SwapWeapon()
    {
        _attacker.SetWeapon(_weaponSwapper.GetNextWeapon());
    }
    
    private void Die()
    {
        gameObject.SetActive(false);
        Died?.Invoke();
    }
}