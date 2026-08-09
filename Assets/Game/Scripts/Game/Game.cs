using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

[RequireComponent (typeof(CursorHandler), typeof(EnemyWave), typeof(SceneLoader))]
public class Game : MonoBehaviour
{
    private const int _maxWaveCount = 3;

    [SerializeField] private Player _player;
    [SerializeField] private VictoryView _victoryView;
    
    private CursorHandler _cursorHandler;
    private EnemyWave _enemyWave;
    private SceneLoader _sceneLoader;

    private void Awake()
    {
        _cursorHandler = GetComponent<CursorHandler>();
        _enemyWave = GetComponent<EnemyWave>();
        _sceneLoader = GetComponent<SceneLoader>();
    }

    private void OnEnable()
    {
        _player.Died += Restart;
        _enemyWave.Ended += OnWaveEnded;
        _victoryView.Restarted += Restart;
    }

    private void OnDisable()
    {
        _player.Died -= Restart;
        _enemyWave.Ended -= OnWaveEnded;
        _victoryView.Restarted -= Restart;
    }

    private void Start()
    {
        StartWave();
    }

    private void StartWave()
    {
        _enemyWave.Begin();
    }

    private void OnWaveEnded()
    {
        if (_enemyWave.WaveCount == _maxWaveCount)
        {
            _player.DisableInput();
            _cursorHandler.Unlock();
            _victoryView.Show();

            return;
        }

        StartWave();
    }

    private void Restart()
    {
        _sceneLoader.RestartScene();
    }
}