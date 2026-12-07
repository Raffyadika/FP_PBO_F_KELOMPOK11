namespace Logika;

/// <summary>Satu tingkat kesulitan: memiliki daftar soal (komposisi).</summary>
public sealed class Level
{
    private readonly List<Soal> _soal;

    public int Nomor { get; }
    public string Judul { get; }

    /// <summary>Daftar soal yang tidak dapat diubah dari luar kelas ini.</summary>
    public IReadOnlyList<Soal> DaftarSoal => _soal;

    public Level(int nomor, string judul, IEnumerable<Soal> soal)
    {
        if (nomor < 1)
            throw new ArgumentOutOfRangeException(nameof(nomor), "Nomor level minimal 1.");
        if (string.IsNullOrWhiteSpace(judul))
            throw new ArgumentException("Judul level tidak boleh kosong.", nameof(judul));
        ArgumentNullException.ThrowIfNull(soal);

        _soal = soal.ToList();
        if (_soal.Count == 0)
            throw new ArgumentException("Level harus memiliki minimal satu soal.", nameof(soal));
        if (_soal.Any(s => s.NomorLevel != nomor))
            throw new ArgumentException($"Semua soal harus berasal dari level {nomor}.", nameof(soal));

        Nomor = nomor;
        Judul = judul;
    }

    public int JumlahSoal => _soal.Count;

    /// <summary>Jumlah poin maksimal seluruh soal; setiap soal menentukan poinnya sendiri.</summary>
    public int SkorMaksimal => _soal.Sum(s => s.PoinMaksimal);

    public override string ToString() => $"Level {Nomor}: {Judul} ({JumlahSoal} soal)";
}
