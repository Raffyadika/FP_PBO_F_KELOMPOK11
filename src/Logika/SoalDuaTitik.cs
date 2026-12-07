namespace Logika;

/// <summary>Soal dengan dua titik yang koordinatnya ditulis; garisnya baru muncul setelah jawaban benar.</summary>
public sealed class SoalDuaTitik : Soal
{
    public SoalDuaTitik(string kode, int nomorLevel, Garis garis, int? xPrediksi = null)
        : base(kode, nomorLevel, garis, xPrediksi)
    {
    }

    public override string Pertanyaan =>
        $"Garis melalui titik A{A} dan B{B}. Tentukan naik, maju, dan gradiennya.";

    public override bool GarisTerlihatSejakAwal => false;

    public override bool KoordinatTerlihat => true;

    protected override string PembukaPenjelasan => $"Garis melalui A{A} dan B{B}.";
}
