namespace Logika;

/// <summary>Tahap yang sedang dijalani pemain pada soal saat ini.</summary>
public enum TahapSoal
{
    /// <summary>Menunggu jawaban naik, maju, dan gradien.</summary>
    MenungguJawaban,

    /// <summary>Jawaban benar; menunggu jawaban tantangan prediksi.</summary>
    MenungguPrediksi,

    /// <summary>Soal selesai (benar, atau jawabannya sudah diperlihatkan); siap lanjut.</summary>
    SoalSelesai,

    /// <summary>Seluruh soal pada level selesai.</summary>
    LevelSelesai,
}
