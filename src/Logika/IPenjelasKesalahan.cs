namespace Logika;

/// <summary>
/// Satu cara mengenali dan menjelaskan satu jenis kesalahan (pola Strategy). Jenis kesalahan baru
/// ditambahkan dengan membuat kelas baru, tanpa mengubah kelas lain.
/// </summary>
public interface IPenjelasKesalahan
{
    /// <summary>Nama singkat kesalahan, dipakai di ringkasan hasil.</summary>
    string Judul { get; }

    /// <summary>True bila jawaban yang salah itu cocok dengan jenis kesalahan ini.</summary>
    bool Cocok(Soal soal, Jawaban jawaban);

    /// <summary>Penjelasan singkat dan ramah untuk pemain.</summary>
    string Jelaskan(Soal soal, Jawaban jawaban);
}
