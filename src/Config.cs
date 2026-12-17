namespace ExampleMod;

// Public fields = settings. Saved to Settings.json, shown on the settings screen
// (UMM: Ctrl+F10 mod panel, MelonLoader: Prism's Ctrl+F10 window).
public class Config {
    [Header("Overlay")]
    public bool ShowCombo = true;
    [Range(16, 120)] public int Size = 56;
    public Color Color = Color.white;

    [Header("Rules")]
    [Tooltip("Break the combo on Early/Late too, not just misses")]
    public bool StrictMode = false;

    [Header("Keys")]
    [Label("Stats window key")]
    public KeyCode ToggleWindowKey = KeyCode.F7;
}
