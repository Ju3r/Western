using System;
using UnityEngine;

public class EnemyTargetFinder : MonoBehaviour
{
    private const int NoHits = 0;

    [SerializeField] private float _scanRadius = 100f;
    [SerializeField] private LayerMask _targetLayer;

    private int _indexToGetTarget = 0;

    public event Action<Transform> Found;

    public void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _scanRadius, _targetLayer);

        if (hits.Length == NoHits)
            return;

        Transform target = hits[_indexToGetTarget].transform;
        Found?.Invoke(target);
    }
}