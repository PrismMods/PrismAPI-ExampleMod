namespace ExampleMod;

// A draggable window built in code — no GameObjects, no prefabs.
public static class StatsWindow {
    static Window window;

    public static void Create() {
        var s = ExampleMod.Settings;
        window = UI.Window("Example Mod");
        window.Text("<b>Live stats</b>");
        window.Text("").Bind(() =>
            $"Combo {ComboTracker.Combo}   Best {ComboTracker.Best}\n" +
            $"X-Acc {Game.XAccuracy:P2}   Tile {Game.Floor}/{Game.FloorCount}");
        window.Space(4);
        window.Toggle("Show combo", () => s.ShowCombo, v => s.ShowCombo = v);
        window.Slider("Size", 16, 120, () => s.Size, v => { s.Size = (int)v; ComboOverlay.ApplySettings(); }, wholeNumbers: true);
        window.Row(r => {
            r.Button("Reset best", ComboTracker.ResetBest);
            r.Button("Close", Toggle);
        });
        window.Hide();
    }

    public static void Toggle() {
        if(window.Visible) window.FadeOut(0.15f);
        else window.FadeIn(0.15f);
    }
}
