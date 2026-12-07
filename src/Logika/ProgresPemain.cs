namespace Logika;

/// <summary>
/// Kemajuan pemain: level yang terbuka, bintang dan skor terbaik tiap level, dan jumlah tiap jenis kesalahan.
/// Tidak berisi data pribadi apa pun. Perubahan hanya lewat method yang memvalidasi (enkapsulasi).
/// </summary>
public sealed class ProgresPemain
{
    public const int BintangMaksimal = 3;

    private readonly Dictionary<int, int> _bintang;
    private readonly Dictionary<int, int> _skorTerbaik;
    private readonly Dictionary<string, int> _kesalahan;

    public int JumlahLevel { get; }
    public int LevelTerbuka { get; private set; }

    public IReadOnlyDictionary<int, int> Bintang => _bintang;
    public IReadOnlyDictionary<int, int> SkorTerbaik => _skorTerbaik;
    public IReadOnlyDictionary<string, int> Kesalahan => _kesalahan;

    public ProgresPemain(int jumlahLevel) : this(jumlahLevel, 1, null, null, null)
    {
    }

    public ProgresPemain(
        int jumlahLevel,
        int levelTerbuka,
        IDictionary<int, int>? bintang,
        IDictionary<int, int>? skorTerbaik,
        IDictionary<string, int>? kesalahan)
    {
        if (jumlahLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(jumlahLevel), "Jumlah level minimal 1.");
        if (levelTerbuka < 1 || levelTerbuka > jumlahLevel)
            throw new ArgumentOutOfRangeException(nameof(levelTerbuka), $"Level terbuka harus antara 1 dan {jumlahLevel}.");

        _bintang = bintang is null ? new() : new(bintang);
        _skorTerbaik = skorTerbaik is null ? new() : new(skorTerbaik);
        _kesalahan = kesalahan is null ? new() : new(kesalahan);

        if (_bintang.Any(p => p.Key < 1 || p.Key > jumlahLevel || p.Value < 0 || p.Value > BintangMaksimal))
            throw new ArgumentException("Data bintang tidak valid.", nameof(bintang));
        if (_skorTerbaik.Any(p => p.Key < 1 || p.Key > jumlahLevel || p.Value < 0))
            throw new ArgumentException("Data skor tidak valid.", nameof(skorTerbaik));
        if (_kesalahan.Any(p => string.IsNullOrWhiteSpace(p.Key) || p.Value < 0))
            throw new ArgumentException("Data kesalahan tidak valid.", nameof(kesalahan));

        JumlahLevel = jumlahLevel;
        LevelTerbuka = levelTerbuka;
    }

    public bool LevelTerbukaUntuk(int nomorLevel) => nomorLevel >= 1 && nomorLevel <= LevelTerbuka;

    public int BintangLevel(int nomorLevel) => _bintang.GetValueOrDefault(nomorLevel, 0);

    public int SkorTerbaikLevel(int nomorLevel) => _skorTerbaik.GetValueOrDefault(nomorLevel, 0);

    /// <summary>Mencatat hasil satu level; yang disimpan hanya hasil terbaik. Level berikutnya dibuka.</summary>
    /// <returns>True bila level berikutnya baru saja terbuka.</returns>
    public bool CatatHasilLevel(int nomorLevel, int skor, int bintang)
    {
        if (nomorLevel < 1 || nomorLevel > JumlahLevel)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel));
        if (!LevelTerbukaUntuk(nomorLevel))
            throw new InvalidOperationException($"Level {nomorLevel} belum terbuka.");
        if (skor < 0)
            throw new ArgumentOutOfRangeException(nameof(skor));
        if (bintang < 0 || bintang > BintangMaksimal)
            throw new ArgumentOutOfRangeException(nameof(bintang));

        _skorTerbaik[nomorLevel] = Math.Max(SkorTerbaikLevel(nomorLevel), skor);
        _bintang[nomorLevel] = Math.Max(BintangLevel(nomorLevel), bintang);

        if (nomorLevel == LevelTerbuka && LevelTerbuka < JumlahLevel)
        {
            LevelTerbuka++;
            return true;
        }
        return false;
    }

    public void CatatKesalahan(string judul, int jumlah = 1)
    {
        if (string.IsNullOrWhiteSpace(judul))
            throw new ArgumentException("Judul kesalahan tidak boleh kosong.", nameof(judul));
        if (jumlah < 1)
            throw new ArgumentOutOfRangeException(nameof(jumlah));
        _kesalahan[judul] = _kesalahan.GetValueOrDefault(judul, 0) + jumlah;
    }

    public override string ToString() => $"Level terbuka {LevelTerbuka} dari {JumlahLevel}";
}
