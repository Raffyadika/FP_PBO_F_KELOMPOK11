namespace Logika;

/// <summary>Ringkasan satu level yang baru selesai.</summary>
public sealed class HasilLevel
{
    public int NomorLevel { get; }
    public string JudulLevel { get; }
    public int Skor { get; }
    public int SkorMaksimal { get; }
    public int Bintang { get; }
    public bool LevelBerikutnyaBaruTerbuka { get; }

    /// <summary>Jumlah tiap jenis kesalahan pada sesi ini (kunci: judul kesalahan).</summary>
    public IReadOnlyDictionary<string, int> Kesalahan { get; }

    public HasilLevel(int nomorLevel, string judulLevel, int skor, int skorMaksimal, int bintang,
        bool levelBerikutnyaBaruTerbuka, IReadOnlyDictionary<string, int> kesalahan)
    {
        ArgumentNullException.ThrowIfNull(kesalahan);
        NomorLevel = nomorLevel;
        JudulLevel = judulLevel;
        Skor = skor;
        SkorMaksimal = skorMaksimal;
        Bintang = bintang;
        LevelBerikutnyaBaruTerbuka = levelBerikutnyaBaruTerbuka;
        Kesalahan = kesalahan;
    }

    public override string ToString() => $"Level {NomorLevel}: {Skor}/{SkorMaksimal}, {Bintang} bintang";
}
