namespace Logika;

public class PenjelasPenjumlahan : IPenjelasKesalahan
{
    public string Judul => "Koordinat dijumlahkan, bukan dikurangkan";

    public bool Cocok(Soal soal, Jawaban jawaban)
    {
        var jumlahY = new Pecahan(soal.A.Y + soal.B.Y);
        var jumlahX = new Pecahan(soal.A.X + soal.B.X);
        var naik = new Pecahan(soal.Garis.Naik);
        var maju = new Pecahan(soal.Garis.Maju);
        return (jawaban.Naik == jumlahY && jumlahY != naik) || (jawaban.Maju == jumlahX && jumlahX != maju);
    }

    public string Jelaskan(Soal soal, Jawaban jawaban) =>
        $"Naik dan maju dicari dengan selisih (pengurangan), bukan penjumlahan: naik = {soal.B.Y} \u2212 {soal.A.Y} dan maju = {soal.B.X} \u2212 {soal.A.X}.";
}
