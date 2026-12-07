namespace Logika;

/// <summary>Dilempar bila data progres yang tersimpan rusak atau tidak dapat dibaca.</summary>
public class ProgresRusakException : Exception
{
    public ProgresRusakException(string pesan) : base(pesan)
    {
    }

    public ProgresRusakException(string pesan, Exception penyebab) : base(pesan, penyebab)
    {
    }
}
