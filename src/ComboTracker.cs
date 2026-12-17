namespace ExampleMod;

// Game logic only: listens to Prism's game events, no UI here.
public static class ComboTracker {
    public static int Combo { get; private set; }
    public static int Best { get; private set; }

    // Other parts of the mod react to these instead of touching game events themselves.
    public static event Action Increased;
    public static event Action Broken;

    public static void Start() {
        Game.Hit += OnHit;
        Game.LevelStart += Reset;
        Game.Death += Break;
        Game.Complete += () => Log.Info($"Level cleared! Best combo: {Best}");

        // Game.* handlers are removed for you on disable. Our own events aren't,
        // so tell Prism to clear them when this enable-session ends.
        Scope.OnEnd(() => { Increased = null; Broken = null; Combo = 0; });
    }

    public static void ResetBest() => Best = 0;

    static void OnHit(HitInfo hit) {
        bool strict = ExampleMod.Settings.StrictMode;
        if(hit.IsMiss || (strict && !hit.IsPurePerfect)) { Break(); return; }
        if(!hit.IsPerfect) return;
        Combo++;
        Best = Math.Max(Best, Combo);
        Increased?.Invoke();
    }

    static void Reset() => Combo = 0;

    static void Break() {
        if(Combo == 0) return;
        Combo = 0;
        Broken?.Invoke();
    }
}
