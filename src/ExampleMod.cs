namespace ExampleMod;

// Entry point. Prism finds this class by itself (it extends Mod).
// Mod<Config> = settings are loaded/saved and get a settings screen automatically.
public class ExampleMod : Mod<Config> {
    protected override void OnEnable() {
        // Everything created here is cleaned up automatically when the mod is disabled.
        ComboTracker.Start();
        ComboOverlay.Create();
        StatsWindow.Create();
    }

    protected override void OnUpdate() {
        if(Input.GetKeyDown(Settings.ToggleWindowKey)) StatsWindow.Toggle();
    }

    protected override void SettingsChanged() => ComboOverlay.ApplySettings();
}
