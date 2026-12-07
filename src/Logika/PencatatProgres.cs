namespace Logika;

/// <summary>
/// Mengumpulkan perubahan progres lalu menyimpannya satu kali saat <see cref="Dispose"/> dipanggil
/// (dipakai dengan <c>using</c>). Contoh life cycle: perubahan baru tersimpan ketika blok <c>using</c> selesai.
/// </summary>
public sealed class PencatatProgres : IDisposable
{
    private readonly RepositoriProgres _repositori;
    private readonly ProgresPemain _progres;
    private bool _selesai;

    public PencatatProgres(RepositoriProgres repositori, ProgresPemain progres)
    {
        ArgumentNullException.ThrowIfNull(repositori);
        ArgumentNullException.ThrowIfNull(progres);
        _repositori = repositori;
        _progres = progres;
    }

    /// <returns>True bila level berikutnya baru saja terbuka.</returns>
    public bool CatatHasilLevel(int nomorLevel, int skor, int bintang)
    {
        CekBelumSelesai();
        return _progres.CatatHasilLevel(nomorLevel, skor, bintang);
    }

    public void CatatKesalahan(string judul, int jumlah)
    {
        CekBelumSelesai();
        _progres.CatatKesalahan(judul, jumlah);
    }

    public void Dispose()
    {
        if (_selesai)
            return;
        try
        {
            _repositori.Simpan(_progres);
        }
        finally
        {
            _selesai = true;
        }
    }

    private void CekBelumSelesai()
    {
        if (_selesai)
            throw new ObjectDisposedException(nameof(PencatatProgres));
    }
}
