using System.Globalization;

namespace Logika;

/// <summary>
/// Bilangan pecahan yang selalu dalam bentuk paling sederhana dan tidak dapat diubah setelah dibuat.
/// Dipakai agar gradien seperti 2/3 dibandingkan secara tepat (tanpa pembulatan desimal).
/// </summary>
public sealed class Pecahan : IEquatable<Pecahan>
{
    public long Pembilang { get; }
    public long Penyebut { get; }

    public Pecahan(long pembilang) : this(pembilang, 1)
    {
    }

    public Pecahan(long pembilang, long penyebut)
    {
        if (penyebut == 0)
            throw new ArgumentException("Penyebut tidak boleh nol.", nameof(penyebut));
        if (penyebut < 0)
        {
            pembilang = -pembilang;
            penyebut = -penyebut;
        }
        var fpb = Fpb(Math.Abs(pembilang), penyebut);
        Pembilang = pembilang / fpb;
        Penyebut = penyebut / fpb;
    }

    public bool Nol => Pembilang == 0;
    public bool Negatif => Pembilang < 0;

    private static long Fpb(long a, long b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }

    public static Pecahan operator +(Pecahan a, Pecahan b) =>
        new(a.Pembilang * b.Penyebut + b.Pembilang * a.Penyebut, a.Penyebut * b.Penyebut);

    public static Pecahan operator -(Pecahan a, Pecahan b) =>
        new(a.Pembilang * b.Penyebut - b.Pembilang * a.Penyebut, a.Penyebut * b.Penyebut);

    public static Pecahan operator -(Pecahan a) => new(-a.Pembilang, a.Penyebut);

    public static Pecahan operator *(Pecahan a, Pecahan b) =>
        new(a.Pembilang * b.Pembilang, a.Penyebut * b.Penyebut);

    public static Pecahan operator /(Pecahan a, Pecahan b)
    {
        if (b.Nol)
            throw new DivideByZeroException("Pembagian dengan nol.");
        return new Pecahan(a.Pembilang * b.Penyebut, a.Penyebut * b.Pembilang);
    }

    public bool Equals(Pecahan? other) =>
        other is not null && Pembilang == other.Pembilang && Penyebut == other.Penyebut;

    public override bool Equals(object? obj) => Equals(obj as Pecahan);

    public override int GetHashCode() => HashCode.Combine(Pembilang, Penyebut);

    public static bool operator ==(Pecahan? a, Pecahan? b) => a is null ? b is null : a.Equals(b);

    public static bool operator !=(Pecahan? a, Pecahan? b) => !(a == b);

    public override string ToString() =>
        Penyebut == 1
            ? Pembilang.ToString(CultureInfo.InvariantCulture)
            : $"{Pembilang.ToString(CultureInfo.InvariantCulture)}/{Penyebut.ToString(CultureInfo.InvariantCulture)}";
}
