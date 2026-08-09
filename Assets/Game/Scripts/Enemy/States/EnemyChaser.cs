using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Mover), typeof(Rotater))]
public class EnemyChaser : MonoBehaviour
{
    [SerializeField] private float _distanceToStop = 1f;

    private Mover _mover;
    private Rotater _rotater;
    private Coroutine _coroutine;
    private bool _isActive = false;
    private bool _isInAttackRange;

    public event Action Chased;
    public event Action ChaseRequired;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _rotater = GetComponent<Rotater>();
    }

    private void OnDisable()
    {
        Stop();
    }

    public void Begin(Transform target)
    {
        if (target == null)
            return;

        if (gameObject.activeInHierarchy && _coroutine == null)
        {
            _isActive = true;
            _isInAttackRange = false;
            _coroutine = StartCoroutine(Chasing(target));
        }
    }

    public void Stop()
    {
        _isActive = false;

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        _isInAttackRange = false;
    }

    private IEnumerator Chasing(Transform target)
    {
        while (_isActive)
        {
            Vector3 offset = target.position - transform.position;

            float distance = offset.sqrMagnitude;
            float stopDistance = _distanceToStop * _distanceToStop;

            if (distance <= stopDistance)
            {
                if (_isInAttackRange == false)
                {
                    _isInAttackRange = true;
                    Chased?.Invoke();
                }

                _rotater.RotateTowards(target.position);

                yield return null;

                continue;
            }

            if (_isInAttackRange)
            {
                _isInAttackRange = false;
                ChaseRequired?.Invoke();
            }

            Vector3 direction = offset.normalized;

            _mover.Move(direction);
            _rotater.RotateTowards(target.position);

            yield return null;
        }

        _coroutine = null;
    }
}