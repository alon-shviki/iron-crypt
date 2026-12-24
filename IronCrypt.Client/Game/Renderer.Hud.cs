namespace IronCrypt.Client.Game;

// In-view HUD: crosshair, hit marker, damage direction, minimap and full map. Everything with text is DOM (Components/Hud.razor).
public partial class Renderer
{
    public const int MiniCells = 21;       // minimap shows this many cells across, centered on the player
    public const int MiniScale = 2;        // pixels per cell

    private static readonly uint MapBack = Art.Rgb(10, 8, 12);
    private static readonly uint MapFrame = Art.Rgb(110, 44, 40);

    private void DrawCrosshair(Engine e)
    {
        var cx = W / 2;
        var cy = H / 2;
        var white = Art.Rgb(240, 240, 240);
        // the gap opens with the gun's spread and recoil, so the crosshair shows how loose the next shot is
        var gap = 2 + (int)(e.Gun.Spread * 60 + e.Recoil * 3);
        FillRect(cx - gap - 2, cy, 3, 1, white);
        FillRect(cx + gap, cy, 3, 1, white);
        FillRect(cx, cy - gap - 2, 1, 3, white);
        FillRect(cx, cy + gap, 1, 3, white);

        if (e.HitMarker > 0)
        {
            var color = e.HitWasKill ? Art.Rgb(255, 60, 50) : Art.Rgb(255, 236, 150);
            var len = e.HitWasKill ? 5 : 3;
            for (var i = gap + 2; i < gap + 2 + len; i++)
            {
                FillRect(cx - i, cy - i, 1, 1, color);
                FillRect(cx + i, cy - i, 1, 1, color);
                FillRect(cx - i, cy + i, 1, 1, color);
                FillRect(cx + i, cy + i, 1, 1, color);
            }
        }

        if (e.HurtDirection > 0)
        {
            // an arc around the crosshair pointing at whoever hit you: top = ahead, right = to your right
            var rel = Math.Atan2(e.HurtY - e.Py, e.HurtX - e.Px) - e.Angle;
            var red = Art.Rgb(255, 50, 40);
            for (var a = rel - 0.4; a <= rel + 0.4; a += 0.02)
                for (var r = 38; r < 42; r++)
                    FillRect(cx + (int)Math.Round(Math.Sin(a) * r), cy - (int)Math.Round(Math.Cos(a) * r), 1, 1, red);
        }
    }

    /// <summary>Map color of a cell, or 0 for solid rock (a wall that borders no walkable cell).</summary>
    private static uint MapColor(Level lvl, int x, int y)
    {
        switch (lvl.At(x, y))
        {
            case Cell.Floor: return x == lvl.ExitX && y == lvl.ExitY ? Art.Rgb(60, 220, 110) : Art.Rgb(62, 52, 50);
            case Cell.Door: return Art.Rgb(214, 190, 110);
            case Cell.DoorRed: return Art.Rgb(230, 50, 50);
            case Cell.DoorBlue: return Art.Rgb(70, 130, 250);
        }
        for (var j = -1; j <= 1; j++)
            for (var i = -1; i <= 1; i++)
                if (lvl.At(x + i, y + j) == Cell.Floor) return Art.Rgb(136, 126, 128);
        return 0;
    }

    private void DrawMinimap(Engine e)
    {
        var lvl = e.Level;
        const int Span = MiniCells * MiniScale;
        var ox = W - Span - 4;
        var oy = 4;
        var half = MiniCells / 2;
        FillRect(ox - 1, oy - 1, Span + 2, Span + 2, MapFrame);
        FillRect(ox, oy, Span, Span, MapBack);

        for (var j = 0; j < MiniCells; j++)
        {
            for (var i = 0; i < MiniCells; i++)
            {
                var gx = (int)e.Px + i - half;
                var gy = (int)e.Py + j - half;
                var color = MapColor(lvl, gx, gy);
                if (color == 0) continue;
                FillRect(ox + i * MiniScale, oy + j * MiniScale, MiniScale, MiniScale, color);
                if (lvl.InBounds(gx, gy)) lvl.Seen[gy * lvl.W + gx] = true; // the full map remembers whatever the minimap showed
            }
        }
        DrawMapPlayer(e, ox + half * MiniScale, oy + half * MiniScale, MiniScale);
    }

    private void DrawFullMap(Engine e)
    {
        var lvl = e.Level;
        for (var i = 0; i < Fb.Length; i++) Fb[i] = 0xFF000000u | ((Fb[i] >> 2) & 0x3F3F3Fu); // quarter brightness, all channels at once
        var s = Math.Max(1, Math.Min((W - 12) / lvl.W, (H - 12) / lvl.H));
        var ox = (W - lvl.W * s) / 2;
        var oy = (H - lvl.H * s) / 2;
        FillRect(ox - 2, oy - 2, lvl.W * s + 4, lvl.H * s + 4, MapFrame);
        FillRect(ox - 1, oy - 1, lvl.W * s + 2, lvl.H * s + 2, MapBack);
        for (var y = 0; y < lvl.H; y++)
        {
            for (var x = 0; x < lvl.W; x++)
            {
                if (!lvl.Seen[y * lvl.W + x]) continue;
                var color = MapColor(lvl, x, y);
                if (color != 0) FillRect(ox + x * s, oy + y * s, s, s, color);
            }
        }
        DrawMapPlayer(e, ox + (int)e.Px * s, oy + (int)e.Py * s, s);
    }

    /// <summary>White dot, plus a yellow one showing where the player faces.</summary>
    private void DrawMapPlayer(Engine e, int x, int y, int s)
    {
        FillRect(x, y, s, s, Art.Rgb(255, 255, 255));
        FillRect(x + (int)Math.Round(Math.Cos(e.Angle) * (s + 1)), y + (int)Math.Round(Math.Sin(e.Angle) * (s + 1)), s, s, Art.Rgb(250, 204, 21));
    }
}
