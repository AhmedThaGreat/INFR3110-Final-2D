using System;
using UnityEngine;

// OBSERVER: the place where news is announced.
// Scripts raise an event here, and any script that cares subscribes to it.
// They never need a reference to each other.
public static class GameEvents
{
    public static event Action<Alien> AlienDestroyed;
    public static event Action<Vector3> PlayerHit;     // where the player was hit
    public static event Action WaveStarted;
    public static event Action WaveCleared;
    public static event Action StatsChanged;           // score, lives or game over

    public static void RaiseAlienDestroyed(Alien alien) => AlienDestroyed?.Invoke(alien);
    public static void RaisePlayerHit(Vector3 position) => PlayerHit?.Invoke(position);
    public static void RaiseWaveStarted() => WaveStarted?.Invoke();
    public static void RaiseWaveCleared() => WaveCleared?.Invoke();
    public static void RaiseStatsChanged() => StatsChanged?.Invoke();
}
