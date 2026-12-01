# TULIS_DI_SINI: Penyelidik Garis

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

- Ide dalam satu kalimat: Aplikasi pendorong pembelajaran yang interaktif untuk murid kelas 8 yang kesulitan saat menghitung gradien
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Kami merangkai untuk siswa dalam belajar secara bertahap dan membaginya menjadi 3 level (materi selisih y, selisih x, dan mencari gradien). Di setiap akhir soal juga kami memberikan penjelasan materi dan juga kunci jawaban yang benarnya (bila siswa menjawab dengan salah). Aplikasi ini juga kami bikin dapat diakses secara offline tanpa memerlukan koneksi internet.


## Untuk guru

- Mata pelajaran dan jenjang: Matematika SMP
- Tujuan belajar:
  1. Menentukan nilai naik (selisih $y$) dan maju (selisih $x$) dari dua titik atau gambar garis di grid koordinat, lalu menghitung $\text{gradien} = \frac{\text{naik}}{\text{maju}}$
  2. Menentukan tanda gradien (positif, negatif, atau nol) dari arah kemiringan garis dan memahami alasannya
  3. Menggunakan nilai gradien yang ditemukan untuk memprediksi letak titik lain pada garis yang sama
- Cakupan materi (dan sumber rujukannya): Gradien dari dua titik koordinat, gradien dari garis, identifikasi gradien positif/negatif, dan prediksi titik pada garis. (Sumber rujukan: Latihan soal dan kumpulan soal ulangan tahun-tahun sebelumnya yang diberikan guru 
- Cara menjalankan dan memakai: TULIS_DI_SINI

## Rancangan

Jelaskan singkat arsitektur aplikasi dan pola desain yang dipakai (mis. Strategy untuk penilaian). Tempel diagram kelas (Mermaid)
yang cocok dengan kode.

```mermaid
classDiagram
    class Induk {
        <<abstract>>
    }
    Induk <|-- TurunanA
    Induk <|-- TurunanB
```

TULIS_DI_SINI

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
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | TULIS_DI_SINI | |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | TULIS_DI_SINI | |
| K6 | Event | TULIS_DI_SINI | |
| K7 | Logika murni | TULIS_DI_SINI | |

## Yang belum selesai

TULIS_DI_SINI (tulis "tidak ada" bila semuanya selesai)
