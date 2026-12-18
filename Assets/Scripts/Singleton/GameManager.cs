using UnityEngine;
using UnityEngine.SceneManagement;

// SINGLETON #1: keeps the score, the high score and the lives.
public class GameManager : Singleton<GameManager>
{
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Combo { get; private set; } = 1;
    public int Lives { get; private set; } = 3;
    public bool IsGameOver { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        HighScore = PlayerPrefs.GetInt("InvadersHighScore", 0);
        InvadersPlugin.ResetCombo();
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

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
    }

    void OnAlienDestroyed(Alien alien)
    {
        // The C++ plugin decides the multiplier.
        Combo = InvadersPlugin.RegisterKill(Time.time);
        Score += alien.Points * Combo;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("InvadersHighScore", HighScore);
        }
        GameEvents.RaiseStatsChanged();
    }

    void OnPlayerHit(Vector3 position)
    {
        Lives--;
        if (Lives <= 0) EndGame();
        GameEvents.RaiseStatsChanged();
    }

    // Also called when the aliens reach the player.
    public void EndGame()
    {
        IsGameOver = true;
        GameEvents.RaiseStatsChanged();
    }
}
