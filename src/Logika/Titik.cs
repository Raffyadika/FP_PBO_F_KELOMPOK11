namespace Logika;

/// <summary>Satu titik di bidang koordinat. Tidak dapat diubah setelah dibuat (enkapsulasi).</summary>
public sealed class Titik
{
    /// <summary>Batas nilai mutlak koordinat agar perhitungan tetap aman.</summary>
    public const int BatasKoordinat = 1000;

    public int X { get; }
    public int Y { get; }

    public Titik() : this(0, 0)
    {
    }

    public Titik(int x, int y)
    {
        if (Math.Abs(x) > BatasKoordinat)
            throw new ArgumentOutOfRangeException(nameof(x), $"Koordinat x harus antara -{BatasKoordinat} dan {BatasKoordinat}.");
        if (Math.Abs(y) > BatasKoordinat)
            throw new ArgumentOutOfRangeException(nameof(y), $"Koordinat y harus antara -{BatasKoordinat} dan {BatasKoordinat}.");
        X = x;
        Y = y;
    }

    public override string ToString() => $"({X}, {Y})";
}
