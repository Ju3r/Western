using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWave : MonoBehaviour
{
    [SerializeField] private WaveConfig[] _waves;
    [SerializeField] private EnemySpawner _regularSpawner;
    [SerializeField] private EnemySpawner _bossSpawner;

    private readonly List<Enemy> _activeEnemies = new();

    public event Action Ended;

    public int WaveCount { get; private set; } = 0;

    public void Begin()
    {
        WaveConfig wave = GetCurrentWaveConfig();

        _activeEnemies.Clear();

        for (int i = 0; i < wave.EnemyCount; i++)
        {
            Enemy enemy = _regularSpawner.Spawn();
            enemy.Died += OnEnemyDied;
            _activeEnemies.Add(enemy);
        }
    }

    private WaveConfig GetCurrentWaveConfig()
    {
        int index = WaveCount;
        int startIndex = 0;

        if (index < startIndex || index >= _waves.Length)
            return null;

        return _waves[index];
    }

    private void OnEnemyDied(Enemy enemy)
    {
        enemy.Died -= OnEnemyDied;

        _activeEnemies.Remove(enemy);

        if (_activeEnemies.Count == 0)
            SpawnBoss();
    }

    private void SpawnBoss()
    {
        Enemy boss = _bossSpawner.Spawn();
        boss.Died += OnBossDied;
    }

    private void OnBossDied(Enemy enemy)
    {
        enemy.Died -= OnBossDied;
        WaveCount++;
        Ended?.Invoke();
    }
}