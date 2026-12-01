# Penyelidik Garis

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): TULIS_DI_SINI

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
- Cara menjalankan dan memakai: TULIS_DI_SINI (diisi setelah paket rilis pertama tersedia)

## Rancangan

Rancangan awal (belum seluruhnya ada di kode; diperbarui tiap tahap sampai cocok dengan kode). Proyek `Logika` berisi seluruh logika tanpa tampilan; proyek `Aplikasi` hanya form. Pola yang direncanakan: Strategy untuk penjelasan kesalahan (`IPenjelasKesalahan`), dan dependency injection untuk penyimpanan (`IPenyimpanan`).

```mermaid
classDiagram
    class Titik
    class Garis
    class Soal {
        <<abstract>>
    }
    class SoalDuaTitik
    class SoalGarisGrid
    class IPenjelasKesalahan {
        <<interface>>
    }
    class Level
    class SesiLatihan
    class IPenyimpanan {
        <<interface>>
    }
    class PenyimpananMemori
    class PenyimpananBerkas
    Garis *-- Titik
    Soal *-- Garis
    Level *-- Soal
    Soal <|-- SoalDuaTitik
    Soal <|-- SoalGarisGrid
    Soal ..> IPenjelasKesalahan
    SesiLatihan --> Level
    SesiLatihan --> IPenyimpanan
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananBerkas
```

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
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | belum | Tahap 1: kerangka dan layar awal dapat dijalankan |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | belum | |
| K6 | Event | belum | |
| K7 | Logika murni | sebagian | Proyek Logika belum merujuk WinForms; kelas logika belum dibuat |

## Yang belum selesai

Level dan soal, seluruh kelas logika (Titik, Garis, Soal, Level, SesiLatihan), umpan balik, penyimpanan progres, uji coba pengguna, paket rilis.
