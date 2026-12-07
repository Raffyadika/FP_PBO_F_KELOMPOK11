using System.Text.Json;

namespace Logika;

/// <summary>
/// Menyimpan dan memuat <see cref="ProgresPemain"/> lewat <see cref="IPenyimpanan"/>. Kelas ini tidak tahu
/// data disimpan di berkas atau di memori (dependency injection lewat konstruktor).
/// </summary>
public sealed class RepositoriProgres
{
    public const string KunciProgres = "progres-pemain";

    private readonly IPenyimpanan _penyimpanan;
    private readonly int _jumlahLevel;

    public RepositoriProgres(IPenyimpanan penyimpanan, int jumlahLevel)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        if (jumlahLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(jumlahLevel));
        _penyimpanan = penyimpanan;
        _jumlahLevel = jumlahLevel;
    }

    /// <summary>True bila pada pemuatan terakhir data yang tersimpan rusak dan progres dimulai dari awal.</summary>
    public bool ProgresDipulihkan { get; private set; }

    /// <summary>Memuat progres. Bila belum pernah disimpan, mengembalikan progres baru.</summary>
    /// <exception cref="ProgresRusakException">Data yang tersimpan tidak dapat dibaca.</exception>
    public ProgresPemain Muat()
    {
        var teks = _penyimpanan.Muat(KunciProgres);
        if (string.IsNullOrWhiteSpace(teks))
            return new ProgresPemain(_jumlahLevel);

        try
        {
            var data = JsonSerializer.Deserialize<DataProgres>(teks)
                       ?? throw new ProgresRusakException("Data progres kosong.");
            return new ProgresPemain(_jumlahLevel, data.LevelTerbuka, KeInt(data.Bintang), KeInt(data.SkorTerbaik), data.Kesalahan);
        }
        catch (JsonException e)
        {
            throw new ProgresRusakException("Data progres bukan JSON yang valid.", e);
        }
        catch (ArgumentException e)
        {
            throw new ProgresRusakException("Isi data progres tidak valid.", e);
        }

        static Dictionary<int, int>? KeInt(Dictionary<string, int>? sumber)
        {
            if (sumber is null)
                return null;
            var hasil = new Dictionary<int, int>();
            foreach (var (kunci, nilai) in sumber)
            {
                if (!int.TryParse(kunci, out var nomor))
                    throw new ArgumentException($"Kunci level tidak valid: {kunci}.");
                hasil[nomor] = nilai;
            }
            return hasil;
        }
    }

    /// <summary>Memuat progres; bila data rusak, memulai progres baru dan menandai <see cref="ProgresDipulihkan"/>.</summary>
    public ProgresPemain MuatAtauBaru()
    {
        try
        {
            ProgresDipulihkan = false;
            return Muat();
        }
        catch (ProgresRusakException)
        {
            ProgresDipulihkan = true;
            return new ProgresPemain(_jumlahLevel);
        }
    }

    public void Simpan(ProgresPemain progres)
    {
        ArgumentNullException.ThrowIfNull(progres);
        var data = new DataProgres
        {
            LevelTerbuka = progres.LevelTerbuka,
            Bintang = progres.Bintang.ToDictionary(p => p.Key.ToString(), p => p.Value),
            SkorTerbaik = progres.SkorTerbaik.ToDictionary(p => p.Key.ToString(), p => p.Value),
            Kesalahan = progres.Kesalahan.ToDictionary(p => p.Key, p => p.Value),
        };
        _penyimpanan.Simpan(KunciProgres, JsonSerializer.Serialize(data));
    }

    /// <summary>Bentuk data yang ditulis ke JSON (khusus untuk penyimpanan).</summary>
    private sealed class DataProgres
    {
        public int LevelTerbuka { get; set; } = 1;
        public Dictionary<string, int>? Bintang { get; set; }
        public Dictionary<string, int>? SkorTerbaik { get; set; }
        public Dictionary<string, int>? Kesalahan { get; set; }
    }
}
