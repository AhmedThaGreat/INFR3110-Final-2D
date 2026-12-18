using UnityEngine;
using UnityEngine.UI;

// Shows the score, lives and wave.
// OBSERVER: listens for changes instead of checking every frame.
// DIRTY FLAG: losing the last life raises the event twice, but the text is only
// redrawn once, at the end of the frame, and only if something changed.
public class HUD : MonoBehaviour
{
    public Text scoreText;
    public Text highScoreText;
    public Text waveText;
    public Text livesText;
    public Text messageText;

    private bool isDirty = true;

    void OnEnable()
    {
        GameEvents.StatsChanged += MarkDirty;
        GameEvents.WaveStarted += MarkDirty;
    }

    void OnDisable()
    {
        GameEvents.StatsChanged -= MarkDirty;
        GameEvents.WaveStarted -= MarkDirty;
    }

    void MarkDirty()
    {
        isDirty = true;
    }

    void LateUpdate()
    {
        if (!isDirty) return;

        GameManager game = GameManager.Instance;
        scoreText.text = "SCORE\n" + game.Score.ToString("0000") + (game.Combo > 1 ? "  x" + game.Combo : "");
        highScoreText.text = "HI-SCORE\n" + game.HighScore.ToString("0000");
        waveText.text = "WAVE\n" + WaveManager.Instance.Wave;
        livesText.text = "LIVES " + game.Lives;
        messageText.text = game.IsGameOver ? "GAME OVER\nPress R to restart" : "";

        isDirty = false;
    }
}
