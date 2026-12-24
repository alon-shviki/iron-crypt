using IronCrypt.Client.Game;
using Microsoft.JSInterop;

namespace IronCrypt.Client.Pages;

/// <summary>The game's own generated sprites as image URLs, so menus and HUD show exactly what you meet in the crypt.</summary>
public static class Sprites
{
    public static string Logo { get; private set; } = "";
    public static readonly Dictionary<PickupKind, string> Pickups = new();
    public static readonly Dictionary<EnemyKind, string> Enemies = new();
    public static readonly string[] Weapons = new string[Engine.Weapons.Length];

    public static void Load(IJSInProcessRuntime js)
    {
        string Url(uint[] sprite) => js.Invoke<string>("gameInterop.imageUrl", Art.ToRgba(sprite), Art.Size, Art.Size);
        foreach (var kind in Enum.GetValues<PickupKind>()) Pickups[kind] = Url(Art.PickupSprite(kind));
        foreach (var kind in Enum.GetValues<EnemyKind>()) Enemies[kind] = Url(Art.EnemySprite(kind, EnemyFrame.Attack));
        Weapons[0] = Url(Art.PistolIcon());
        Weapons[1] = Pickups[PickupKind.Shotgun];
        Weapons[2] = Pickups[PickupKind.Chaingun];
        Weapons[3] = Pickups[PickupKind.RocketLauncher];
        var (logo, w, h) = Art.Logo();
        Logo = js.Invoke<string>("gameInterop.imageUrl", logo, w, h);
    }
}
