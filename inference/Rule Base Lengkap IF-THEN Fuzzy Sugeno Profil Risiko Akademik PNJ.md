# Rule Base Lengkap: IF-THEN Fuzzy Sugeno Profil Risiko Akademik PNJ

## Pendahuluan dan Konvensi Notasi

Dokumen ini memuat seluruh 86 kombinasi rules sistem inferensi Fuzzy Sugeno hierarkis untuk evaluasi profil risiko akademik mahasiswa PNJ. Rules diorganisasi dalam tiga sub-sistem terpisah: Akademik (18 rules), Kehadiran (48 rules), dan Administratif (20 rules).

**Operator logika:**

- `AND` → diimplementasikan dengan fungsi `min()`
- `OR` → diimplementasikan dengan fungsi `max()`
- `NOT` → diimplementasikan dengan `1 - nilai`

**Output Sugeno (singleton):**

| Label | Nilai z | Keterangan |
| --- | --- | --- |
| AMAN | 10 | Pemantauan rutin |
| RENDAH | 35 | Notifikasi ringan |
| SEDANG | 65 | Konseling wajib PA |
| TINGGI | 95 | Intervensi Kajur / orang tua |

**Defuzzifikasi per sub-sistem:**

```latex
Z = \frac{\sum (\alpha_i \cdot z_i)}{\sum \alpha_i}
```

**Agregasi akhir:**

```latex
\text{Skor\_Akhir} = \max(Z_{\text{Akademik}},\, Z_{\text{Kehadiran}},\, Z_{\text{Administratif}})
```

**Status rules:** ✅ = rule sudah ada sejak basis 24 rule | ❌ = kombinasi yang dahulu belum eksplisit, sekarang sudah diimplementasikan dengan `α = min(...)`.

**Catatan:** Seluruh 86 kombinasi pada dokumen ini sudah ditulis eksplisit di `akademik_evaluation.py`, `kehadiran_evaluation.py`, dan `administratif_evaluation.py` menggunakan operasi `min`/`max`.

## Sub-Sistem Akademik (18 Rules)

Variabel input: **IPS** (Kurang/Cukup/Baik) × **Kualitas Nilai** (Bersih/Toleransi/Tidak Lulus) × **Mengulang** (Normal/Mengulang) = 3 × 3 × 2 = **18 kombinasi**.

Definisi himpunan: IPS Kurang ≤ 1.8–2.0, Cukup 1.8–3.0, Baik ≥ 2.8–3.0 | Kualitas Bersih penalti 0–1, Toleransi 0.5–2.5, Tidak Lulus ≥ 2.0–3.0 | Mengulang = status biner 0/1.

| # | Rule IF–THEN | Output | z | Status |
| --- | --- | --- | --- | --- |
| A1 | IF IPS = Baik AND Kualitas Nilai = Bersih AND Mengulang = Normal THEN Risiko\_Akademik = AMAN | AMAN | 10 | ✅ |
| A2 | IF IPS = Baik AND Kualitas Nilai = Bersih AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A3 | IF IPS = Baik AND Kualitas Nilai = Toleransi AND Mengulang = Normal THEN Risiko\_Akademik = RENDAH | RENDAH | 35 | ❌ |
| A4 | IF IPS = Baik AND Kualitas Nilai = Toleransi AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A5 | IF IPS = Baik AND Kualitas Nilai = Tidak Lulus AND Mengulang = Normal THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A6 | IF IPS = Baik AND Kualitas Nilai = Tidak Lulus AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A7 | IF IPS = Cukup AND Kualitas Nilai = Bersih AND Mengulang = Normal THEN Risiko\_Akademik = RENDAH | RENDAH | 35 | ✅ |
| A8 | IF IPS = Cukup AND Kualitas Nilai = Bersih AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A9a | IF IPS = Cukup AND Kualitas Nilai = Toleransi AND Mengulang = Normal AND penalti < 2 THEN Risiko\_Akademik = RENDAH | RENDAH | 35 | ✅ |
| A9b | IF IPS = Cukup AND Kualitas Nilai = Toleransi AND Mengulang = Normal AND penalti ≥ 2 THEN Risiko\_Akademik = SEDANG | SEDANG | 65 | ✅ |
| A10 | IF IPS = Cukup AND Kualitas Nilai = Toleransi AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A11 | IF IPS = Cukup AND Kualitas Nilai = Tidak Lulus AND Mengulang = Normal THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A12 | IF IPS = Cukup AND Kualitas Nilai = Tidak Lulus AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A13 | IF IPS = Kurang AND Kualitas Nilai = Bersih AND Mengulang = Normal THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A14 | IF IPS = Kurang AND Kualitas Nilai = Bersih AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A15 | IF IPS = Kurang AND Kualitas Nilai = Toleransi AND Mengulang = Normal THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A16 | IF IPS = Kurang AND Kualitas Nilai = Toleransi AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A17 | IF IPS = Kurang AND Kualitas Nilai = Tidak Lulus AND Mengulang = Normal THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |
| A18 | IF IPS = Kurang AND Kualitas Nilai = Tidak Lulus AND Mengulang = Mengulang THEN Risiko\_Akademik = TINGGI | TINGGI | 95 | ❌ |

**Catatan A9:** Kombinasi Cukup–Toleransi–Normal dipecah menjadi RENDAH dan SEDANG berdasarkan nilai crisp penalti (threshold = 2) melalui `min(toleransi, penalti_dua)`.

**Pola dominan:** Seluruh kombinasi yang melibatkan IPS Kurang, Kualitas Tidak Lulus, atau Mengulang → wajib TINGGI (95) tanpa pengecualian, karena ketiga kondisi ini merupakan indikator risiko akademik yang berdiri sendiri.

## Sub-Sistem Kehadiran (48 Rules)

Variabel input: **Alfa MK** (Sedikit/Sedang/Banyak) × **Akumulasi Menit** (Sedikit/Sedang/Banyak SP I/Kritis) × **Jam Gabungan** (Sedikit/Sedang/Banyak/Melebihi Batas) = 3 × 4 × 4 = **48 kombinasi**.

Definisi himpunan: Alfa Sedikit ≤ 8–10%, Sedang 8–20%, Banyak ≥ 18–20% | Menit Sedikit ≤ 325–375, Sedang 325–750, Banyak SP I 700–1500, Kritis ≥ 1450–1500 | Jam Sedikit ≤ 33–38, Sedang 33–76, Banyak 70–114, Melebihi ≥ 108–114.

Notasi NOT: `¬Tinggi_Menit` = NOT (Menit Banyak SP I OR Menit Kritis) | `¬Tinggi_Jam` = NOT (Jam Banyak OR Jam Melebihi Batas).

### Kelompok Alfa = Sedikit (16 rules)

| # | Rule IF–THEN | Output | z | Status |
| --- | --- | --- | --- | --- |
| H1 | IF Alfa = Sedikit AND Menit = Sedikit AND Jam = Sedikit THEN Risiko\_Kehadiran = AMAN | AMAN | 10 | ✅ |
| H2 | IF Alfa = Sedikit AND Menit = Sedikit AND Jam = Sedang THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ✅ (via H4) |
| H3 | IF Alfa = Sedikit AND Menit = Sedikit AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ✅ (via H6) |
| H4 | IF Alfa = Sedikit AND Menit = Sedikit AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H5 | IF Alfa = Sedikit AND Menit = Sedang AND Jam = Sedikit THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ✅ (via H3) |
| H6 | IF Alfa = Sedikit AND Menit = Sedang AND Jam = Sedang THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ❌ |
| H7 | IF Alfa = Sedikit AND Menit = Sedang AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H8 | IF Alfa = Sedikit AND Menit = Sedang AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H9 | IF Alfa = Sedikit AND Menit = Banyak SP I AND Jam = Sedikit THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ✅ (via H5) |
| H10 | IF Alfa = Sedikit AND Menit = Banyak SP I AND Jam = Sedang THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H11 | IF Alfa = Sedikit AND Menit = Banyak SP I AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H12 | IF Alfa = Sedikit AND Menit = Banyak SP I AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H13 | IF Alfa = Sedikit AND Menit = Kritis AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H14 | IF Alfa = Sedikit AND Menit = Kritis AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H15 | IF Alfa = Sedikit AND Menit = Kritis AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H16 | IF Alfa = Sedikit AND Menit = Kritis AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8/H9) |

### Kelompok Alfa = Sedang (16 rules)

| # | Rule IF–THEN | Output | z | Status |
| --- | --- | --- | --- | --- |
| H17 | IF Alfa = Sedang AND Menit = Sedikit AND Jam = Sedikit THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ✅ (via H2) |
| H18 | IF Alfa = Sedang AND Menit = Sedikit AND Jam = Sedang THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ❌ |
| H19 | IF Alfa = Sedang AND Menit = Sedikit AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H20 | IF Alfa = Sedang AND Menit = Sedikit AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H21 | IF Alfa = Sedang AND Menit = Sedang AND Jam = Sedikit THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ❌ |
| H22 | IF Alfa = Sedang AND Menit = Sedang AND Jam = Sedang THEN Risiko\_Kehadiran = RENDAH | RENDAH | 35 | ❌ |
| H23 | IF Alfa = Sedang AND Menit = Sedang AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H24 | IF Alfa = Sedang AND Menit = Sedang AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H25 | IF Alfa = Sedang AND Menit = Banyak SP I AND Jam = Sedikit THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ✅ (via H5) |
| H26 | IF Alfa = Sedang AND Menit = Banyak SP I AND Jam = Sedang THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H27 | IF Alfa = Sedang AND Menit = Banyak SP I AND Jam = Banyak THEN Risiko\_Kehadiran = SEDANG | SEDANG | 65 | ❌ |
| H28 | IF Alfa = Sedang AND Menit = Banyak SP I AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H9) |
| H29 | IF Alfa = Sedang AND Menit = Kritis AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H30 | IF Alfa = Sedang AND Menit = Kritis AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H31 | IF Alfa = Sedang AND Menit = Kritis AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8) |
| H32 | IF Alfa = Sedang AND Menit = Kritis AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H8/H9) |

### Kelompok Alfa = Banyak (16 rules)

Seluruh 16 kombinasi menghasilkan TINGGI (95) karena aturan Alfa = Banyak selalu TINGGI tanpa memandang nilai Menit dan Jam.

| # | Rule IF–THEN | Output | z | Status |
| --- | --- | --- | --- | --- |
| H33 | IF Alfa = Banyak AND Menit = Sedikit AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H34 | IF Alfa = Banyak AND Menit = Sedikit AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H35 | IF Alfa = Banyak AND Menit = Sedikit AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H36 | IF Alfa = Banyak AND Menit = Sedikit AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H37 | IF Alfa = Banyak AND Menit = Sedang AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H38 | IF Alfa = Banyak AND Menit = Sedang AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H39 | IF Alfa = Banyak AND Menit = Sedang AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H40 | IF Alfa = Banyak AND Menit = Sedang AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H41 | IF Alfa = Banyak AND Menit = Banyak SP I AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H42 | IF Alfa = Banyak AND Menit = Banyak SP I AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H43 | IF Alfa = Banyak AND Menit = Banyak SP I AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H44 | IF Alfa = Banyak AND Menit = Banyak SP I AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H45 | IF Alfa = Banyak AND Menit = Kritis AND Jam = Sedikit THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H46 | IF Alfa = Banyak AND Menit = Kritis AND Jam = Sedang THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H47 | IF Alfa = Banyak AND Menit = Kritis AND Jam = Banyak THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |
| H48 | IF Alfa = Banyak AND Menit = Kritis AND Jam = Melebihi Batas THEN Risiko\_Kehadiran = TINGGI | TINGGI | 95 | ✅ (via H7) |

**Pola dominan:** Alfa = Banyak → selalu TINGGI (16 rules). Menit = Kritis → selalu TINGGI (8 rules). Jam = Melebihi Batas → selalu TINGGI (4 rules dalam kelompok Alfa Sedikit/Sedang). Rules ❌ yang baru (H6, H7, H10, H11, H18, H19, H21, H22, H23, H26, H27) semuanya berada di zona Alfa Sedikit/Sedang dengan kombinasi Menit dan Jam moderat, yang dalam implementasi saat ini ditangani secara implisit oleh bobot rules aktif.

## Sub-Sistem Administratif (20 Rules)

Variabel input: **Status** (Aktif Normal/Cuti Non-Akademik/Cuti Akademik/Mangkir 1x/Mangkir Beruntun) × **Sisa Masa Studi** (Habis/Kritis/Menipis/Longgar) = 5 × 4 = **20 kombinasi**.

Definisi himpunan: Status adalah singleton (kode 0–4) | Sisa Habis ≤ 0.5–1.0 sem, Kritis 0.5–2.0 sem, Menipis 1.5–4.0 sem, Longgar ≥ 3.0–4.0 sem.

| # | Rule IF–THEN | Output | z | Status |
| --- | --- | --- | --- | --- |
| D1 | IF Status = Aktif Normal AND Sisa Masa Studi = Longgar THEN Risiko\_Administrasi = AMAN | AMAN | 10 | ✅ |
| D2 | IF Status = Aktif Normal AND Sisa Masa Studi = Menipis THEN Risiko\_Administrasi = SEDANG | SEDANG | 65 | ✅ (via D4) |
| D3 | IF Status = Aktif Normal AND Sisa Masa Studi = Kritis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D7) |
| D4 | IF Status = Aktif Normal AND Sisa Masa Studi = Habis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D8) |
| D5 | IF Status = Cuti Non-Akademik AND Sisa Masa Studi = Longgar THEN Risiko\_Administrasi = RENDAH | RENDAH | 35 | ✅ |
| D6 | IF Status = Cuti Non-Akademik AND Sisa Masa Studi = Menipis THEN Risiko\_Administrasi = SEDANG | SEDANG | 65 | ❌ |
| D7 | IF Status = Cuti Non-Akademik AND Sisa Masa Studi = Kritis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D7) |
| D8 | IF Status = Cuti Non-Akademik AND Sisa Masa Studi = Habis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D8) |
| D9 | IF Status = Cuti Akademik AND Sisa Masa Studi = Longgar THEN Risiko\_Administrasi = SEDANG | SEDANG | 65 | ✅ (via D3) |
| D10 | IF Status = Cuti Akademik AND Sisa Masa Studi = Menipis THEN Risiko\_Administrasi = SEDANG | SEDANG | 65 | ✅ (via D3/D4) |
| D11 | IF Status = Cuti Akademik AND Sisa Masa Studi = Kritis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D7) |
| D12 | IF Status = Cuti Akademik AND Sisa Masa Studi = Habis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D8) |
| D13 | IF Status = Mangkir 1x AND Sisa Masa Studi = Longgar THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D5) |
| D14 | IF Status = Mangkir 1x AND Sisa Masa Studi = Menipis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D5) |
| D15 | IF Status = Mangkir 1x AND Sisa Masa Studi = Kritis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D5/D7) |
| D16 | IF Status = Mangkir 1x AND Sisa Masa Studi = Habis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D5/D8) |
| D17 | IF Status = Mangkir Beruntun AND Sisa Masa Studi = Longgar THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D6) |
| D18 | IF Status = Mangkir Beruntun AND Sisa Masa Studi = Menipis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D6) |
| D19 | IF Status = Mangkir Beruntun AND Sisa Masa Studi = Kritis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D6/D7) |
| D20 | IF Status = Mangkir Beruntun AND Sisa Masa Studi = Habis THEN Risiko\_Administrasi = TINGGI | TINGGI | 95 | ✅ (via D6/D8) |

**Pola dominan:** Mangkir 1x atau Beruntun → selalu TINGGI (8 rules). Sisa = Habis atau Kritis → selalu TINGGI (10 rules). Gap nyata hanya satu: **D6** (Cuti Non-Akademik + Menipis) belum punya rule eksplisit, direkomendasikan ditambahkan ke `administratif_evaluation.py`.

---

## Rules Keputusan Akhir (Agregasi Final)

Setelah ketiga sub-sistem menghasilkan skor Z masing-masing, keputusan akhir ditentukan oleh dua mekanisme yang bekerja bersamaan: **skor numerik** (max) dan **kategori verbal** (worst-case).

### Mekanisme 1 — Skor Akhir Numerik

```latex
\text{Skor\_Akhir} = \max(Z_{\text{Akademik}},\; Z_{\text{Kehadiran}},\; Z_{\text{Administratif}})
```

Sub-sistem yang tidak memiliki data dilewati (tidak masuk perhitungan max).

### Mekanisme 2 — Klasifikasi Kategori per Sub-Sistem

Setiap skor Z sub-sistem dipetakan ke kategori:

| Rentang Z | Kategori |
| --- | --- |
| 0 ≤ Z ≤ 22.5 | AMAN |
| 22.5 < Z ≤ 50 | RENDAH |
| 50 < Z ≤ 80 | SEDANG |
| Z > 80 | TINGGI |

### Rules IF–THEN Keputusan Akhir (16 Kombinasi)

Variabel input: **Kategori\_Akademik** × **Kategori\_Kehadiran** × **Kategori\_Administratif**, masing-masing ∈ {AMAN, RENDAH, SEDANG, TINGGI} = 4 × 4 × 4 = **64 kombinasi teoritis**.

Namun karena agregasi memakai prinsip **worst-case** (kategori terburuk menang), seluruh 64 kombinasi diringkas menjadi 16 rules berdasarkan kategori terburuk yang muncul:

#### F-AMAN: Semua sub-sistem = AMAN (1 rule)

| # | Rule IF–THEN | Output |
| --- | --- | --- |
| F1 | IF Kategori\_Akademik = AMAN AND Kategori\_Kehadiran = AMAN AND Kategori\_Administratif = AMAN THEN Profil\_Risiko = AMAN | AMAN |

#### F-RENDAH: Terburuk = RENDAH, tidak ada SEDANG/TINGGI (7 rules)

| # | Rule IF–THEN | Output |
| --- | --- | --- |
| F2 | IF Kategori\_Akademik = RENDAH AND Kategori\_Kehadiran = AMAN AND Kategori\_Administratif = AMAN THEN Profil\_Risiko = RENDAH | RENDAH |
| F3 | IF Kategori\_Akademik = AMAN AND Kategori\_Kehadiran = RENDAH AND Kategori\_Administratif = AMAN THEN Profil\_Risiko = RENDAH | RENDAH |
| F4 | IF Kategori\_Akademik = AMAN AND Kategori\_Kehadiran = AMAN AND Kategori\_Administratif = RENDAH THEN Profil\_Risiko = RENDAH | RENDAH |
| F5 | IF Kategori\_Akademik = RENDAH AND Kategori\_Kehadiran = RENDAH AND Kategori\_Administratif = AMAN THEN Profil\_Risiko = RENDAH | RENDAH |
| F6 | IF Kategori\_Akademik = RENDAH AND Kategori\_Kehadiran = AMAN AND Kategori\_Administratif = RENDAH THEN Profil\_Risiko = RENDAH | RENDAH |
| F7 | IF Kategori\_Akademik = AMAN AND Kategori\_Kehadiran = RENDAH AND Kategori\_Administratif = RENDAH THEN Profil\_Risiko = RENDAH | RENDAH |
| F8 | IF Kategori\_Akademik = RENDAH AND Kategori\_Kehadiran = RENDAH AND Kategori\_Administratif = RENDAH THEN Profil\_Risiko = RENDAH | RENDAH |

#### F-SEDANG: Terburuk = SEDANG, tidak ada TINGGI (19 rules — diringkas)

Semua kombinasi di mana setidaknya satu sub-sistem = SEDANG dan tidak ada yang = TINGGI, sisanya ∈ {AMAN, RENDAH, SEDANG}:

| # | Rule IF–THEN (bentuk ringkas) | Output |
| --- | --- | --- |
| F9 | IF (Akademik = SEDANG OR Kehadiran = SEDANG OR Administratif = SEDANG) AND NOT (Akademik = TINGGI OR Kehadiran = TINGGI OR Administratif = TINGGI) THEN Profil\_Risiko = SEDANG | SEDANG |

Expansi eksplisit (19 kombinasi unik — satu sub-sistem hingga tiga sub-sistem bernilai SEDANG, sisanya AMAN/RENDAH):

| # | Akademik | Kehadiran | Administratif | Output |
| --- | --- | --- | --- | --- |
| F9a | SEDANG | AMAN | AMAN | SEDANG |
| F9b | AMAN | SEDANG | AMAN | SEDANG |
| F9c | AMAN | AMAN | SEDANG | SEDANG |
| F9d | SEDANG | RENDAH | AMAN | SEDANG |
| F9e | SEDANG | AMAN | RENDAH | SEDANG |
| F9f | RENDAH | SEDANG | AMAN | SEDANG |
| F9g | AMAN | SEDANG | RENDAH | SEDANG |
| F9h | RENDAH | AMAN | SEDANG | SEDANG |
| F9i | AMAN | RENDAH | SEDANG | SEDANG |
| F9j | SEDANG | SEDANG | AMAN | SEDANG |
| F9k | SEDANG | AMAN | SEDANG | SEDANG |
| F9l | AMAN | SEDANG | SEDANG | SEDANG |
| F9m | SEDANG | RENDAH | RENDAH | SEDANG |
| F9n | RENDAH | SEDANG | RENDAH | SEDANG |
| F9o | RENDAH | RENDAH | SEDANG | SEDANG |
| F9p | SEDANG | SEDANG | RENDAH | SEDANG |
| F9q | SEDANG | RENDAH | SEDANG | SEDANG |
| F9r | RENDAH | SEDANG | SEDANG | SEDANG |
| F9s | SEDANG | SEDANG | SEDANG | SEDANG |

#### F-TINGGI: Ada minimal satu sub-sistem = TINGGI (37 rules — diringkas)

Semua kombinasi di mana setidaknya satu sub-sistem = TINGGI, sisanya bebas ∈ {AMAN, RENDAH, SEDANG, TINGGI}:

| # | Rule IF–THEN (bentuk ringkas) | Output |
| --- | --- | --- |
| F10 | IF Kategori\_Akademik = TINGGI OR Kategori\_Kehadiran = TINGGI OR Kategori\_Administratif = TINGGI THEN Profil\_Risiko = TINGGI | TINGGI |

Ini mencakup 37 kombinasi (64 total − 1 AMAN − 7 RENDAH − 19 SEDANG = 37).

### Implementasi Python (worst-case priority)

```latex
\text{Profil\_Akhir} = \max_{\text{kategori}}(\text{Kategori\_Akademik},\; \text{Kategori\_Kehadiran},\; \text{Kategori\_Administratif})
```

Urutan prioritas: TINGGI (95) > SEDANG (65) > RENDAH (35) > AMAN (10).

Dalam kode, `FinalResult.profile` di `final_result_evaluation.py` memakai
`max` dengan prioritas TINGGI > SEDANG > RENDAH > AMAN.

### Penanganan Sub-Sistem Tidak Aktif

| Kondisi | Perilaku |
| --- | --- |
| Semua sub-sistem aktif | max dari 3 skor |
| Satu sub-sistem tidak ada data | max dari 2 skor |
| Dua sub-sistem tidak ada data | skor dari 1 sub-sistem |
| Semua tidak ada data | TIDAK ADA DATA |

## Rekapitulasi Seluruh Rules

| Sub-Sistem | Kombinasi | Implementasi |
| :--- | :---: | :--- |
| Akademik | 18 | `min(mu...)` di `akademik_evaluation.py` |
| Kehadiran | 48 | `min(mu...)` di `kehadiran_evaluation.py` |
| Administratif | 20 | `min(mu...)` di `administratif_evaluation.py` |
| **Total** | **86** | **86 rule min/max** |
