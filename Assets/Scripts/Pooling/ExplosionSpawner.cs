using UnityEngine;

// OBSERVER: shows an explosion whenever an alien or the player is hit.
public class ExplosionSpawner : MonoBehaviour
{
    public Explosion explosionPrefab;

    private ObjectPool<Explosion> explosions;

    void Awake()
    {
        explosions = new ObjectPool<Explosion>(explosionPrefab, 8);
    }

    void OnEnable()
    {
        GameEvents.AlienDestroyed += OnAlienDestroyed;
        GameEvents.PlayerHit += OnPlayerHit;
    }

    void OnDisable()
    {
        GameEvents.AlienDestroyed -= OnAlienDestroyed;
        GameEvents.PlayerHit -= OnPlayerHit;
    }

    void OnAlienDestroyed(Alien alien) { explosions.Get(alien.transform.position); }
    void OnPlayerHit(Vector3 position) { explosions.Get(position); }
}
