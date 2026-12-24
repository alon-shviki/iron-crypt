using System.Text.Json;

namespace IronCrypt.Client.Pages;

public enum SaveState { Guest, Saving, Saved, Failed }

/// <summary>Player preferences, kept as one JSON value in localStorage.</summary>
public class Settings
{
    public const string Key = "ic_settings";

    public int Sensitivity { get; set; } = 100; // percent
    public bool InvertY { get; set; }
    public int SfxVolume { get; set; } = 100;
    public int MusicVolume { get; set; } = 100;
    public bool Effects { get; set; } = true;   // screen shake and strong damage flash
    public bool ShowFps { get; set; }

    public string ToJson() => JsonSerializer.Serialize(this);

    /// <summary>Missing, damaged or out-of-range storage falls back to something playable.</summary>
    public static Settings Parse(string? json)
    {
        Settings s;
        try { s = JsonSerializer.Deserialize<Settings>(json ?? "{}") ?? new(); }
        catch (JsonException) { s = new(); }
        s.Sensitivity = Math.Clamp(s.Sensitivity, 20, 300);
        s.SfxVolume = Math.Clamp(s.SfxVolume, 0, 100);
        s.MusicVolume = Math.Clamp(s.MusicVolume, 0, 100);
        return s;
    }
}
