namespace ExampleMod;

// Custom patches for things Prism has no ready-made event for.
// Target by "Type.Method" name — no decompiling; if the game renames it, Prism finds the new name.
// Applied when the mod enables, removed when it disables.
public static class PausePatches {
    [Postfix("scrController.TogglePauseGame")]
    static void AfterPause() =>
        Log.Info($"{(Game.Paused ? "Paused" : "Resumed")} at combo {ComboTracker.Combo}");
}
