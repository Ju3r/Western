using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _health;

    private float _minimumValue = 0;

    public event Action Died;
    public event Action<float, float> Changed;

    private void Awake()
    {
        _health = _maxHealth;
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;
        Changed?.Invoke(_health, _maxHealth);

        if (_health <= _minimumValue)
        {
            _health = _minimumValue;
            Died?.Invoke();
        }
    }
}