namespace Logika;

public class PenjelasSelisihTertukar : IPenjelasKesalahan
{
    public string Judul => "Naik dan maju tertukar";

    public bool Cocok(Soal soal, Jawaban jawaban)
    {
        var naik = new Pecahan(soal.Garis.Naik);
        var maju = new Pecahan(soal.Garis.Maju);
        if (naik.Nol || maju.Nol || naik == maju)
            return false;

        var tertukar = jawaban.Naik == maju && jawaban.Maju == naik;
        var gradienTerbalik = jawaban.Gradien is not null && jawaban.Gradien == maju / naik;
        return tertukar || gradienTerbalik;
    }

    public string Jelaskan(Soal soal, Jawaban jawaban) =>
        "Naik dan maju tertukar. Naik adalah selisih tinggi (y), maju adalah selisih jarak ke kanan (x). Gradien = naik \u00f7 maju.";
}
