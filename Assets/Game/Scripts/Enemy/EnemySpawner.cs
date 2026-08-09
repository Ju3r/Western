using UnityEngine;

public class EnemySpawner : Spawner<Enemy>
{
    [SerializeField] private SpawnPoint[] _spawnPoints;

    private int _startIndex = 0;

    public override Enemy Spawn()
    {
        Transform point = GetRandomPoint();

        Enemy enemy = base.Spawn(
            point.position,
            point.rotation);

        enemy.Initialize();

        return enemy;
    }

    protected override void Subscription(Enemy enemy)
    {
        enemy.Died += Release;
    }

    protected override void Unsubscription(Enemy enemy)
    {
        enemy.Died -= Release;
    }

    private Transform GetRandomPoint()
    {
        int index = Random.Range(_startIndex, _spawnPoints.Length);
        Transform pointTransform = _spawnPoints[index].transform;

        return pointTransform;
    }
}