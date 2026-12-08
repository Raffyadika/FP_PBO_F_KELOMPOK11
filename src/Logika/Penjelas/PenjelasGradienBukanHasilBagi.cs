namespace Logika;

public class PenjelasGradienBukanHasilBagi : IPenjelasKesalahan
{
    public string Judul => "Gradien bukan hasil naik \u00f7 maju";

    public bool Cocok(Soal soal, Jawaban jawaban) =>
        jawaban.Naik == new Pecahan(soal.Garis.Naik)
        && jawaban.Maju == new Pecahan(soal.Garis.Maju)
        && jawaban.Gradien != soal.Garis.Gradien;

    public string Jelaskan(Soal soal, Jawaban jawaban) =>
        soal.Garis.IsTegak
            ? "Naik dan maju sudah benar. Karena maju = 0, pembagian tidak bisa dilakukan, jadi gradiennya tak terdefinisi (tulis: tak terdefinisi)."
            : $"Naik dan maju sudah benar. Gradien = naik \u00f7 maju = {soal.Garis.Naik} \u00f7 {soal.Garis.Maju}.";
}
