namespace Logika;

/// <summary>
/// Jawaban pemain untuk satu soal: naik, maju, dan gradien. Gradien bernilai null bila pemain
/// menyatakan "tak terdefinisi".
/// </summary>
public sealed class Jawaban
{
    public Pecahan Naik { get; }
    public Pecahan Maju { get; }
    public Pecahan? Gradien { get; }

    public Jawaban(Pecahan naik, Pecahan maju, Pecahan? gradien)
    {
        ArgumentNullException.ThrowIfNull(naik);
        ArgumentNullException.ThrowIfNull(maju);
        Naik = naik;
        Maju = maju;
        Gradien = gradien;
    }

    public override string ToString() =>
        $"naik = {Naik}, maju = {Maju}, gradien = {(Gradien is null ? "tak terdefinisi" : Gradien.ToString())}";
}
