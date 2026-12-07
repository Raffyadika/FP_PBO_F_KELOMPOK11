namespace Logika;

/// <summary>
/// Mengatur satu sesi latihan pada satu level: soal saat ini, percobaan, skor, dan penyimpanan progres.
/// Kelas ini tidak tahu tampilan; form mengikuti perubahan lewat event (K6).
/// Ketergantungan (progres, repositori, daftar penjelas kesalahan) diberikan lewat konstruktor.
/// </summary>
public sealed class SesiLatihan
{
    public const int BatasPercobaan = 3;
    private const string KesalahanLain = "Kesalahan lain";

    private readonly Level _level;
    private readonly ProgresPemain _progres;
    private readonly RepositoriProgres _repositori;
    private readonly IReadOnlyList<IPenjelasKesalahan> _penjelas;
    private readonly Dictionary<string, int> _kesalahanSesi = new();

    private int _indeks;
    private int _percobaanJawaban;
    private int _percobaanPrediksi;

    public SesiLatihan(Level level, ProgresPemain progres, RepositoriProgres repositori,
        IReadOnlyList<IPenjelasKesalahan> penjelas)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(progres);
        ArgumentNullException.ThrowIfNull(repositori);
        ArgumentNullException.ThrowIfNull(penjelas);
        if (!progres.LevelTerbukaUntuk(level.Nomor))
            throw new InvalidOperationException($"Level {level.Nomor} belum terbuka.");

        _level = level;
        _progres = progres;
        _repositori = repositori;
        _penjelas = penjelas;
        Tahap = TahapSoal.MenungguJawaban;
    }

    public Level Level => _level;
    public Soal SoalSaatIni => _level.DaftarSoal[_indeks];
    public int NomorSoal => _indeks + 1;
    public int JumlahSoal => _level.JumlahSoal;
    public int Skor { get; private set; }
    public TahapSoal Tahap { get; private set; }
    public bool TerakhirSoal => _indeks == _level.JumlahSoal - 1;

    /// <summary>Terjadi setiap kali jawaban naik/maju/gradien diperiksa (termasuk yang tidak valid).</summary>
    public event EventHandler<HasilPeriksa>? JawabanDiperiksa;

    /// <summary>Terjadi setiap kali jawaban prediksi diperiksa.</summary>
    public event EventHandler<HasilPeriksa>? PrediksiDiperiksa;

    /// <summary>Terjadi saat pindah ke soal berikutnya.</summary>
    public event EventHandler? SoalBerganti;

    /// <summary>Terjadi saat skor bertambah; datanya skor terbaru.</summary>
    public event EventHandler<int>? SkorBerubah;

    /// <summary>Terjadi saat semua soal selesai dan progres sudah disimpan.</summary>
    public event EventHandler<HasilLevel>? LevelSelesai;

    /// <summary>Memeriksa jawaban naik, maju, dan gradien dari teks isian.</summary>
    public HasilPeriksa KirimJawaban(string? naik, string? maju, string? gradien)
    {
        if (Tahap != TahapSoal.MenungguJawaban)
            throw new InvalidOperationException("Soal ini tidak sedang menunggu jawaban naik, maju, dan gradien.");

        HasilPeriksa hasil;
        try
        {
            var jawaban = PembacaJawaban.Baca(naik, maju, gradien);
            hasil = SoalSaatIni.Periksa(jawaban);
            _percobaanJawaban++;

            if (hasil.Benar)
            {
                TambahSkor(_percobaanJawaban == 1 ? 10 : 5);
                Tahap = SoalSaatIni.PunyaPrediksi ? TahapSoal.MenungguPrediksi : TahapSoal.SoalSelesai;
            }
            else
            {
                var penjelas = _penjelas.FirstOrDefault(p => p.Cocok(SoalSaatIni, jawaban));
                CatatKesalahan(penjelas?.Judul ?? KesalahanLain);
                var pesan = penjelas?.Jelaskan(SoalSaatIni, jawaban)
                            ?? "Belum tepat. Hitung lagi: naik = yB \u2212 yA, maju = xB \u2212 xA, gradien = naik \u00f7 maju.";
                if (_percobaanJawaban >= BatasPercobaan)
                {
                    pesan += $" Jawaban yang benar: {SoalSaatIni.JawabanLengkap()}.";
                    Tahap = TahapSoal.SoalSelesai;
                }
                hasil = hasil.DenganPesan(pesan);
            }
        }
        catch (JawabanTidakValidException e)
        {
            hasil = HasilPeriksa.TidakValid(e.Message);
        }

        JawabanDiperiksa?.Invoke(this, hasil);
        return hasil;
    }

    /// <summary>Memeriksa jawaban tantangan prediksi dari teks isian.</summary>
    public HasilPeriksa KirimPrediksi(string? tinggi)
    {
        if (Tahap != TahapSoal.MenungguPrediksi)
            throw new InvalidOperationException("Soal ini tidak sedang menunggu jawaban prediksi.");

        HasilPeriksa hasil;
        try
        {
            hasil = SoalSaatIni.PeriksaPrediksi(PembacaJawaban.BacaPecahan(tinggi, "tinggi"));
            _percobaanPrediksi++;

            if (hasil.Benar)
            {
                TambahSkor(_percobaanPrediksi == 1 ? 5 : 2);
                Tahap = TahapSoal.SoalSelesai;
            }
            else if (_percobaanPrediksi >= BatasPercobaan)
            {
                hasil = hasil.DenganPesan($"{hasil.Pesan} Jawaban yang benar: tinggi = {SoalSaatIni.TinggiPrediksi}.");
                Tahap = TahapSoal.SoalSelesai;
            }
        }
        catch (JawabanTidakValidException e)
        {
            hasil = HasilPeriksa.TidakValid(e.Message);
        }

        PrediksiDiperiksa?.Invoke(this, hasil);
        return hasil;
    }

    /// <summary>Pindah ke soal berikutnya, atau menyelesaikan level bila ini soal terakhir.</summary>
    public void LanjutKeSoalBerikutnya()
    {
        if (Tahap != TahapSoal.SoalSelesai)
            throw new InvalidOperationException("Soal ini belum selesai.");

        if (TerakhirSoal)
        {
            SelesaikanLevel();
            return;
        }

        _indeks++;
        _percobaanJawaban = 0;
        _percobaanPrediksi = 0;
        Tahap = TahapSoal.MenungguJawaban;
        SoalBerganti?.Invoke(this, EventArgs.Empty);
    }

    private void SelesaikanLevel()
    {
        var maksimal = _level.SkorMaksimal;
        var bintang = HitungBintang(Skor, maksimal);
        bool terbukaBaru;

        using (var pencatat = new PencatatProgres(_repositori, _progres))
        {
            terbukaBaru = pencatat.CatatHasilLevel(_level.Nomor, Skor, bintang);
            foreach (var (judul, jumlah) in _kesalahanSesi)
                pencatat.CatatKesalahan(judul, jumlah);
        }

        Tahap = TahapSoal.LevelSelesai;
        LevelSelesai?.Invoke(this,
            new HasilLevel(_level.Nomor, _level.Judul, Skor, maksimal, bintang, terbukaBaru,
                new Dictionary<string, int>(_kesalahanSesi)));
    }

    /// <summary>3 bintang untuk skor minimal 80%, 2 bintang untuk minimal 50%, selain itu 1 bintang.</summary>
    public static int HitungBintang(int skor, int skorMaksimal)
    {
        if (skorMaksimal <= 0)
            throw new ArgumentOutOfRangeException(nameof(skorMaksimal));
        if (skor * 100 >= skorMaksimal * 80)
            return 3;
        if (skor * 100 >= skorMaksimal * 50)
            return 2;
        return 1;
    }

    private void TambahSkor(int poin)
    {
        Skor += poin;
        SkorBerubah?.Invoke(this, Skor);
    }

    private void CatatKesalahan(string judul) =>
        _kesalahanSesi[judul] = _kesalahanSesi.GetValueOrDefault(judul, 0) + 1;
}
