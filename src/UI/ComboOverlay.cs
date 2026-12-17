namespace ExampleMod;

// The big combo number in the corner + its animations.
public static class ComboOverlay {
    static Label label;

    public static void Create() {
        label = UI.Text("").At(Anchor.TopRight, -40, -40).Outline();
        label.Bind(() => ExampleMod.Settings.ShowCombo && Game.InLevel ? $"<b>{ComboTracker.Combo}</b>x" : "");
        ApplySettings();

        ComboTracker.Increased += () => label.Pop(1.15f, 0.15f);
        ComboTracker.Broken += () => {
            label.Shake(16, 0.35f);
            label.ColorTo(Color.red, 0.05f).Then(() => label.ColorTo(ExampleMod.Settings.Color, 0.4f));
        };
    }

    public static void ApplySettings() {
        if(label == null || !label.Alive) return;
        label.Tmp.fontSize = ExampleMod.Settings.Size;
        label.Color = ExampleMod.Settings.Color;
    }
}
