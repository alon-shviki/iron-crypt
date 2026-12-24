namespace IronCrypt.Client.Game;

/// <summary>Numbers for the summary screens. Shots counts trigger pulls; Hits counts the pulls (or blasts) that hurt something.</summary>
public readonly record struct RunStats(int Kills, int Score, int Tricks, int Shots, int Hits, int Headshots, double Time)
{
    public int Accuracy => Shots == 0 ? 0 : Math.Min(100, Hits * 100 / Shots);

    public static RunStats operator -(RunStats a, RunStats b) => new(a.Kills - b.Kills, a.Score - b.Score, a.Tricks - b.Tricks,
        a.Shots - b.Shots, a.Hits - b.Hits, a.Headshots - b.Headshots, a.Time - b.Time);
}

public class FeedLine
{
    public int Id;
    public string Text = "";
    public double Left; // seconds until it disappears
}

// What the HUD and the summary screens read: run statistics, the event feed, hit marker, damage direction, objective.
public partial class Engine
{
    public const int FeedMax = 4;
    public const double FeedTime = 3.5;
    public const double HitMarkerTime = 0.12, KillMarkerTime = 0.28;
    public const double HurtDirectionTime = 1.0;

    public int Shots, Hits, Headshots;
    public double RunTime;
    public double HitMarker;             // seconds the marker stays up
    public bool HitWasKill;
    public string HurtBy = "";           // last thing that hurt the player — the cause of death once Dead
    public double HurtX, HurtY;          // where that came from
    public double HurtDirection;         // seconds left of the direction indicator
    public readonly List<FeedLine> Feed = new();
    public int FeedVersion;              // bumps on every change, so the page knows when to redraw

    private RunStats _levelStart;
    private bool _shotHit;
    private int _feedId;

    public RunStats Run => new(Kills, Score, Tricks, Shots, Hits, Headshots, RunTime);
    public RunStats ThisLevel => Run - _levelStart;

    /// <summary>What to do next. The blue door always guards the red key, so blue comes first.</summary>
    public string Objective
    {
        get
        {
            foreach (var p in Pickups)
                if (p.Kind == PickupKind.KeyBlue) return "Find the blue key";
            foreach (var p in Pickups)
                if (p.Kind == PickupKind.KeyRed) return "Find the red key";
            return "Reach the exit";
        }
    }

    private static string NameOf(Enemy en) => $"a {en.Kind}";

    private void ResetStats()
    {
        Shots = Hits = Headshots = 0;
        RunTime = HitMarker = HurtDirection = 0;
        HurtBy = "";
    }

    /// <summary>Minor news (pickups, kills) goes to the feed; Say() is for what the player must notice.</summary>
    private void Log(string text)
    {
        if (Feed.Count >= FeedMax) Feed.RemoveAt(0);
        Feed.Add(new FeedLine { Id = ++_feedId, Text = text, Left = FeedTime });
        FeedVersion++;
    }

    private void TickFeed(double dt)
    {
        HitMarker -= dt;
        HurtDirection -= dt;
        foreach (var line in Feed) line.Left -= dt;
        if (Feed.RemoveAll(static l => l.Left <= 0) > 0) FeedVersion++;
    }

    private void MarkHit(bool kill)
    {
        // a kill marker is never downgraded by the next pellet
        if (kill || !HitWasKill || HitMarker <= 0)
        {
            HitWasKill = kill;
            HitMarker = kill ? KillMarkerTime : HitMarkerTime;
        }
        if (_shotHit) return;
        _shotHit = true;
        Hits++;
    }
}
