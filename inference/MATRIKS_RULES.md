# Matriks Rules dan Relevansi

Dokumen ini memetakan setiap aturan fuzzy ke enum output, nilai Sugeno,
kondisi rule, dan alasan relevansi terhadap risiko akademik.

Tidak ada aturan yang memakai `delta_ips` atau tren IPS. Variabel akademik yang
dipakai hanya IPS saat ini, kualitas nilai D/E, dan status mengulang.

## Ringkasan jumlah

| Komponen | Jumlah |
| :--- | :---: |
| Variabel input | 8 |
| Output Sugeno | 4 |
| Rule total | 24 |
| Rule akademik | 7 |
| Rule kehadiran | 9 |
| Rule administratif | 8 |

Output Sugeno: `AMAN`, `RENDAH`, `SEDANG`, `TINGGI`. Selain itu ada label
`TIDAK ADA DATA` untuk kondisi tanpa sub-sistem yang dapat dihitung.

## Enum output rule

```python
class Output(IntEnum):
    AMAN = 10
    RENDAH = 35
    SEDANG = 65
    TINGGI = 95
```

| Enum | Nilai | Kategori |
| :--- | :---: | :--- |
| `Output.AMAN` | 10 | AMAN |
| `Output.RENDAH` | 35 | RENDAH |
| `Output.SEDANG` | 65 | SEDANG |
| `Output.TINGGI` | 95 | TINGGI |

## Legenda kondisi

- `∧` = AND, dihitung dengan `min`
- `∨` = OR, dihitung dengan `max`
- `¬` = NOT, dihitung dengan `1 - nilai`
- `–` = tidak menjadi syarat aturan
- `¬Tinggi` pada menit = NOT (Banyak SP I ∨ Kritis)
- `¬Tinggi` pada jam = NOT (Banyak ∨ Melebihi Batas)

## 1. Akademik

| Kode | Output | Z | IPS | Kualitas Nilai | Mengulang | Rule |
| :--- | :--- | :---: | :--- | :--- | :--- | :--- |
| A1 | `Output.AMAN` | 10 | Baik | Bersih | Normal | `aman` |
| A2 | `Output.RENDAH` | 35 | Cukup | Bersih | Normal | `rendah_nilai_bersih` |
| A3 | `Output.RENDAH` | 35 | Cukup | Toleransi | Normal | `rendah_nilai_toleransi` |
| A4 | `Output.SEDANG` | 65 | – | Toleransi dengan penalti >= 2 | – | `sedang_penalti_dua` |
| A5 | `Output.TINGGI` | 95 | Kurang | – | – | `tinggi_ips_kurang` |
| A6 | `Output.TINGGI` | 95 | – | Tidak Lulus | – | `tinggi_tidak_lulus` |
| A7 | `Output.TINGGI` | 95 | – | – | Mengulang | `tinggi_mengulang` |

## 2. Kehadiran

| Kode | Output | Z | Alfa | Menit | Jam | Rule |
| :--- | :--- | :---: | :--- | :--- | :--- | :--- |
| H1 | `Output.AMAN` | 10 | Sedikit | Sedikit | Sedikit | `aman` |
| H2 | `Output.RENDAH` | 35 | Sedang | ¬Tinggi | ¬Tinggi | `rendah_alfa_sedang` |
| H3 | `Output.RENDAH` | 35 | ¬Banyak | Sedang | ¬Tinggi | `rendah_menit_sedang` |
| H4 | `Output.RENDAH` | 35 | ¬Banyak | ¬Tinggi | Sedang | `rendah_jam_sedang` |
| H5 | `Output.SEDANG` | 65 | ¬Banyak | Banyak (SP I) | – | `sedang_menit_banyak` |
| H6 | `Output.SEDANG` | 65 | ¬Banyak | – | Banyak | `sedang_jam_banyak` |
| H7 | `Output.TINGGI` | 95 | Banyak | – | – | `tinggi_alfa_banyak` |
| H8 | `Output.TINGGI` | 95 | – | Kritis (SP II/III/DO) | – | `tinggi_menit_kritis` |
| H9 | `Output.TINGGI` | 95 | – | – | Melebihi Batas | `tinggi_jam_melebihi` |

## 3. Administratif

| Kode | Output | Z | Status | Sisa Masa Studi | Rule |
| :--- | :--- | :---: | :--- | :--- | :--- |
| D1 | `Output.AMAN` | 10 | Aktif Normal | Longgar | `aman` |
| D2 | `Output.RENDAH` | 35 | Cuti Non-Akademik | Longgar | `rendah_cuti` |
| D3 | `Output.SEDANG` | 65 | Cuti Akademik | – | `sedang_cuti_akademik` |
| D4 | `Output.SEDANG` | 65 | – | Menipis | `sedang_sisa_menipis` |
| D5 | `Output.TINGGI` | 95 | Mangkir 1x | – | `tinggi_mangkir` |
| D6 | `Output.TINGGI` | 95 | Mangkir Beruntun | – | `tinggi_mangkir_beruntun` |
| D7 | `Output.TINGGI` | 95 | – | Kritis | `tinggi_sisa_kritis` |
| D8 | `Output.TINGGI` | 95 | – | Habis | `tinggi_sisa_habis` |

## 4. Relevansi aturan

### Akademik

| Kode | Output | Relevansi |
| :--- | :--- | :--- |
| A1 | `Output.AMAN` | IPS baik, nilai bersih, dan tidak mengulang menunjukkan kondisi akademik aman. |
| A2 | `Output.RENDAH` | IPS cukup dengan nilai bersih masih berisiko rendah, tetapi perlu pemantauan. |
| A3 | `Output.RENDAH` | IPS cukup disertai nilai D/E meningkatkan risiko menjadi rendah. |
| A4 | `Output.SEDANG` | Penalti D/E minimal 2 menandakan toleransi nilai yang perlu diwaspadai. |
| A5 | `Output.TINGGI` | IPS kurang merupakan indikator langsung risiko akademik tinggi. |
| A6 | `Output.TINGGI` | Nilai tidak lulus (D MPK/MKKU atau E) menunjukkan kegagalan mata kuliah. |
| A7 | `Output.TINGGI` | Riwayat mengulang menunjukkan hambatan akademik berulang. |

### Kehadiran

| Kode | Output | Relevansi |
| :--- | :--- | :--- |
| H1 | `Output.AMAN` | Alfa, menit, dan jam rendah menunjukkan kehadiran aman. |
| H2 | `Output.RENDAH` | Alfa sedang berisiko rendah selama menit dan jam tidak tinggi. |
| H3 | `Output.RENDAH` | Akumulasi menit sedang berisiko rendah selama alfa dan jam tidak tinggi. |
| H4 | `Output.RENDAH` | Jam ketidakhadiran sedang berisiko rendah selama alfa dan menit tidak tinggi. |
| H5 | `Output.SEDANG` | Menit SP I menunjukkan ketidakhadiran menengah yang perlu ditindaklanjuti. |
| H6 | `Output.SEDANG` | Jam banyak menunjukkan ketidakhadiran menengah yang perlu ditindaklanjuti. |
| H7 | `Output.TINGGI` | Alfa banyak merupakan pelanggaran kehadiran berat. |
| H8 | `Output.TINGGI` | Menit kritis mengarah pada SP II/III/DO. |
| H9 | `Output.TINGGI` | Jam melebihi batas menunjukkan ketidakhadiran sangat berat. |

### Administratif

| Kode | Output | Relevansi |
| :--- | :--- | :--- |
| D1 | `Output.AMAN` | Status aktif dan masa studi longgar menunjukkan kondisi administratif aman. |
| D2 | `Output.RENDAH` | Cuti non-akademik dengan masa studi longgar berisiko rendah. |
| D3 | `Output.SEDANG` | Cuti akademik memerlukan perhatian administratif. |
| D4 | `Output.SEDANG` | Sisa masa studi menipis meningkatkan risiko keterlambatan studi. |
| D5 | `Output.TINGGI` | Mangkir satu semester berisiko tinggi. |
| D6 | `Output.TINGGI` | Mangkir beruntun berisiko sangat tinggi. |
| D7 | `Output.TINGGI` | Sisa masa studi kritis berisiko tinggi. |
| D8 | `Output.TINGGI` | Sisa masa studi habis berisiko tinggi. |

## 5. Agregasi dan klasifikasi

Setiap sub-sistem memakai Sugeno:

```text
Z = sum(alpha_i * z_i) / sum(alpha_i)
```

Kategori sub-sistem:

| Skor | Kategori |
| :--- | :--- |
| `<= 22.5` | AMAN |
| `22.5 < skor <= 50` | RENDAH |
| `50 < skor <= 80` | SEDANG |
| `> 80` | TINGGI |

Keputusan akhir:

```text
Skor_Akhir = max(Z_Akademik, Z_Kehadiran, Z_Administrasi)
Profil_Akhir = kategori terburuk (TINGGI > SEDANG > RENDAH > AMAN)
```

Jika tidak ada sub-sistem yang menghasilkan skor, profil menjadi
`TIDAK ADA DATA`.
