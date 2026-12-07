namespace Logika;

/// <summary>Soal dengan garis yang sudah tergambar di grid; pemain membaca koordinat A dan B dari grid.</summary>
public sealed class SoalGarisGrid : Soal
{
    public SoalGarisGrid(string kode, int nomorLevel, Garis garis, int? xPrediksi = null)
        : base(kode, nomorLevel, garis, xPrediksi)
    {
    }

    public override string Pertanyaan =>
        "Garis sudah tergambar di grid dan melalui titik A dan B. Baca koordinat A dan B dari grid, lalu tentukan naik, maju, dan gradiennya.";

    public override bool GarisTerlihatSejakAwal => true;

    public override bool KoordinatTerlihat => false;

    protected override string PembukaPenjelasan => $"Dari grid terbaca A{A} dan B{B}.";
}
