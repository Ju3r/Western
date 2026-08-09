using System.Collections;
using UnityEngine;

public class EnemyAttacker : Attacker
{
    [SerializeField] private float _attackCooldown = 1f;

    private Coroutine _coroutine;
    private bool _isActive = false;

    private void OnDisable()
    {
        Stop();
    }

    public override void Attack()
    {
        if (gameObject.activeInHierarchy && _coroutine == null)
        {
            _isActive = true;
            _coroutine = StartCoroutine(Attacking());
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
    }

    private IEnumerator Attacking()
    {
        WaitForSeconds wait = new WaitForSeconds(_attackCooldown);

        while (_isActive)
        {
            base.Attack();

            yield return wait;
        }

        _coroutine = null;
    }
}