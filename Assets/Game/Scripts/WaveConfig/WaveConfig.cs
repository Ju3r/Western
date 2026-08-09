using UnityEngine;

[CreateAssetMenu(menuName = "Configs/Wave Config")]
public class WaveConfig : ScriptableObject
{
    [field: SerializeField] public int EnemyCount { get; private set; } = 5;
}