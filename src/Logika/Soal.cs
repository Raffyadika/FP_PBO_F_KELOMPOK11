namespace Logika;

/// <summary>
/// Dasar semua jenis soal. Setiap soal memiliki sebuah <see cref="Garis"/> (komposisi). Cara soal ditampilkan
/// (garis terlihat sejak awal atau tidak, koordinat tertulis atau tidak) ditentukan turunannya (polimorfisme),
/// sedangkan cara memeriksa jawaban sama untuk semua jenis soal.
/// </summary>
public abstract class Soal
{
    public string Kode { get; }
    public int NomorLevel { get; }
    public Garis Garis { get; }

    /// <summary>Nilai x untuk tantangan prediksi; null bila soal ini tidak memiliki prediksi.</summary>
    public int? XPrediksi { get; }

    protected Soal(string kode, int nomorLevel, Garis garis, int? xPrediksi = null)
    {
        if (string.IsNullOrWhiteSpace(kode))
            throw new ArgumentException("Kode soal tidak boleh kosong.", nameof(kode));
        if (nomorLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level minimal 1.");
        ArgumentNullException.ThrowIfNull(garis);
        if (xPrediksi is not null && garis.IsTegak)
            throw new ArgumentException("Garis tegak tidak dapat diprediksi.", nameof(xPrediksi));

        Kode = kode;
        NomorLevel = nomorLevel;
        Garis = garis;
        XPrediksi = xPrediksi;
    }

    public Titik A => Garis.A;
    public Titik B => Garis.B;

    public bool PunyaPrediksi => XPrediksi is not null;

    /// <summary>Poin maksimal soal ini: 10 untuk naik/maju/gradien, ditambah 5 bila ada prediksi.</summary>
    public int PoinMaksimal => PunyaPrediksi ? 15 : 10;

    /// <summary>Tinggi garis di <see cref="XPrediksi"/>, atau null bila tidak ada prediksi.</summary>
    public Pecahan? TinggiPrediksi => XPrediksi is int x ? Garis.TinggiPada(new Pecahan(x)) : null;

    /// <summary>Kalimat soal yang ditampilkan kepada pemain.</summary>
    public abstract string Pertanyaan { get; }

    /// <summary>True bila garis sudah tergambar di grid sebelum pemain menjawab.</summary>
    public abstract bool GarisTerlihatSejakAwal { get; }

    /// <summary>True bila koordinat titik A dan B ditulis di layar (bukan harus dibaca dari grid).</summary>
    public abstract bool KoordinatTerlihat { get; }

    /// <summary>Kalimat pembuka penjelasan, berbeda untuk tiap jenis soal.</summary>
    protected abstract string PembukaPenjelasan { get; }

    /// <summary>Memeriksa naik, maju, dan gradien. Penjelasan kesalahan ditambahkan oleh pemanggil.</summary>
    public HasilPeriksa Periksa(Jawaban jawaban)
    {
        ArgumentNullException.ThrowIfNull(jawaban);
        var naikBenar = jawaban.Naik == new Pecahan(Garis.Naik);
        var majuBenar = jawaban.Maju == new Pecahan(Garis.Maju);
        var gradienBenar = jawaban.Gradien == Garis.Gradien;
        var benar = naikBenar && majuBenar && gradienBenar;
        return HasilPeriksa.Diperiksa(naikBenar, majuBenar, gradienBenar, benar ? PenjelasanBenar() : "Belum tepat.");
    }

    /// <summary>Memeriksa jawaban tantangan prediksi (tinggi garis di <see cref="XPrediksi"/>).</summary>
    public HasilPeriksa PeriksaPrediksi(Pecahan tinggi)
    {
        ArgumentNullException.ThrowIfNull(tinggi);
        if (XPrediksi is not int x || TinggiPrediksi is not Pecahan benar)
            throw new InvalidOperationException("Soal ini tidak memiliki tantangan prediksi.");

        if (tinggi == benar)
        {
            var dx = x - A.X;
            var dy = Garis.Gradien! * new Pecahan(dx);
            var dyTeks = dy.Negatif ? $"({dy})" : dy.ToString();
            return HasilPeriksa.DariPrediksi(true,
                $"Tepat! Dari A, selisih x = {dx}, jadi naik = {Garis.Gradien} \u00d7 {dx} = {dy}. Tinggi = {A.Y} + {dyTeks} = {benar}.");
        }
        return HasilPeriksa.DariPrediksi(false,
            "Belum tepat. Mulai dari tinggi titik A, lalu tambahkan gradien × selisih x dari A.");
    }

    public string PenjelasanBenar() => $"{PembukaPenjelasan} {RingkasanHitung()}";

    /// <summary>Jawaban lengkap dalam kalimat, ditampilkan bila pemain menyerah setelah beberapa percobaan.</summary>
    public string JawabanLengkap() =>
        $"naik = {Garis.Naik}, maju = {Garis.Maju}, gradien = {(Garis.Gradien is null ? "tak terdefinisi" : Garis.Gradien.ToString())}";

    protected string RingkasanHitung()
    {
        var naik = $"naik = {B.Y} \u2212 {A.Y} = {Garis.Naik}";
        var maju = $"maju = {B.X} \u2212 {A.X} = {Garis.Maju}";
        if (Garis.IsTegak)
            return $"{naik}, {maju}. Karena maju = 0, gradien tidak dapat dihitung (tak terdefinisi): garisnya tegak.";

        var arah = Garis.IsMendatar
            ? "Garis mendatar, gradiennya 0."
            : Garis.Naik > 0
                ? "Garis naik ke kanan, gradiennya positif."
                : "Garis turun ke kanan, gradiennya negatif.";
        return $"{naik}, {maju}. Gradien = naik \u00f7 maju = {Garis.Naik} \u00f7 {Garis.Maju} = {Garis.Gradien}. {arah}";
    }

    public override string ToString() => $"{Kode}: {Pertanyaan}";
}
