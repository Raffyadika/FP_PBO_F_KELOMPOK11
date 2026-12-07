using System.Globalization;
using System.Text.RegularExpressions;

namespace Logika;

/// <summary>
/// Mengubah teks dari kotak isian menjadi angka. Menerima bilangan bulat (4, -3), desimal (0,5 atau 0.5),
/// dan pecahan (2/3). Khusus gradien, juga menerima "tak terdefinisi".
/// </summary>
public static class PembacaJawaban
{
    private static readonly Regex PolaDesimal = new(@"^[+-]?\d{1,9}([.]\d{1,4})?$", RegexOptions.Compiled);
    private static readonly Regex PolaBulat = new(@"^[+-]?\d{1,9}$", RegexOptions.Compiled);

    public static Jawaban Baca(string? naik, string? maju, string? gradien) =>
        new(BacaPecahan(naik, "naik"), BacaPecahan(maju, "maju"), BacaGradien(gradien));

    /// <summary>Membaca gradien; mengembalikan null bila pemain menulis "tak terdefinisi".</summary>
    public static Pecahan? BacaGradien(string? teks)
    {
        var bersih = Bersihkan(teks);
        if (bersih is "takterdefinisi" or "tidakterdefinisi")
            return null;
        return BacaPecahan(teks, "gradien");
    }

    public static Pecahan BacaPecahan(string? teks, string namaIsian)
    {
        var s = Bersihkan(teks);
        if (s.Length == 0)
            throw new JawabanTidakValidException($"Isian {namaIsian} masih kosong.");

        var garisMiring = s.IndexOf('/');
        if (garisMiring >= 0)
        {
            var atas = s[..garisMiring];
            var bawah = s[(garisMiring + 1)..];
            if (!PolaBulat.IsMatch(atas) || !PolaBulat.IsMatch(bawah))
                throw TidakValid(namaIsian);
            var penyebut = long.Parse(bawah, CultureInfo.InvariantCulture);
            if (penyebut == 0)
                throw new JawabanTidakValidException($"Pada isian {namaIsian}, penyebut pecahan tidak boleh 0.");
            return new Pecahan(long.Parse(atas, CultureInfo.InvariantCulture), penyebut);
        }

        if (!PolaDesimal.IsMatch(s))
            throw TidakValid(namaIsian);

        var titik = s.IndexOf('.');
        if (titik < 0)
            return new Pecahan(long.Parse(s, CultureInfo.InvariantCulture));

        var digitBelakang = s.Length - titik - 1;
        var pembilang = long.Parse(s.Remove(titik, 1), CultureInfo.InvariantCulture);
        var penyebutDesimal = (long)Math.Pow(10, digitBelakang);
        return new Pecahan(pembilang, penyebutDesimal);
    }

    private static string Bersihkan(string? teks) =>
        (teks ?? "").Trim().Replace(" ", "").Replace('\u2212', '-').Replace(',', '.').ToLowerInvariant();

    private static JawabanTidakValidException TidakValid(string namaIsian) =>
        new($"Isian {namaIsian} harus berupa angka, misalnya 4, -3, 2/3, atau 0,5.");
}
