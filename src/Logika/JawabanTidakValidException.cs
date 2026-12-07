namespace Logika;

/// <summary>Dilempar bila isian pemain kosong atau bukan angka yang dapat dibaca.</summary>
public class JawabanTidakValidException : FormatException
{
    public JawabanTidakValidException(string pesan) : base(pesan)
    {
    }
}
