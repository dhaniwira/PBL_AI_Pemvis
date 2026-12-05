# Matriks Rules dan Relevansi

Dokumen ini memetakan 86 kombinasi rule Fuzzy Sugeno ke output enum dan
nilai Sugeno. Setiap kombinasi ditulis sebagai blok `if` eksplisit di file
evaluasinya.

Tidak ada aturan yang memakai `delta_ips` atau tren IPS. Variabel akademik yang
dipakai hanya IPS saat ini, kualitas nilai D/E, dan status mengulang.

## Ringkasan jumlah

| Komponen | Jumlah |
| :--- | :---: |
| Variabel input | 8 |
| Output Sugeno | 4 |
| Rule total | 86 |
| Rule akademik | 18 |
| Rule kehadiran | 48 |
| Rule administratif | 20 |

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

## Legenda

- Setiap sel adalah output rule untuk kombinasi kategori tersebut.
- `α` rule = `min` derajat keanggotaan semua kategori pada kombinasi.
- Semua rule dengan `α > 0` ikut dihitung; tidak berhenti pada kecocokan
  pertama.

## 1. Akademik (18 rule)

Variabel: IPS × Kualitas Nilai × Mengulang.

| IPS | Kualitas Nilai | Normal | Mengulang |
| :--- | :--- | :---: | :---: |
| Baik | Bersih | AMAN | TINGGI |
| Baik | Toleransi | RENDAH | TINGGI |
| Baik | Tidak Lulus | TINGGI | TINGGI |
| Cukup | Bersih | RENDAH | TINGGI |
| Cukup | Toleransi | RENDAH / SEDANG* | TINGGI |
| Cukup | Tidak Lulus | TINGGI | TINGGI |
| Kurang | Bersih | TINGGI | TINGGI |
| Kurang | Toleransi | TINGGI | TINGGI |
| Kurang | Tidak Lulus | TINGGI | TINGGI |

\* Cukup–Toleransi–Normal menjadi SEDANG bila penalti `>= 2`, selain itu
RENDAH.

Pola dominan: IPS Kurang, Kualitas Tidak Lulus, atau Mengulang selalu TINGGI.

## 2. Kehadiran (48 rule)

Variabel: Alfa MK × Akumulasi Menit × Jam Gabungan.

### Alfa Sedikit

| Menit | Jam Sedikit | Jam Sedang | Jam Banyak | Jam Melebihi |
| :--- | :---: | :---: | :---: | :---: |
| Sedikit | AMAN | RENDAH | SEDANG | TINGGI |
| Sedang | RENDAH | RENDAH | SEDANG | TINGGI |
| Banyak (SP I) | SEDANG | SEDANG | SEDANG | TINGGI |
| Kritis (SP II/III/DO) | TINGGI | TINGGI | TINGGI | TINGGI |

### Alfa Sedang

| Menit | Jam Sedikit | Jam Sedang | Jam Banyak | Jam Melebihi |
| :--- | :---: | :---: | :---: | :---: |
| Sedikit | RENDAH | RENDAH | SEDANG | TINGGI |
| Sedang | RENDAH | RENDAH | SEDANG | TINGGI |
| Banyak (SP I) | SEDANG | SEDANG | SEDANG | TINGGI |
| Kritis (SP II/III/DO) | TINGGI | TINGGI | TINGGI | TINGGI |

### Alfa Banyak

Seluruh 16 kombinasi Menit × Jam menghasilkan TINGGI.

Pola dominan: Alfa Banyak, Menit Kritis, dan Jam Melebihi Batas selalu TINGGI.
Jam Banyak atau Menit Banyak (SP I) minimal SEDANG.

## 3. Administratif (20 rule)

Variabel: Status × Sisa Masa Studi.

| Status | Sisa Longgar | Sisa Menipis | Sisa Kritis | Sisa Habis |
| :--- | :---: | :---: | :---: | :---: |
| Aktif Normal | AMAN | SEDANG | TINGGI | TINGGI |
| Cuti Non-Akademik | RENDAH | SEDANG | TINGGI | TINGGI |
| Cuti Akademik | SEDANG | SEDANG | TINGGI | TINGGI |
| Mangkir 1x | TINGGI | TINGGI | TINGGI | TINGGI |
| Mangkir Beruntun | TINGGI | TINGGI | TINGGI | TINGGI |

Pola dominan: Mangkir 1x, Mangkir Beruntun, Sisa Kritis, dan Sisa Habis selalu
TINGGI.

## 4. Keputusan akhir

Setiap sub-sistem menghasilkan skor Sugeno:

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

Rule keputusan akhir ditulis sebagai deretan `if` di
`FinalResult.profile`:

```text
jika tidak ada kategori        -> TIDAK ADA DATA
jika ada TINGGI                -> TINGGI
jika ada SEDANG                -> SEDANG
jika ada RENDAH                -> RENDAH
selain itu                     -> AMAN
```

Skor akhir:

```text
Skor_Akhir = max(Z_Akademik, Z_Kehadiran, Z_Administrasi)
```

Profil akhir memakai urutan terburuk: TINGGI > SEDANG > RENDAH > AMAN.

## 5. Relevansi

| Kelompok | Output TINGGI karena | Output SEDANG karena |
| :--- | :--- | :--- |
| Akademik | IPS Kurang, nilai tidak lulus, atau mengulang | penalti D/E minimal 2 pada IPS Cukup |
| Kehadiran | alfa banyak, menit kritis (SP II/III/DO), atau jam melebihi batas | menit SP I atau jam banyak |
| Administratif | mangkir, sisa studi kritis/habis | cuti akademik atau sisa studi menipis |
| Akhir | minimal satu sub-sistem TINGGI | minimal satu sub-sistem SEDANG tanpa TINGGI |

Jika tidak ada sub-sistem yang menghasilkan skor, profil menjadi
`TIDAK ADA DATA`.
