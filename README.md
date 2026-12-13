# Penyelidik Garis

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/Raffyadika/FP_PBO_F_KELOMPOK11/releases/download/v1.0/terbit.zip

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Muhammad Raffy Adika Putra Riyanto | 5025251229 | Raffyadika |
| Kezia Livina | 5025251207 | piZIAhut |
| Aghazy Setyo Nugroho | 5025251255 | AghazySky |

## Ide dan pembeda

- Ide dalam satu kalimat: Aplikasi latihan untuk siswa SMP kelas 8 yang kesulitan menghitung gradien, tempat pemain menyelidiki garis "tersembunyi" dari dua titik atau gambar garis, menghitung naik (selisih y), maju (selisih x), dan gradiennya, lalu membuktikan hasilnya lewat prediksi titik berikutnya.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Alat peraga bebas seperti Desmos hanya memperlihatkan garis yang digeser. Penyelidik Garis memecah perhitungan menjadi langkah naik, maju, lalu gradien, memberi penjelasan sesuai jenis kesalahan, dan meminta prediksi titik lain untuk membuktikan hasilnya. Aplikasi berjalan offline di desktop tanpa akun.

## Untuk guru

- Mata pelajaran dan jenjang: Matematika, SMP kelas 8 (gradien dan persamaan garis lurus)
- Tujuan belajar: (1) menentukan naik (selisih y) dan maju (selisih x) dari dua titik atau garis di grid, lalu menghitung gradien = naik : maju; (2) menentukan tanda gradien (positif, negatif, nol) dari arah garis dan menjelaskan alasannya; (3) memakai gradien untuk memprediksi titik lain pada garis yang sama.
- Cakupan materi (dan sumber rujukannya): gradien dari dua titik dan dari garis di grid, tanda gradien, dan prediksi titik pada garis. Sumber rujukan: TULIS_DI_SINI
- Cara menjalankan dan memakai: unduh paket rilis (tautan di bagian Tautan), ekstrak zip, lalu jalankan `Aplikasi.exe`. Pilih Level 1, lihat soal di grid, isi naik (selisih y), maju (selisih x), dan gradien, lalu tekan "Periksa". Setelah benar, jawab tantangan prediksi (tinggi garis di x tertentu). Level berikutnya terbuka setelah satu level selesai, dan progres tersimpan otomatis di komputer yang sama. Bila garis tegak, tulis gradiennya: tak terdefinisi.

## Rancangan

Proyek `Logika` berisi seluruh logika tanpa tampilan; proyek `Aplikasi` hanya berisi form dan penyimpanan berkas. Pola yang dipakai: Strategy untuk penjelasan kesalahan (`IPenjelasKesalahan`: kesalahan baru ditambahkan dengan kelas baru tanpa mengubah kelas lain), dependency injection untuk penyimpanan dan penjelas (lewat konstruktor), dan `PencatatProgres` yang menyimpan perubahan progres satu kali saat `Dispose`.

```mermaid
classDiagram
    class Pecahan
    class Titik
    class Garis
    class Jawaban
    class PembacaJawaban {
        <<static>>
    }
    class HasilPeriksa
    class Soal {
        <<abstract>>
    }
    class SoalDuaTitik
    class SoalGarisGrid
    class IPenjelasKesalahan {
        <<interface>>
    }
    class PenjelasSelisihTertukar
    class PenjelasPenjumlahan
    class PenjelasTandaNegatif
    class PenjelasGradienBukanHasilBagi
    class Level
    class BankSoal {
        <<static>>
    }
    class ProgresPemain
    class RepositoriProgres
    class PencatatProgres {
        <<IDisposable>>
    }
    class SesiLatihan
    class HasilLevel
    class IPenyimpanan {
        <<interface>>
    }
    class PenyimpananMemori
    class PenyimpananBerkas
    class FormUtama
    class FormBelajar
    class FormHasil
    class PanelGrid
    Garis *-- Titik
    Soal *-- Garis
    Level *-- Soal
    Soal <|-- SoalDuaTitik
    Soal <|-- SoalGarisGrid
    IPenjelasKesalahan <|.. PenjelasSelisihTertukar
    IPenjelasKesalahan <|.. PenjelasPenjumlahan
    IPenjelasKesalahan <|.. PenjelasTandaNegatif
    IPenjelasKesalahan <|.. PenjelasGradienBukanHasilBagi
    PembacaJawaban ..> Jawaban
    Soal ..> HasilPeriksa
    SesiLatihan --> Level
    SesiLatihan --> ProgresPemain
    SesiLatihan --> RepositoriProgres
    SesiLatihan --> IPenjelasKesalahan
    SesiLatihan ..> PencatatProgres
    SesiLatihan ..> HasilLevel
    RepositoriProgres --> IPenyimpanan
    PencatatProgres --> RepositoriProgres
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananBerkas
    FormUtama ..> FormBelajar
    FormUtama ..> FormHasil
    FormUtama ..> SesiLatihan
    FormBelajar --> SesiLatihan
    FormBelajar --> PanelGrid
```

| ID | Butir | Kelas dan berkas yang memenuhi |
|---|---|---|
| K1 | Enkapsulasi | `Titik`, `Garis`, `Pecahan`, `Level`, `ProgresPemain`: tanpa field public, validasi di konstruktor (`ArgumentException` dan turunannya), `private set` pada `ProgresPemain.LevelTerbuka`, koleksi dibuka sebagai `IReadOnlyList` atau `IReadOnlyDictionary` |
| K2 | Komposisi dan pewarisan | `Soal` diwarisi `SoalDuaTitik` dan `SoalGarisGrid` (`: base(...)`); komposisi `Garis` memiliki `Titik`, `Soal` memiliki `Garis`, `Level` memiliki `Soal` |
| K3 | Polimorfisme | `Soal.Pertanyaan`, `GarisTerlihatSejakAwal`, `KoordinatTerlihat`, dan `PembukaPenjelasan` bersifat abstract dan di-override; dipakai lewat tipe `Soal` oleh `Level`, `SesiLatihan`, dan `PanelGrid`; `ToString()` di-override |
| K4 | Abstract class, interface, DI | `Soal` (anggota abstract dan konkret); `IPenjelasKesalahan` (4 implementasi) dan `IPenyimpanan` (2 implementasi); DI lewat konstruktor pada `SesiLatihan` dan `RepositoriProgres` |
| K5 | Exception dan life cycle | `JawabanTidakValidException`, `ProgresRusakException`; `try/catch/finally` pada `SesiLatihan.KirimJawaban`, `RepositoriProgres.MuatAtauBaru`, `PencatatProgres.Dispose`; `PencatatProgres : IDisposable` dipakai dengan `using` di `SesiLatihan`; konstruktor berantai pada `Titik`, `Garis`, `Pecahan`, `ProgresPemain` |
| K6 | Event | `SesiLatihan.JawabanDiperiksa`, `PrediksiDiperiksa`, `SoalBerganti`, `SkorBerubah`, `LevelSelesai`; langganan `+=` di `FormBelajar` |
| K7 | Logika murni | Proyek `Logika` tidak merujuk WinForms atau kelas gambar; tampilan, berkas, dan penyimpanan lewat `IPenyimpanan` yang diimplementasikan di proyek `Aplikasi` |
## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1 | Ide, sasaran, dan isi | sebagian | 3 level dan 36 soal; sumber rujukan belum dicantumkan |
| P2 | Pedagogi | sebagian | Umpan balik per jenis kesalahan, skor, dan bintang sudah ada; belum diuji pada pengguna |
| P3 | Dapat dijalankan | belum | Belum diuji di komputer Windows lain dan paket rilis belum dibuat |
| P4 | Progres tersimpan | sebagian | Progres tersimpan ke berkas JSON di %AppData%; belum diuji tutup lalu buka lagi di Windows |
| P5 | Privasi dan etika | sebagian | Tidak ada data pribadi, jaringan, akun, iklan, atau gambar dan suara luar |
| P6 | Uji coba pengguna | belum | Uji coba pada minimal 3 pengguna belum dilakukan |
| P7 | Panduan singkat | belum | Bagian "Untuk guru" belum lengkap (sumber rujukan dan tautan paket rilis) |
| K1-K7 | Rancangan OOP | selesai | Lihat peta K1-K7 di bagian Rancangan |

## Yang belum selesai

Uji coba pada minimal 3 pengguna dan perbaikannya, paket rilis dan tautannya, sumber rujukan materi, serta pengujian manual di komputer Windows lain.
