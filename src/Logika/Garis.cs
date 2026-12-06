namespace Logika;

/// <summary>
/// Garis lurus yang melalui dua titik. Titik A selalu yang paling kiri (atau yang paling bawah bila garisnya tegak),
/// sehingga "maju" tidak pernah negatif. Kelas ini yang menghitung naik, maju, dan gradien.
/// </summary>
public sealed class Garis
{
    public Titik A { get; }
    public Titik B { get; }

    public Garis(int x1, int y1, int x2, int y2) : this(new Titik(x1, y1), new Titik(x2, y2))
    {
    }

    public Garis(Titik a, Titik b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        if (a.X == b.X && a.Y == b.Y)
            throw new ArgumentException("Dua titik harus berbeda agar membentuk garis.", nameof(b));
        if (a.X > b.X || (a.X == b.X && a.Y > b.Y))
            (a, b) = (b, a);
        A = a;
        B = b;
    }

    /// <summary>Selisih tinggi (y) dari A ke B.</summary>
    public int Naik => B.Y - A.Y;

    /// <summary>Selisih jarak ke kanan (x) dari A ke B.</summary>
    public int Maju => B.X - A.X;

    public bool IsTegak => Maju == 0;

    public bool IsMendatar => Naik == 0;

    /// <summary>Gradien = naik ÷ maju. Bernilai null (tak terdefinisi) bila garisnya tegak.</summary>
    public Pecahan? Gradien => IsTegak ? null : new Pecahan(Naik, Maju);

    /// <summary>Tinggi garis di x tertentu, atau null bila garisnya tegak.</summary>
    public Pecahan? TinggiPada(Pecahan x)
    {
        ArgumentNullException.ThrowIfNull(x);
        var gradien = Gradien;
        if (gradien is null)
            return null;
        return new Pecahan(A.Y) + gradien * (x - new Pecahan(A.X));
    }

    public override string ToString() => $"Garis {A}-{B}";
}
