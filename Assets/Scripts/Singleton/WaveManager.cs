using UnityEngine;

// SINGLETON #2: keeps the wave number and how hard the wave is.
public class WaveManager : Singleton<WaveManager>
{
    [SerializeField] private float timeBetweenWaves = 2f;

    public int Wave { get; private set; } = 0;

    // The difficulty numbers come from the C++ plugin.
    public float FireDelay => InvadersPlugin.GetFireDelay(Wave);

    public float GetMarchDelay(int aliensLeft, int aliensTotal)
    {
        return InvadersPlugin.GetMarchDelay(Wave, aliensLeft, aliensTotal);
    }

    void OnEnable() { GameEvents.WaveCleared += OnWaveCleared; }
    void OnDisable() { GameEvents.WaveCleared -= OnWaveCleared; }

    void Start()
    {
        StartNextWave();
    }

    void OnWaveCleared()
    {
        Invoke(nameof(StartNextWave), timeBetweenWaves);
    }

    void StartNextWave()
    {
        if (GameManager.Instance.IsGameOver) return;

        Wave++;
        GameEvents.RaiseWaveStarted();
    }
}
