using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryView : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private Button _restartButton;

    public event Action Restarted;

    private void Awake()
    {
        _canvas.enabled = false;
    }

    private void OnEnable()
    {
        _restartButton.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        _restartButton.onClick.RemoveListener(Restart);
    }

    public void Show()
    {
        _canvas.enabled = true;
    }

    private void Restart()
    {
        Restarted?.Invoke();
    }
}