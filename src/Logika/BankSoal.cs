namespace Logika;

/// <summary>
/// Isi pembelajaran: tiga level dengan 12 soal masing-masing (36 butir). Soal dibuat bergantian antara
/// <see cref="SoalDuaTitik"/> dan <see cref="SoalGarisGrid"/>. Tantangan prediksi dipilih otomatis: x terdekat
/// dari titik B (di dalam grid 0-10) yang membuat tinggi garis berupa bilangan bulat di dalam grid.
/// </summary>
public static class BankSoal
{
    public const int UkuranGrid = 10;

    // Setiap baris: x1, y1, x2, y2.
    private static readonly int[][] Level1 =
    {
        new[] { 1, 2, 3, 6 }, new[] { 0, 0, 2, 2 }, new[] { 2, 1, 5, 4 }, new[] { 1, 1, 3, 7 },
        new[] { 0, 3, 2, 7 }, new[] { 3, 2, 5, 6 }, new[] { 1, 0, 4, 3 }, new[] { 2, 2, 4, 8 },
        new[] { 0, 1, 3, 4 }, new[] { 4, 1, 6, 5 }, new[] { 3, 0, 6, 3 }, new[] { 1, 1, 3, 9 },
    };

    private static readonly int[][] Level2 =
    {
        new[] { 1, 8, 3, 4 }, new[] { 0, 9, 3, 3 }, new[] { 2, 7, 5, 4 }, new[] { 1, 1, 5, 3 },
        new[] { 1, 2, 4, 4 }, new[] { 2, 1, 6, 4 }, new[] { 0, 6, 2, 5 }, new[] { 3, 8, 6, 2 },
        new[] { 1, 3, 3, 4 }, new[] { 2, 2, 5, 4 }, new[] { 4, 9, 6, 3 }, new[] { 0, 0, 5, 3 },
    };

    private static readonly int[][] Level3 =
    {
        new[] { 1, 4, 6, 4 }, new[] { 3, 1, 3, 7 }, new[] { 0, 7, 4, 4 }, new[] { 2, 8, 5, 4 },
        new[] { 0, 3, 5, 3 }, new[] { 6, 2, 6, 9 }, new[] { 1, 9, 5, 3 }, new[] { 2, 0, 8, 3 },
        new[] { 0, 6, 5, 3 }, new[] { 1, 2, 3, 8 }, new[] { 2, 9, 5, 3 }, new[] { 7, 1, 7, 8 },
    };

    public static IReadOnlyList<Level> BuatSemuaLevel() => new List<Level>
    {
        BuatLevel(1, "Gradien positif", Level1),
        BuatLevel(2, "Gradien negatif dan pecahan", Level2),
        BuatLevel(3, "Garis mendatar, tegak, dan campuran", Level3),
    };

    private static Level BuatLevel(int nomor, string judul, int[][] data)
    {
        var soal = new List<Soal>();
        for (var i = 0; i < data.Length; i++)
        {
            var d = data[i];
            var garis = new Garis(d[0], d[1], d[2], d[3]);
            var kode = $"L{nomor}-{i + 1:00}";
            var x = CariXPrediksi(garis);
            soal.Add(i % 2 == 0
                ? new SoalDuaTitik(kode, nomor, garis, x)
                : new SoalGarisGrid(kode, nomor, garis, x));
        }
        return new Level(nomor, judul, soal);
    }

    /// <summary>
    /// x untuk prediksi: dicari di kanan B, lalu di kiri A, lalu di antara A dan B, yang memberi tinggi bulat
    /// di dalam grid. Bernilai null bila tidak ada (misalnya garis tegak).
    /// </summary>
    private static int? CariXPrediksi(Garis garis)
    {
        if (garis.IsTegak)
            return null;

        var kandidat = Enumerable.Range(garis.B.X + 1, UkuranGrid - garis.B.X)
            .Concat(Enumerable.Range(0, garis.A.X).Reverse())
            .Concat(Enumerable.Range(garis.A.X + 1, Math.Max(0, garis.B.X - garis.A.X - 1)));
        foreach (var x in kandidat)
        {
            var tinggi = garis.TinggiPada(new Pecahan(x));
            if (tinggi is not null && tinggi.Penyebut == 1 && tinggi.Pembilang >= 0 && tinggi.Pembilang <= UkuranGrid)
                return x;
        }
        return null;
    }
}
