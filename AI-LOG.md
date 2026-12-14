# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: Raffyadika)

### Bagian 1: layar awal dan penghapusan folder Contoh

- Bagian yang dipakai dari AI:
  1. Penghapusan folder `src/Logika/Contoh` sesuai petunjuk di `SOAL.md`.
- Catatan: kode ini belum dikompilasi oleh AI (tidak ada .NET SDK untuk Windows Forms di lingkungan AI).

### Bagian 2: model perhitungan, soal, dan pemeriksaan jawaban (Backend 1)

- Prompt (ringkas): meminta penjelasan fungsi dan cara kerja kelas-kelas Backend 1 di `src/Logika`.
- Bagian yang dipakai dari AI (penjelasan):
  1. `Titik.cs`, `Pecahan.cs`, dan `Garis.cs`: koordinat yang tidak dapat diubah, pecahan yang disederhanakan otomatis, serta perhitungan naik, maju, dan gradien.
  2. `Jawaban.cs`, `PembacaJawaban.cs`, dan `JawabanTidakValidException.cs`: mengubah teks isian menjadi angka atau pecahan dan menolak isian yang tidak valid.
  3. `Soal.cs`, `SoalDuaTitik.cs`, dan `SoalGarisGrid.cs`: abstract class, pewarisan, polimorfisme, dan pemeriksaan jawaban.
  4. `HasilPeriksa.cs` dan `IPenjelasKesalahan.cs`: hasil benar atau salah tiap isian dan kontrak untuk penjelasan kesalahan.

## Anggota 2 (akun GitHub: piZIAhut)

### Bagian 1: Persiapan pengerjaan 
- Prompt (ringkas): cara membuat interface .NET Windows Forms jika memakai MacBook.
- Bagian yang dipakai dari AI (penjelasan):
  1. Penjelasan bahwa Windows Forms tidak bisa dijalankan langsung di macOS.
  2. Opsi menjalankan Windows lewat virtual machine (Parallels atau UTM).
  3. Saran menulis kode di MacBook, lalu menguji di laptop Windows.
- Yang diubah dari hasil AI: Tidak memakai virtual machine, tetapi meminjam laptop Windows.

### Bagian 2: tampilan aplikasi (Frontend)
- Prompt (ringkas):
  1.Cara menjaga desain tetap konsisten dan posisinya sesuai ukuran layar.
  2.Cara menerapkan event handling yang benar.
  3.Cara mengatur posisi level dan bintang agar sesuai contoh.
  4.Cara menggambar grid, perpindahan antar form, serta pengaturan status tombol dan isian.
- Bagian yang dipakai dari AI:
  1.`FormBelajar.cs`, `FormUtama.cs`, dan `PanelGrid.cs`: pembagian layar dengan `TableLayoutPanel`, posisi tengah dengan `Anchor`, teks turun baris lewat `AturLebarTeks`, dan grid yang tetap persegi.
  2.`FormBelajar.cs`, `FormUtama.cs`, dan `FormHasil.cs`: event tombol dengan `Click`, langganan event sesi dengan `+=`, dan pelepasannya di `OnFormClosed`.
  3.`FormUtama.cs` dan `FormHasil.cs`: susunan tombol level, `PerbaruiTombol`, dan method `Bintang`.
  4.`PanelGrid.cs`, `FormUtama.cs`, dan `FormBelajar.cs`: menggambar di `OnPaint`, perpindahan form lewat `MulaiLevel`, dan status tombol serta isian lewat `AturTahap`.



## Anggota 3 (akun GitHub: AghazySky)

### Bagian 1: level, bank soal, progres pemain, dan sesi latihan (Backend 2)

- Prompt (ringkas): membuat kelas Backend 2 di `src/Logika` untuk 3 level soal, penyimpanan progres ke JSON, `IDisposable`, dan pengatur sesi latihan dengan event.
- Bagian yang dipakai dari AI:
  1. `Level.cs` dan `BankSoal.cs` (3 level berisi 36 soal beserta penentuan titik prediksi di grid).
  2. `ProgresPemain.cs`, `ProgresRusakException.cs`, `RepositoriProgres.cs`, dan `PencatatProgres.cs` untuk simpan dan muat progres lewat `IPenyimpanan` saat `Dispose`.
  3. `TahapSoal.cs`, `HasilLevel.cs`, dan `SesiLatihan.cs` untuk mengatur percobaan jawaban, skor, bintang, dan event ke form.
- Yang diubah dari hasil AI: tidak membuat ulang `PenyimpananBerkas.cs` karena sudah ada di kerangka awal, tidak memakai berkas unit test (`*Tests.cs`) karena pengujian dilakukan manual di aplikasi, serta menyesuaikan integrasinya dengan kelas Backend 1.
- Pengujian sendiri (`dotnet run --project src/Aplikasi`): proyek berhasil dijalankan, mencoba mengerjakan soal sampai level selesai untuk mengecek skor, bintang, pembukaan level berikutnya, dan simpanan `progres.json` di `%AppData%`.
