namespace IronCrypt.Client.Game;

// Art for the DOM side of the UI: the title logo and an icon for the one gun that is never a pickup.
public static partial class Art
{
    /// <summary>Side view of the pistol, to match the other guns' pickup sprites.</summary>
    public static uint[] PistolIcon() => new Painter()
        .Rect(8, 24, 44, 11, Rgb(84, 88, 98)).Rect(8, 24, 44, 3, Rgb(130, 134, 146)) // slide
        .Rect(36, 35, 13, 20, Rgb(124, 78, 40)).Rect(26, 35, 10, 3, Rgb(58, 60, 68)).Rect(26, 38, 3, 6, Rgb(58, 60, 68)) // grip + guard
        .Finish();

    /// <summary>Column-major sprite → the row-major RGBA bytes ImageData wants.</summary>
    public static byte[] ToRgba(uint[] sprite)
    {
        var rows = new uint[sprite.Length];
        for (var x = 0; x < Size; x++)
            for (var y = 0; y < Size; y++) rows[y * Size + x] = sprite[x * Size + y];
        return Bytes(rows);
    }

    private static byte[] Bytes(uint[] rows)
    {
        var bytes = new byte[rows.Length * 4];
        Buffer.BlockCopy(rows, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    // 5x7 letters, one string per row of the whole title
    private static readonly string[] LogoRows =
    {
        "### ####   ###  #   #     #### ####  #   # ####  #####",
        " #  #   # #   # ##  #    #     #   # #   # #   #   #  ",
        " #  #   # #   # ##  #    #     #   #  # #  #   #   #  ",
        " #  ####  #   # # # #    #     ####    #   ####    #  ",
        " #  # #   #   # #  ##    #     # #     #   #       #  ",
        " #  #  #  #   # #  ##    #     #  #    #   #       #  ",
        "### #   #  ###  #   #     #### #   #   #   #       #  ",
    };

    /// <summary>The title, forged from bevelled iron blocks that rust into blood red, with a few drips.</summary>
    public static (byte[] Rgba, int W, int H) Logo()
    {
        const int B = 6;      // pixels per block
        const int Drip = 14;  // room below the letters
        var cols = LogoRows[0].Length;
        var (w, h) = (cols * B, LogoRows.Length * B + Drip);
        var px = new uint[w * h];
        var rnd = new Random(13);
        bool On(int c, int r) => r >= 0 && r < LogoRows.Length && c >= 0 && c < cols && LogoRows[r][c] == '#';

        for (var r = 0; r < LogoRows.Length; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                if (!On(c, r)) continue;
                for (var j = 0; j < B; j++)
                {
                    for (var i = 0; i < B; i++)
                    {
                        var t = (r * B + j) / (LogoRows.Length * B - 1.0); // 0 = top (iron) .. 1 = bottom (blood)
                        var light = rnd.Next(-9, 10);
                        if ((j == 0 && !On(c, r - 1)) || (i == 0 && !On(c - 1, r))) light += 50;
                        if ((j == B - 1 && !On(c, r + 1)) || (i == B - 1 && !On(c + 1, r))) light -= 50;
                        px[(r * B + j) * w + c * B + i] = Rgb((int)(178 + 12 * t) + light, (int)(172 - 142 * t) + light, (int)(176 - 146 * t) + light);
                    }
                }
                if (r != LogoRows.Length - 1 || rnd.Next(4) != 0) continue;
                var len = rnd.Next(4, Drip);
                for (var j = 0; j < len; j++)
                    for (var i = 2; i < (j < len - 3 ? 4 : 3); i++) px[(LogoRows.Length * B + j) * w + c * B + i] = Rgb(170 - j * 4, 22, 22);
            }
        }
        return (Bytes(px), w, h);
    }
}
