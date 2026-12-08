namespace Logika;
public class PenjelasTandaNegatif : IPenjelasKesalahan
{
    public string Judul => "Tanda positif atau negatif keliru";

    public bool Cocok(Soal soal, Jawaban jawaban)
    {
        if (soal.Garis.Naik == 0)
            return false;

        var naik = new Pecahan(soal.Garis.Naik);
        var gradien = soal.Garis.Gradien;
        var naikBerbeda = jawaban.Naik == -naik;
        var gradienBerbeda = gradien is not null && jawaban.Gradien is not null && jawaban.Gradien == -gradien;
        return naikBerbeda || gradienBerbeda;
    }

    public string Jelaskan(Soal soal, Jawaban jawaban) =>
        soal.Garis.Naik < 0
            ? "Perhatikan tandanya. Garis ini turun ke kanan, jadi naik dan gradiennya negatif."
            : "Perhatikan tandanya. Garis ini naik ke kanan, jadi naik dan gradiennya positif.";
}
