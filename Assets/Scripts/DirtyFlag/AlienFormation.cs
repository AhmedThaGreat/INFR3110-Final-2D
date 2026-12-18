using System.Collections.Generic;
using UnityEngine;

// Moves all the aliens side to side, drops them at the edges and makes them shoot.
//
// DIRTY FLAG: finding the edges means checking every alien. The edges only
// change when an alien is destroyed, so they are only worked out again then.
public class AlienFormation : MonoBehaviour
{
    [Header("Formation (one factory per row, top to bottom)")]
    public AlienFactory[] rows;
    public int columns = 11;
    public float columnSpacing = 0.8f;
    public float rowSpacing = 0.65f;

    [Header("Marching")]
    public float stepSize = 0.2f;
    public float dropSize = 0.3f;
    public float sideLimit = 6.3f;    // how far left and right they can go
    public float landingY = -3.5f;    // reaching this line is game over

    [Header("Shooting")]
    public Projectile bulletPrefab;

    private List<Alien> aliens = new List<Alien>();
    private ObjectPool<Projectile> bullets;
    private Vector3 startPosition;
    private int direction = 1;
    private float marchTimer;
    private float fireTimer;

    // Saved edges, measured from the middle of the formation.
    private bool edgesDirty = true;
    private float leftEdge, rightEdge, bottomEdge;

    void Awake()
    {
        startPosition = transform.position;
        bullets = new ObjectPool<Projectile>(bulletPrefab, 10);
    }

    void OnEnable()
    {
        GameEvents.WaveStarted += SpawnFormation;
        GameEvents.AlienDestroyed += OnAlienDestroyed;
    }

    void OnDisable()
    {
        GameEvents.WaveStarted -= SpawnFormation;
        GameEvents.AlienDestroyed -= OnAlienDestroyed;
    }

    void SpawnFormation()
    {
        transform.position = startPosition;
        direction = 1;
        marchTimer = 0f;
        fireTimer = 0f;

        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float x = (column - (columns - 1) / 2f) * columnSpacing;
                float y = -row * rowSpacing;
                aliens.Add(rows[row].CreateAlien(transform, new Vector3(x, y, 0f)));
            }
        }
        edgesDirty = true;
    }

    void OnAlienDestroyed(Alien alien)
    {
        aliens.Remove(alien);
        edgesDirty = true;      // the edges might be different now

        if (aliens.Count == 0) GameEvents.RaiseWaveCleared();
    }

    void Update()
    {
        if (aliens.Count == 0 || GameManager.Instance.IsGameOver) return;

        // Fewer aliens = shorter delay = faster marching.
        marchTimer += Time.deltaTime;
        if (marchTimer >= WaveManager.Instance.GetMarchDelay(aliens.Count, rows.Length * columns))
        {
            marchTimer = 0f;
            March();
        }

        fireTimer += Time.deltaTime;
        if (fireTimer >= WaveManager.Instance.FireDelay)
        {
            fireTimer = 0f;
            Shoot();
        }
    }

    void March()
    {
        if (edgesDirty) RecalculateEdges();

        float nextX = transform.position.x + direction * stepSize;
        bool hitsSide = nextX + rightEdge > sideLimit || nextX + leftEdge < -sideLimit;

        if (hitsSide)
        {
            direction = -direction;
            transform.position += Vector3.down * dropSize;
        }
        else
        {
            transform.position += Vector3.right * direction * stepSize;
        }

        foreach (Alien alien in aliens) alien.Animate();

        if (transform.position.y + bottomEdge <= landingY) GameManager.Instance.EndGame();
    }

    void RecalculateEdges()
    {
        leftEdge = float.MaxValue;
        rightEdge = float.MinValue;
        bottomEdge = float.MaxValue;

        foreach (Alien alien in aliens)
        {
            Vector3 position = alien.transform.localPosition;
            leftEdge = Mathf.Min(leftEdge, position.x);
            rightEdge = Mathf.Max(rightEdge, position.x);
            bottomEdge = Mathf.Min(bottomEdge, position.y);
        }
        edgesDirty = false;     // clean until the next alien is destroyed
    }

    void Shoot()
    {
        Alien shooter = aliens[Random.Range(0, aliens.Count)];
        bullets.Get(shooter.transform.position);
    }
}
