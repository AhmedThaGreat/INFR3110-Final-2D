// My C++ plugin for Space Invaders.
// It does two jobs for the game:
//   1. Combo: kills that happen quickly one after another are worth more.
//   2. Difficulty: how fast the aliens march and shoot in each wave.
// The combo part is adapted from the plugin in my Coin Collector project.

#define PLUGIN_API extern "C" __declspec(dllexport)

// ---- Combo ----
static float lastKillTime = -100.0f;
static int combo = 0;

// Called when an alien is destroyed. 'now' is the game time in seconds.
// Returns the score multiplier (x1 up to x5).
PLUGIN_API int RegisterKill(float now)
{
    if (now - lastKillTime <= 1.0f)
        combo++;        // quick enough: the streak grows
    else
        combo = 1;      // too slow: the streak starts over

    lastKillTime = now;
    return combo > 5 ? 5 : combo;
}

PLUGIN_API void ResetCombo()
{
    combo = 0;
    lastKillTime = -100.0f;
}

// ---- Difficulty ----
// Seconds between two steps of the formation.
// Fewer aliens left = faster, and every wave is faster than the last.
PLUGIN_API float GetMarchDelay(int wave, int aliensLeft, int aliensTotal)
{
    if (aliensTotal <= 0) return 0.6f;

    float alive = (float)aliensLeft / aliensTotal;
    float delay = 0.6f * (0.1f + 0.9f * alive);

    for (int i = 1; i < wave; i++)
        delay *= 0.85f;

    return delay < 0.04f ? 0.04f : delay;
}

// Seconds between two alien shots.
PLUGIN_API float GetFireDelay(int wave)
{
    float delay = 1.4f - 0.2f * (wave - 1);
    return delay < 0.4f ? 0.4f : delay;
}
