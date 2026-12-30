# Pemecah Balok (Breakout) — C# Windows Forms OOP

Permainan **Breakout (Pemecah Balok)** berbasis **C# dan Windows Forms (.NET 10)** yang dirancang menggunakan empat pilar Pemrograman Berorientasi Objek (OOP).

## Identitas & Video Pembuatan

- **Nama:** I Made Saskara Bawa
- **NRP:** 5025251205
- **Kelas:** PBO F
- **Video Pembuatan & Penjelasan OOP (YouTube):** [https://youtu.be/Oa84ipvIQmk](https://youtu.be/Oa84ipvIQmk)

## Pilar OOP yang Diterapkan

1. **Abstraksi (*Abstraction*)**
   - `IBisaDigambar`: interface kontrak visual (`Area` dan `Gambar(Graphics g)`) untuk seluruh elemen permainan di layar.
   - `Balok`: kelas abstrak (`abstract class`) yang mendefinisikan perilaku dasar balok serta metode abstrak `SaatKena()` dan `AmbilWarna()`.
2. **Enkapsulasi (*Encapsulation*)**
   - Atribut internal seperti `_nyawa` pada `Balok`, koordinat dan durasi efek pada `PapanPemain`, serta vektor kecepatan pada `Bola` disembunyikan sebagai `private` dan hanya dapat diubah melalui metode terkontrol dengan validasi batas.
3. **Pewarisan (*Inheritance*)**
   - `BalokBiasa`, `BalokKeras`, dan `BalokBonus` mewarisi kelas abstrak `Balok`.
4. **Polimorfisme (*Polymorphism*)**
   - Seluruh variasi balok disimpan dalam satu `List<Balok>` dan merespons `SaatKena()` secara berbeda sesuai jenisnya tanpa percabangan pengecekan tipe.
   - Seluruh objek visual digambar secara polimorfik melalui `List<IBisaDigambar>`.

## Fitur Tambahan

1. **Tiga Variasi Balok & Item Power-Up Jatuh (`ItemBonus`)**: `BalokBonus` menjatuhkan item *Perlebar Papan* atau *Tambah Nyawa* saat dihancurkan, sedangkan `BalokKeras` membutuhkan 2 pukulan dan berubah warna saat retak.
2. **Sistem Multi-Level Progresif**: Setelah semua balok hancur, permainan otomatis naik ke level berikutnya dengan jumlah baris balok lebih banyak dan laju bola lebih cepat.
3. **Penyimpanan Skor Tertinggi (*High Score*)**: Skor tertinggi otomatis dimuat dan disimpan ke berkas `highscore.txt`.

## Kontrol Permainan

- **Panah Kiri / Kanan** atau **A / D**: Menggerakkan papan pemain.
- **Spasi**: Meluncurkan bola dari papan.
- **R**: Memulai ulang permainan saat *Game Over*.

## Cara Menjalankan

```bash
dotnet run --project PemecahBalok
```
