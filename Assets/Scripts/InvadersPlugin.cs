using System.Runtime.InteropServices;

// Connects Unity to my C++ plugin (Assets/Plugins/InvadersPlugin.dll).
// The C++ code is in the NativePlugin folder.
public static class InvadersPlugin
{
    // Returns the score multiplier (x1 to x5).
    [DllImport("InvadersPlugin")]
    public static extern int RegisterKill(float now);

    [DllImport("InvadersPlugin")]
    public static extern void ResetCombo();

    // Seconds between formation steps.
    [DllImport("InvadersPlugin")]
    public static extern float GetMarchDelay(int wave, int aliensLeft, int aliensTotal);

    // Seconds between alien shots.
    [DllImport("InvadersPlugin")]
    public static extern float GetFireDelay(int wave);
}
