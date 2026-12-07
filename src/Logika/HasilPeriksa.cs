namespace Logika;

/// <summary>Hasil pemeriksaan satu jawaban: valid atau tidak, benar atau salah, dan penjelasannya.</summary>
public sealed class HasilPeriksa
{
    /// <summary>False bila isian tidak dapat dibaca (mis. kosong); percobaan itu tidak dihitung.</summary>
    public bool Valid { get; }
    public bool NaikBenar { get; }
    public bool MajuBenar { get; }
    public bool GradienBenar { get; }
    public string Pesan { get; }

    public bool Benar => Valid && NaikBenar && MajuBenar && GradienBenar;

    private HasilPeriksa(bool valid, bool naikBenar, bool majuBenar, bool gradienBenar, string pesan)
    {
        Valid = valid;
        NaikBenar = naikBenar;
        MajuBenar = majuBenar;
        GradienBenar = gradienBenar;
        Pesan = pesan;
    }

    public static HasilPeriksa TidakValid(string pesan) => new(false, false, false, false, pesan);

    public static HasilPeriksa Diperiksa(bool naikBenar, bool majuBenar, bool gradienBenar, string pesan) =>
        new(true, naikBenar, majuBenar, gradienBenar, pesan);

    /// <summary>Hasil untuk tantangan prediksi (hanya satu isian).</summary>
    public static HasilPeriksa DariPrediksi(bool benar, string pesan) => new(true, benar, benar, benar, pesan);

    /// <summary>Salinan dengan pesan yang diganti (mis. setelah ditambah penjelasan kesalahan).</summary>
    public HasilPeriksa DenganPesan(string pesanBaru) => new(Valid, NaikBenar, MajuBenar, GradienBenar, pesanBaru);

    public override string ToString() => $"{(Benar ? "Benar" : Valid ? "Salah" : "Tidak valid")}: {Pesan}";
}
