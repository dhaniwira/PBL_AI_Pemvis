# SiERMa (Sistem Evaluasi Risiko Mahasiswa) — Manual Book & Panduan Aplikasi

**SiERMa (Sistem Evaluasi Risiko Mahasiswa)** adalah aplikasi desktop berbasis Windows Forms (VB.NET / .NET 8) yang terintegrasi dengan mesin inferensi **Fuzzy Sugeno Orde-Nol (243 aturan)** pada Python untuk mengelola data akademik mahasiswa Politeknik Negeri Jakarta (PNJ) serta memprediksi tingkat risiko kelulusan mahasiswa secara otomatis.

**Disusun oleh Kelompok 4 TI 3B PNJ 2025:**
- Mohamad Malik Fadillah Arwin
- Kesya Rizqia Nurramadhani
- Naveta Candra Chairullah
- Dhani Wira Saputra
- Riska Cahya Meilani Putri

---

## Daftar Isi

1. [Fungsi & Fitur Utama](#1-fungsi--fitur-utama)
2. [Prasyarat Sistem](#2-prasyarat-sistem)
3. [Arsitektur & Struktur Proyek](#3-arsitektur--struktur-proyek)
4. [Instalasi & Menjalankan Aplikasi](#4-instalasi--menjalankan-aplikasi)
5. [Panduan Penggunaan GUI Aplikasi (Manual Book)](#5-panduan-penggunaan-gui-aplikasi-manual-book)
   - [5.1 Tata Letak Jendela Utama](#51-tata-letak-jendela-utama)
   - [5.2 Menu Dashboard](#52-menu-dashboard)
   - [5.3 Menu Master Data](#53-menu-master-data)
   - [5.4 Menu Akademik — Riwayat Semester](#54-menu-akademik--riwayat-semester)
   - [5.5 Menu Akademik — Nilai (Impor & Kelola Nilai)](#55-menu-akademik--nilai-impor--kelola-nilai)
   - [5.6 Menu Analisis — Hasil Analisis Risiko](#56-menu-analisis--hasil-analisis-risiko)
6. [Panduan Testing Menggunakan Dataset CSV (`csv_set_for_testing/`)](#6-panduan-testing-menggunakan-dataset-csv-csv_set_for_testing)
7. [Penggunaan CLI Python (Opsional)](#7-penggunaan-cli-python-opsional)
8. [Pemecahan Masalah (Troubleshooting)](#8-pemecahan-masalah-troubleshooting)
9. [Kredit](#9-kredit)

---

## 1. Fungsi & Fitur Utama

Aplikasi ini berfungsi sebagai sistem informasi akademik mini sekaligus alat bantu deteksi dini (*early warning system*) terhadap risiko studi/kelulusan mahasiswa.

### Kemampuan Utama
- **Manajemen Master Data**: Kelola **Jenjang**, **Jurusan & Program Studi**, **Mahasiswa**, dan **Mata Kuliah** dengan pencarian langsung, dialog tambah/edit, hapus data, serta impor/ekspor CSV.
- **Manajemen Riwayat Semester & Absensi**: Mencatat status semester (`AKTIF`, `CUTI`, `MENGUNDURKAN_DIRI`, dll.), Indeks Prestasi Semester (IPS), `Jumlah Izin/Sakit (SKS)`, `Jumlah Alfa (SKS)`, dan `Menit Telat`.
- **Pengelolaan Nilai Mata Kuliah**: Impor massal nilai mahasiswa per periode dan mata kuliah dari file CSV (`nim,nama_mahasiswa,na,jumlah_alfa`) dengan perhitungan otomatis nilai huruf dan angka mutu melalui trigger SQL Server (`trg_Hitung_Nilai_Mutu`).
- **Mesin Inferensi Fuzzy Sugeno Orde-Nol**:
  - Mengevaluasi **5 variabel input**: IPK, IPS Terakhir, Skor Penalti, Jumlah Cuti/Mengulang, dan Jam Absen menggunakan fungsi keanggotaan segitiga (*triangle*) dan trapesium (*trapezoid*).
  - Menggunakan **243 aturan fuzzy** (*rule base*) untuk menghasilkan nilai skor risiko `z_value` (`0–100`) dan kategori profil risiko: **Aman**, **Rendah**, **Sedang**, atau **Tinggi**.
  - Mendukung aturan **Override Flag** (`DO Absen`, `Larangan UAS`, `Mengundurkan Diri`) yang otomatis menetapkan `z_value_override = 100` dan profil **Tinggi** apabila salah satu flag aktif.
- **Integrasi GUI & Python via `CliWrap`**: Proses inisialisasi database, migrasi skema, dan analisis risiko dijalankan langsung dari antarmuka desktop dengan pemantauan status proses secara real-time di `StatusStrip`.

---

## 2. Prasyarat Sistem

Pastikan perangkat Windows memenuhi seluruh prasyarat berikut sebelum menjalankan aplikasi:

| Komponen | Kebutuhan Minimum | Keterangan |
|---|---|---|
| **Sistem Operasi** | Windows 10 / Windows 11 | Dibutuhkan oleh Windows Forms (`net8.0-windows`) dan LocalDB |
| **.NET SDK** | .NET 8.0 SDK | Untuk build/menjalankan proyek VB.NET (`PBL_PVAI.vbproj`) |
| **Python** | Python 3.10 atau lebih baru | Pastikan perintah `python` terdaftar di `PATH` sistem |
| **Database Engine** | SQL Server Express LocalDB | Menggunakan instance `(localdb)\MSSQLLocalDB` |
| **Driver ODBC** | ODBC Driver 17 for SQL Server | Dibutuhkan oleh Python `pyodbc` |
| **Paket Python** | `pyodbc>=5.0.0` | Dipasang melalui `pip install -r requirements.txt` |

---

## 3. Arsitektur & Struktur Proyek

Database menggunakan file MDF lokal (`database.mdf`) yang dibuat dan dikelola secara **independen** di direktori eksekusi aplikasi (`Application.StartupPath`, misalnya `bin\Debug\net8.0-windows\`), sehingga setiap build/lokasi eksekusi memiliki database lokalnya sendiri tanpa bentrok.

```text
PBL_PVAI/
├── Form1.vb              # Jendela utama, sidebar navigasi, StatusStrip, & CliWrap runner
├── Db.vb                 # Konfigurasi koneksi SqlConnection (AttachDbFilename)
├── DashboardPage.vb      # Halaman Dashboard (kartu statistik, grafik risiko, nilai terbaru)
├── CrudPage.vb           # Halaman CRUD generik + tombol aksi analisis
├── JurusanPage.vb        # Halaman manajemen Jurusan (kiri) & Program Studi (kanan)
├── NilaiPage.vb          # Halaman filter periode/mata kuliah & impor/kelola Nilai
├── TableDefs.vb          # Definisi tabel, query SQL, kolom pencarian, dan ekspor CSV
├── CsvUtil.vb            # Pembaca & penulis file CSV
├── EditorDialog.vb       # Form dialog modal untuk Tambah & Edit data
├── Theme.vb              # Tema visual (warna, tipografi, tombol, grid, pesan error)
├── main.py               # Entry point CLI Python (--init, --migration, --analyze)
├── database.py           # Pembuatan MDF idempoten & koneksi pyodbc
├── migration.py          # Eksekutor skema DDL dari migration.sql
├── migration.sql         # Skema tabel, constraint, dan trigger SQL Server
├── inference.py          # Mesin inferensi Fuzzy Sugeno (243 rules) & simpan ke database
├── mu.py                 # Fungsi keanggotaan Fuzzy (triangle & trapezoid)
├── seed.sql              # Data contoh idempoten untuk pengujian
├── requirements.txt      # Dependensi Python
└── PBL_PVAI.vbproj       # Konfigurasi proyek .NET 8 WinForms (CliWrap & SqlClient)
```

---

## 4. Instalasi & Menjalankan Aplikasi

1. **Pasang dependensi Python**:
   ```bash
   pip install -r requirements.txt
   ```
2. **Jalankan aplikasi desktop VB.NET**:
   ```bash
   dotnet run --project PBL_PVAI.vbproj
   ```
   Atau buka `PBL_PVAI.sln` di Visual Studio 2022 lalu tekan **F5** / **Start**.
3. **Proses Startup Otomatis**:
   Saat jendela utama tampil pertama kali, indikator koneksi akan berubah menjadi `● Menghubungkan...` dan aplikasi otomatis menjalankan:
   ```bash
   python main.py --init --migration
   ```
   - Jika `database.mdf` belum ada di folder eksekusi (`Application.StartupPath`), Python akan membuatnya secara otomatis dan menjalankan `migration.sql`.
   - Jika database dan tabel sudah ada, proses dilewati secara aman (idempoten).
   - Setelah siap, indikator koneksi berubah menjadi hijau (`● LocalDB`) dan halaman **Dashboard** langsung dimuat.
4. **(Opsional) Mengisi Data Contoh**:
   Jika ingin langsung mencoba aplikasi dengan data awal, jalankan `seed.sql`:
   ```bash
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d FuzzySugenoPNJ -i seed.sql -f 65001
   ```

---

## 5. Panduan Penggunaan GUI Aplikasi (Manual Book)

### 5.1 Tata Letak Jendela Utama

Jendela utama aplikasi terdiri dari 4 bagian:
1. **Sidebar Kiri (Navigasi)**: Berisi daftar menu yang dikelompokkan dalam 4 kategori:
   - **MENU**: `Dashboard`
   - **MASTER DATA**: `Jenjang`, `Jurusan`, `Mahasiswa`, `Mata Kuliah`
   - **AKADEMIK**: `Riwayat Semester`, `Nilai`
   - **ANALISIS**: `Hasil Analisis`
2. **Header Atas**: Menampilkan judul halaman aktif, deskripsi singkat halaman, serta indikator status koneksi database (`● LocalDB`) di pojok kanan atas.
3. **Area Konten Utama**: Menampilkan halaman sesuai menu yang dipilih.
4. **StatusStrip (Bilah Status Bawah)**: Menampilkan status terkini dari proses latar belakang Python (seperti inisialisasi database saat startup dan proses analisis Fuzzy Sugeno).

---

### 5.2 Menu Dashboard

Halaman ini terbuka secara otomatis setelah aplikasi terhubung ke database.
- **Kartu Statistik (Baris Atas)**: Menampilkan jumlah total **Mahasiswa**, **Jurusan**, **Prodi**, dan **Mata Kuliah**.
- **Distribusi Profil Risiko (Panel Kiri)**: Grafik batang horizontal yang menampilkan jumlah mahasiswa terbaru pada masing-masing kategori risiko (`Aman`, `Rendah`, `Sedang`, `Tinggi`).
- **Ringkasan Nilai (Panel Kanan)**: Menampilkan total data nilai, rata-rata nilai akhir, total alfa, jumlah kasus berisiko, dan jumlah data hasil analisis.
- **Nilai Terbaru (Panel Bawah)**: Tabel 8 data nilai mahasiswa yang terakhir diinput/diperbarui.

---

### 5.3 Menu Master Data

Seluruh menu Master Data (kecuali **Jurusan**) menggunakan tampilan tabel standar dengan toolbar di bagian atas:
- **Kotak Pencarian (`Cari data...`)**: Ketik NIM, nama, kode, atau kata kunci lain untuk menyaring baris tabel secara instan.
- **Tombol `Tambah`**: Membuka dialog formulir untuk menambahkan data baru.
- **Tombol `Edit`**: Pilih satu baris pada tabel lalu klik **Edit** (atau **klik ganda** pada baris) untuk mengubah data.
- **Tombol `Hapus`**: Pilih baris lalu klik **Hapus** dan konfirmasi penghapusan pada dialog yang muncul.
- **Tombol `Muat Ulang`**: Mengambil data terbaru dari database.
- **Tombol `Ekspor CSV`**: Menyimpan seluruh baris tabel ke file `.csv`.
- **Tombol `Impor CSV`**: Mengunggah file `.csv` untuk menambah atau memperbarui data secara massal.
  > **Tips Impor CSV**: Lakukan **Ekspor CSV** terlebih dahulu untuk mendapatkan template header kolom yang tepat. Baris dengan ID atau kunci alami (`nim` pada Mahasiswa, `kode_mk` pada Mata Kuliah) yang sudah ada di database akan otomatis diperbarui (*upsert*).

#### Detail Khusus Menu **Jurusan**
Menu **Jurusan** memiliki tampilan dua panel (kiri dan kanan):
- **Panel Kiri (Daftar Jurusan)**: Klik salah satu jurusan untuk melihat daftar program studinya di panel kanan. Gunakan tombol tambah/edit/hapus di panel kiri untuk mengelola data Jurusan.
- **Panel Kanan (Prodi)**: Menampilkan Program Studi milik jurusan yang sedang dipilih. Tombol **Tambah**, **Edit**, **Hapus**, **Impor CSV**, dan **Ekspor CSV** pada panel kanan mengelola data Program Studi pada jurusan tersebut.

---

### 5.4 Menu Akademik — Riwayat Semester

Menu ini digunakan untuk mencatat kondisi akademik dan kehadiran mahasiswa pada setiap semester.
1. Klik **Riwayat Semester** di sidebar.
2. Klik **Tambah** untuk mencatat riwayat baru, lalu isi:
   - **Mahasiswa** (NIM & Nama)
   - **Smt** (semester ke-berapa)
   - **Tahun Akademik** (misal: `2024/2025`)
   - **Status** (`AKTIF`, `CUTI`, `MENGUNDURKAN_DIRI`, dll.)
   - **IPS** (Indeks Prestasi Semester)
   - **Jumlah Izin/Sakit (SKS)**, **Jumlah Alfa (SKS)**, dan **Menit Telat**
3. Data absensi dan status semester ini akan langsung memengaruhi perhitungan **Skor Penalti**, **Cuti/Mengulang**, **Jam Absen**, dan **Flag Override** saat analisis dijalankan.

---

### 5.5 Menu Akademik — Nilai (Impor & Kelola Nilai)

Menu ini dirancang untuk menginput dan mengelola nilai mahasiswa per periode dan mata kuliah:
1. Pada panel atas (**Periode & Mata Kuliah**), pilih:
   - **Tahun Akademik** (dapat dipilih atau diketik)
   - **Semester**
   - **Mata Kuliah**
2. Klik tombol **Muat** untuk menampilkan daftar nilai yang sudah ada pada periode & mata kuliah tersebut.
3. Untuk mengimpor nilai secara massal:
   - Siapkan file `.csv` dengan format header wajib:
     ```csv
     nim,nama_mahasiswa,na,jumlah_alfa
     2507419001,Demo Aman,85.5,0
     ```
   - Klik tombol **Impor CSV** lalu pilih file CSV Anda.
   - Jika mahasiswa pada periode tersebut belum memiliki entri di **Riwayat Semester**, aplikasi akan otomatis membuatkannya dengan status `AKTIF`.
   - Nilai huruf (A, B+, B, dst.) dan angka mutu dihitung otomatis oleh database.
4. Gunakan **Ekspor CSV** untuk mengunduh daftar nilai yang tampil, atau pilih baris lalu klik **Hapus Nilai** untuk menghapus entri nilai tertentu.

---

### 5.6 Menu Analisis — Hasil Analisis Risiko

Menu ini digunakan untuk menjalankan perhitungan Fuzzy Sugeno dan melihat hasilnya:
1. Klik **Hasil Analisis** di sidebar bagian **ANALISIS**.
2. Tabel menampilkan **1 hasil analisis terbaru untuk setiap mahasiswa** (kolom meliputi `NIM`, `Nama`, `Tanggal`, `IPK`, `IPS Terakhir`, `Skor Penalti`, `Cuti/Mengulang`, `Jam Absen`, `Skor (Z)`, `Override (Z)`, `Profil`, serta checkbox flag `DO Absen`, `Larangan UAS`, dan `Mengundurkan Diri`).
3. Klik tombol **Jalankan Analisis** di toolbar kanan atas:
   - Tombol akan nonaktif sementara selama skrip Python berjalan.
   - Perhatikan **StatusStrip** di bagian bawah layar:
     - Saat memproses: `Menjalankan analisis Python (main.py --analyze)...`
     - Saat berhasil (`exit code 0`): `Analisis selesai dan data berhasil dimuat ulang.` — tabel otomatis dimuat ulang menampilkan hasil terbaru.
     - Jika gagal: `StatusStrip` menampilkan kode error dan kotak dialog pesan akan menampilkan detail error dari Python.
4. Anda dapat menggunakan kotak **Cari data...**, tombol **Ekspor CSV** untuk mengunduh laporan hasil analisis, atau **Hapus** untuk menghapus baris riwayat tertentu.

#### Interpretasi Profil Risiko
Setiap baris pada tabel **Hasil Analisis** diberi warna latar berbeda sesuai profil risikonya agar mudah dibedakan secara visual:

| Rentang Skor (`z_value`) | Profil Risiko | Warna Baris Tabel | Keterangan |
|---|---|---|---|
| `0 – 25` | **Aman** | Hijau lembut | Performa akademik dan kehadiran baik |
| `25 – 50` | **Rendah** | Biru lembut | Risiko ringan, perlu pemantauan berkala |
| `50 – 75` | **Sedang** | Kuning lembut | Risiko menengah, disarankan pembinaan akademik |
| `75 – 100` | **Tinggi** | Merah lembut | Risiko tinggi gagal studi / DO |

> **Aturan Override**: Apabila salah satu flag (`DO Absen`, `Larangan UAS`, atau `Mengundurkan Diri`) bernilai aktif/tercentang, sistem otomatis menetapkan `Override (Z) = 100` dan profil risiko **Tinggi**.

---

## 6. Panduan Testing Menggunakan Dataset CSV (`csv_set_for_testing/`)

Folder `csv_set_for_testing/` berisi 13 file CSV siap pakai untuk menguji seluruh alur aplikasi dari impor master data hingga analisis Fuzzy Sugeno melalui GUI. **Ikuti urutan impor berikut** agar relasi (*foreign key*) antar tabel terpenuhi:

### Langkah 1 — Impor Master Data
1. **Jenjang**:
   - Buka menu **Jenjang** → klik **Impor CSV** → pilih `csv_set_for_testing/01_master_jenjang.csv`.
2. **Jurusan**:
   - Buka menu **Jurusan** → pada panel kiri (**Jurusan**), klik **Impor CSV** → pilih `csv_set_for_testing/02a_master_jurusan.csv`.
3. **Program Studi**:
   - Masih di menu **Jurusan**, klik baris **Teknik Informatika dan Komputer** pada panel kiri.
   - Pada panel kanan (**Prodi**), klik **Impor CSV** → pilih `csv_set_for_testing/02b_master_prodi_tik.csv`.
4. **Mata Kuliah**:
   - Buka menu **Mata Kuliah** → klik **Impor CSV** → pilih `csv_set_for_testing/03_master_mata_kuliah.csv`.
5. **Mahasiswa**:
   - Buka menu **Mahasiswa** → klik **Impor CSV** → pilih `csv_set_for_testing/04_master_mahasiswa.csv`.

### Langkah 2 — Impor Riwayat Semester
6. **Riwayat Semester**:
   - Buka menu **Riwayat Semester** → klik **Impor CSV** → pilih `csv_set_for_testing/05_akademik_riwayat_semester.csv`.

### Langkah 3 — Impor Nilai per Periode & Mata Kuliah
7. Buka menu **Nilai**, lalu impor ke-7 file nilai berikut dengan memilih **Tahun Akademik**, **Semester**, dan **Mata Kuliah** yang sesuai sebelum menekan **Impor CSV**:

   | File CSV | Tahun Akademik | Semester | Mata Kuliah |
   |---|---|---|---|
   | `06a_nilai_2026_2027_Ganjil_TIK304_Kecerdasan_Buatan_Smt3.csv` | `2026/2027` | `Ganjil` | `TIK304` (Kecerdasan Buatan) |
   | `06b_nilai_2026_2027_Ganjil_TIK108_Algoritma_Smt1.csv` | `2026/2027` | `Ganjil` | `TIK108` (Algoritma) |
   | `06c_nilai_2025_2026_Genap_TIK208_Struktur_Data_Smt2.csv` | `2025/2026` | `Genap` | `TIK208` (Struktur Data) |
   | `06d_nilai_2025_2026_Genap_TIK408_SPK_Smt4.csv` | `2025/2026` | `Genap` | `TIK408` (SPK) |
   | `06e_nilai_2026_2027_Ganjil_TIK506_Implementasi_Sistem_Smt5.csv` | `2026/2027` | `Ganjil` | `TIK506` (Implementasi Sistem) |
   | `06f_nilai_2025_2026_Genap_TIK605_Machine_Learning_Smt6.csv` | `2025/2026` | `Genap` | `TIK605` (Machine Learning) |
   | `06g_nilai_2026_2027_Ganjil_TIK701_Magang_Industri_Smt7.csv` | `2026/2027` | `Ganjil` | `TIK701` (Magang Industri) |

### Langkah 4 — Jalankan Analisis & Verifikasi Hasil
8. Buka menu **Hasil Analisis**.
9. Klik tombol **Jalankan Analisis** pada toolbar kanan atas.
10. Tunggu hingga `StatusStrip` di bawah jendela menampilkan *"Analisis selesai dan data berhasil dimuat ulang."* — tabel akan otomatis menampilkan hasil analisis terbaru untuk seluruh mahasiswa dari dataset uji.
11. Buka menu **Dashboard** untuk melihat pembaruan kartu statistik dan grafik distribusi profil risiko.

---

## 7. Penggunaan CLI Python (Opsional)

Selain melalui GUI, backend Python (`main.py`) dapat dijalankan langsung melalui terminal pada direktori aplikasi:

```bash
# Inisialisasi file database.mdf (idempoten) & migrasi skema tabel
python main.py --init --migration

# Menjalankan analisis Fuzzy Sugeno & menyimpan hasil ke database
python main.py --analyze

# Menjalankan semua tahap sekaligus
python main.py --init --migration --analyze
```

---

## 8. Pemecahan Masalah (Troubleshooting)

- **Error `python` tidak ditemukan saat startup / analisis**:
  Pastikan Python sudah terinstal dan dicentang opsi *"Add Python to PATH"*, lalu uji dengan menjalankan `python --version` di Command Prompt.
- **Error `ODBC Driver 17 for SQL Server` tidak ditemukan**:
  Unduh dan pasang *Microsoft ODBC Driver 17 for SQL Server* dari situs resmi Microsoft.
- **Error koneksi LocalDB**:
  Pastikan SQL Server Express LocalDB terpasang dan instance berjalan. Dapat diuji dengan perintah `sqllocaldb info MSSQLLocalDB`.
- **Gagal build karena `PBL_PVAI.exe` terkunci**:
  Tutup jendela aplikasi `PBL_PVAI` yang sedang berjalan sebelum menjalankan `dotnet build` atau `dotnet run`.

---

## 9. Kredit

Aplikasi dan dokumentasi ini dikembangkan oleh:

**Kelompok 4 TI 3B PNJ 2025**
- Mohamad Malik Fadillah Arwin
- Kesya Rizqia Nurramadhani
- Naveta Candra Chairullah
- Dhani Wira Saputra
- Riska Cahya Meilani Putri
