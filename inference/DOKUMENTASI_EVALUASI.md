# Dokumentasi Evaluasi dan Pengambilan Keputusan

Dokumen ini menjelaskan alur lengkap sistem inferensi Fuzzy Sugeno:

1. pengambilan data dari database,
2. pembobotan fitur crisp,
3. klasifikasi derajat keanggotaan \(\mu\),
4. evaluasi rule,
5. evaluasi Sugeno,
6. keputusan akhir dan penyimpanan hasil.

Dokumen pendukung:

- Basis aturan lengkap 86 kombinasi: [`Rule Base Lengkap IF-THEN Fuzzy Sugeno Profil Risiko Akademik PNJ.md`](Rule%20Base%20Lengkap%20IF-THEN%20Fuzzy%20Sugeno%20Profil%20Risiko%20Akademik%20PNJ.md)
- Matriks rules dan relevansi: [`MATRIKS_RULES.md`](MATRIKS_RULES.md)
- LaTeX fungsi keanggotaan: [`membership_functions.tex`](membership_functions.tex)
- Contoh perhitungan komprehensif AMAN/SEDANG: [`contoh_perhitungan.tex`](contoh_perhitungan.tex)
- Fuzzifikasi \(\mu\) Demo Sedang: [`contoh_fuzzifikasi_sedang.tex`](contoh_fuzzifikasi_sedang.tex)

`delta_ips` tidak dipakai karena tidak ada aturan tertulis yang mengaitkan
perubahan IPS dengan risiko akademik.

## 1. Peta alur

```text
Database.mdf
    |
    v
process_evaluation.py
  - query mahasiswa
  - query riwayat studi
  - query detail mata kuliah
  - pembobotan fitur crisp
    |
    +--> Akademik      (klasifikasi mu -> rule -> Sugeno)
    +--> Kehadiran     (klasifikasi mu -> rule -> Sugeno)
    +--> Administratif (klasifikasi mu -> rule -> Sugeno)
    |
    v
FinalResult (final_result_evaluation.py)
  - evaluasi rule keputusan akhir
  - skor akhir
  - profil akhir
    |
    v
export.py / database.py -> report.csv / hasil_fuzzy
```

| Tahap | File |
| :--- | :--- |
| Pengambilan data dan pembobotan fitur | `process_evaluation.py` |
| Klasifikasi \(\mu\), Sugeno, kategori | `subsystem.py` |
| Evaluasi rule akademik | `akademik_evaluation.py` |
| Evaluasi rule kehadiran | `kehadiran_evaluation.py` |
| Evaluasi rule administratif | `administratif_evaluation.py` |
| Evaluasi rule keputusan akhir | `final_result_evaluation.py` |
| Fungsi keanggotaan | `membership.py` |
| Ekspor CSV | `export.py` |
| Simpan ke database | `database.py` |

## 2. Pengambilan data

`process_evaluation.py` menjalankan tiga query.

### 2.1 Data mahasiswa

```sql
SELECT m.nim, m.nama, p.nama AS prodi, j.kode AS jenjang,
       j.masa_studi_maksimal, m.angkatan, m.kelas,
       m.semester_berjalan, m.masa_studi
FROM mahasiswa m
INNER JOIN prodi p ON p.id = m.id_prodi
INNER JOIN jenjang j ON j.id = p.id_jenjang
ORDER BY m.nim
```

Sumber: `mahasiswa`, `prodi`, `jenjang`.

### 2.2 Riwayat studi

```sql
SELECT r.id, r.nim, t.tahun_mulai, t.tahun_selesai,
       t.semester AS ta_semester, r.semester, r.mengulang,
       r.status, r.ips, r.ipk
FROM riwayat_studi r
INNER JOIN tahun_akademik t ON t.id = r.id_tahun_akademik
ORDER BY r.nim, t.tahun_mulai, t.tahun_selesai,
         CASE t.semester WHEN 'GANJIL' THEN 1 ELSE 2 END,
         r.semester, r.id
```

Sumber: `riwayat_studi`, `tahun_akademik`.

Data diurutkan per NIM lalu per periode. Riwayat terakhir dipakai sebagai
periode berjalan.

### 2.3 Detail mata kuliah

```sql
SELECT d.id_riwayat_studi, d.nilai_akhir, d.alfa, d.izin,
       d.sakit, d.telat, mk.kategori, mk.sks
FROM detail_mk d
INNER JOIN mk_prodi mp ON mp.id = d.id_mk_prodi
INNER JOIN mata_kuliah mk ON mk.id = mp.id_mk
ORDER BY d.id_riwayat_studi, d.id
```

Sumber: `detail_mk`, `mk_prodi`, `mata_kuliah`.

Detail dikelompokkan berdasarkan `id_riwayat_studi`. Sub-sistem kehadiran hanya
memakai detail dari riwayat terakhir.

## 3. Pembobotan fitur crisp

Fitur dibentuk oleh `build_one()` di `process_evaluation.py`.

| Kunci fitur | Sumber | Rumus |
| :--- | :--- | :--- |
| `ips` | `riwayat_studi.ips`, fallback `ipk` | Nilai terakhir yang tersedia |
| `penalti` | `detail_mk.nilai_akhir` | Penalti D/E, maksimum 10 |
| `jumlah_d` | detail MK | Jumlah nilai D |
| `jumlah_e` | detail MK | Jumlah nilai E |
| `mengulang` | `riwayat_studi.mengulang` | `0/1` |
| `max_alfa` | `detail_mk.alfa` | `max(alfa) / 16 x 100%` |
| `menit` | `alfa + telat` | `sum((alfa + telat) x sks x 50)` |
| `jam` | `alfa + izin + sakit` | `sum((alfa + izin + sakit) x sks x 50) / 60` |
| `status_kode` | `riwayat_studi.status` | Kode 0-4 |
| `sisa` | `jenjang.masa_studi_maksimal - mahasiswa.masa_studi` | Minimal 0 |
| `jumlah_mk` | detail MK terakhir | Jumlah mata kuliah |

### 3.1 Penalti nilai

Nilai D dan E dihitung dengan bobot berikut:

```text
Penalti = (1 x D_UMUM) + (3 x D_MPK) + (3 x D_MKKU) + (3 x E)
```

| Komponen | Arti | Bobot |
| :--- | :--- | :---: |
| `D_UMUM` | Jumlah nilai D pada mata kuliah `UMUM` | 1 |
| `D_MPK` | Jumlah nilai D pada mata kuliah `MPK` | 3 |
| `D_MKKU` | Jumlah nilai D pada mata kuliah `MKKU` | 3 |
| `E` | Jumlah nilai E dari semua kategori | 3 |

Contoh:

```text
D_UMUM = 1, D_MPK = 1, D_MKKU = 1, E = 1
Penalti = (1 x 1) + (3 x 1) + (3 x 1) + (3 x 1) = 10
```

Total penalti dibatasi maksimum 10. Nilai ini menjadi input
`kualitas_nilai` pada sub-sistem akademik.

### 3.2 Status registrasi

| Status DB | Kondisi | Kode |
| :--- | :--- | :---: |
| `aktif` | - | 0 |
| `cuti` | - | 1 |
| `cuti_akademik` | - | 2 |
| `mangkir` | 1 semester terakhir | 3 |
| `mangkir` | >= 2 semester beruntun | 4 |

Status yang tidak dikenal dianggap kode 0 dan dicatat di `catatan`.

## 4. Fuzzifikasi

Fuzzifikasi dilakukan oleh `Subsystem.evaluate()` di `subsystem.py`:

```python
memberships = fuzzify_all(values, self.sets)
```

Nilai crisp dibatasi dulu ke `RANGE` variabel, lalu dihitung derajat
keanggotaan setiap himpunan. `SETS` disimpan di masing-masing file evaluasi.

### 4.1 Fungsi keanggotaan

`membership.py` menyediakan class `MembershipFunction`:

```python
MembershipFunction.linear_up(x, a, b)
MembershipFunction.linear_down(x, a, b)
MembershipFunction.triangle(x, a, b, c)
MembershipFunction.trapezoid(x, a, b, c, d)
MembershipFunction.singleton(x, value)
```

`singleton` dipakai untuk variabel diskrit seperti status dan pengulangan.

### 4.2 Himpunan per sub-sistem

#### Akademik

| Variabel | Himpunan | Fungsi |
| :--- | :--- | :--- |
| `ips` | Kurang | linear down `1.8-2.0` |
| | Cukup | trapezoid `1.8-2.0-2.8-3.0` |
| | Baik | linear up `2.8-3.0` |
| `kualitas_nilai` | Bersih | linear down `0.5-1.0` |
| | Toleransi | trapezoid `0.5-1.0-2.0-2.5` |
| | Tidak Lulus | linear up `2.0-3.0` |
| `pengulangan` | Normal | singleton 0 |
| | Mengulang | singleton 1 |

#### Kehadiran

| Variabel | Himpunan | Fungsi |
| :--- | :--- | :--- |
| `alfa_mk` | Sedikit | linear down `8-10` |
| | Sedang | trapezoid `8-10-18-20` |
| | Banyak | linear up `18-20` |
| `akumulasi_menit` | Sedikit | linear down `325-375` |
| | Sedang | trapezoid `325-375-700-750` |
| | Banyak (SP I) | trapezoid `700-750-1450-1500` |
| | Kritis (SP II/III/DO) | linear up `1450-1500` |
| `jam_gabungan` | Sedikit | linear down `33-38` |
| | Sedang | trapezoid `33-38-70-76` |
| | Banyak | trapezoid `70-76-108-114` |
| | Melebihi Batas | linear up `108-114` |

#### Administratif

| Variabel | Himpunan | Fungsi |
| :--- | :--- | :--- |
| `status` | Aktif Normal | singleton 0 |
| | Cuti Non-Akademik | singleton 1 |
| | Cuti Akademik | singleton 2 |
| | Mangkir 1x | singleton 3 |
| | Mangkir Beruntun | singleton 4 |
| `sisa_masa_studi` | Habis | linear down `0.5-1.0` |
| | Kritis | triangle `0.5-1.0-2.0` |
| | Menipis | trapezoid `1.5-2.0-3.0-4.0` |
| | Longgar | linear up `3.0-4.0` |

## 5. Evaluasi rule

Setiap sub-sistem punya satu method `rules(mu, values)` yang mengembalikan
daftar `(alpha, Output.X)`. Kekuatan tiap rule dihitung dengan operasi fuzzy:
AND memakai `min`, OR memakai `max`, NOT memakai `1 - mu`. Contoh:

```python
rule_1 = min(
    mu["ips"]["Baik"], mu["kualitas_nilai"]["Bersih"], mu["pengulangan"]["Normal"]
)
```

Aturan **tidak berhenti pada kecocokan pertama**; semua rule dievaluasi lalu
digabung dengan Sugeno.

Setiap rule memakai enum `Output` (`Output.AMAN=10`, `Output.RENDAH=35`,
`Output.SEDANG=65`, `Output.TINGGI=95`). Jumlah: 8 variabel input, 4 output
Sugeno, **86 rule kombinasi** (18 akademik, 48 kehadiran, 20 administratif).
Matriks lengkap ada di [`MATRIKS_RULES.md`](MATRIKS_RULES.md).

Urutan himpunan risiko pada setiap aturan:

```text
10 = AMAN
35 = RENDAH
65 = SEDANG
95 = TINGGI
```

Semakin tinggi nilai konsekuensi, semakin tinggi risiko.

### 5.1 Operator fuzzy

| Operator | Implementasi |
| :--- | :--- |
| AND | `min(...)` |
| OR | `max(...)` |
| NOT | `1 - nilai` |

Kekuatan aturan (`alpha`) dihitung dari kombinasi derajat keanggotaan sesuai
kondisi rule.

### 5.2 Matriks Akademik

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

\* Kombinasi Cukup–Toleransi–Normal menjadi SEDANG bila penalti `>= 2`,
selain itu RENDAH.

### 5.3 Matriks Kehadiran

Alfa Sedikit:

| Menit | Jam Sedikit | Jam Sedang | Jam Banyak | Jam Melebihi |
| :--- | :---: | :---: | :---: | :---: |
| Sedikit | AMAN | RENDAH | SEDANG | TINGGI |
| Sedang | RENDAH | RENDAH | SEDANG | TINGGI |
| Banyak (SP I) | SEDANG | SEDANG | SEDANG | TINGGI |
| Kritis (SP II/III/DO) | TINGGI | TINGGI | TINGGI | TINGGI |

Alfa Sedang:

| Menit | Jam Sedikit | Jam Sedang | Jam Banyak | Jam Melebihi |
| :--- | :---: | :---: | :---: | :---: |
| Sedikit | RENDAH | RENDAH | SEDANG | TINGGI |
| Sedang | RENDAH | RENDAH | SEDANG | TINGGI |
| Banyak (SP I) | SEDANG | SEDANG | SEDANG | TINGGI |
| Kritis (SP II/III/DO) | TINGGI | TINGGI | TINGGI | TINGGI |

Alfa Banyak: seluruh 16 kombinasi Menit × Jam menghasilkan TINGGI.

### 5.4 Matriks Administratif

| Status | Sisa Longgar | Sisa Menipis | Sisa Kritis | Sisa Habis |
| :--- | :---: | :---: | :---: | :---: |
| Aktif Normal | AMAN | SEDANG | TINGGI | TINGGI |
| Cuti Non-Akademik | RENDAH | SEDANG | TINGGI | TINGGI |
| Cuti Akademik | SEDANG | SEDANG | TINGGI | TINGGI |
| Mangkir 1x | TINGGI | TINGGI | TINGGI | TINGGI |
| Mangkir Beruntun | TINGGI | TINGGI | TINGGI | TINGGI |

## 6. Defuzzifikasi Sugeno

Setelah semua aturan dievaluasi:

```text
Z = sum(alpha_i * z_i) / sum(alpha_i)
```

Implementasi ada di `subsystem.sugeno()`.

Contoh:

| Aturan | Alpha | Z |
| :--- | :---: | :---: |
| Rendah | 1.0 | 35 |
| Sedang | 1.0 | 65 |

```text
Z = (1.0 x 35 + 1.0 x 65) / (1.0 + 1.0) = 50
```

Jika tidak ada aturan aktif, `skor` sub-sistem menjadi `None`.

## 7. Klasifikasi hirarki sub-sistem

Setiap skor sub-sistem dipetakan ke kategori di `subsystem.category()`:

```python
if score <= 22.5:
    return AMAN
if score <= 50:
    return RENDAH
if score <= 80:
    return SEDANG
return TINGGI
```

| Rentang skor | Kategori |
| :--- | :--- |
| `0 <= skor <= 22.5` | AMAN |
| `22.5 < skor <= 50` | RENDAH |
| `50 < skor <= 80` | SEDANG |
| `skor > 80` | TINGGI |

Hasil tiap sub-sistem:

```python
{"skor": 50.0, "kategori": "RENDAH"}
```

Sub-sistem yang tidak punya data atau tidak punya aturan aktif tidak masuk
perhitungan akhir.

## 8. Klasifikasi akhir

Keputusan akhir ditentukan di `final_result_evaluation.py`.

### 8.1 Skor akhir

```python
@property
def score(self):
    return max(result["skor"] for result in self.subsystems())
```

Skor akhir adalah **nilai maksimum** dari sub-sistem yang tersedia.

### 8.2 Profil akhir

```python
@property
def profile(self):
    categories = [result["kategori"] for result in self.subsystems()]
    if not categories:
        return TIDAK_ADA_DATA
    priority = {AMAN: 0, RENDAH: 1, SEDANG: 2, TINGGI: 3}
    return max(categories, key=priority.get)
```

Profil akhir memakai **worst-case priority**:

```text
TINGGI > SEDANG > RENDAH > AMAN
```

Artinya, jika satu sub-sistem berisiko TINGGI, profil akhir tetap TINGGI
walaupun sub-sistem lain AMAN.

### 8.3 Kondisi tanpa data

`TIDAK ADA DATA` dipakai jika tidak ada satu pun sub-sistem yang menghasilkan
skor.

Sub-sistem dilewati jika:

- IPS/IPK kosong → akademik dilewati,
- tidak ada detail mata kuliah → kehadiran dilewati,
- tidak ada periode riwayat → administratif dilewati.

### 8.4 Output akhir

`FinalResult.to_dict()` menghasilkan:

```python
{
    "fitur": fitur,
    "akademik": hasil_akademik,
    "kehadiran": hasil_kehadiran,
    "administrasi": hasil_administratif,
    "skor": skor_akhir,
    "profil": profil_akhir,
}
```

`export.py` menuliskan hasil ini ke `report.csv`. Dengan `--save`,
`Database.save_results()` menyimpannya ke tabel `hasil_fuzzy`.

## 9. Ringkasan keputusan

```text
Ambil data
  -> pembobotan fitur crisp
  -> klasifikasi mu per sub-sistem
  -> evaluasi rule (min/max)
  -> evaluasi Sugeno per sub-sistem
  -> kategori per sub-sistem
  -> evaluasi rule keputusan akhir
  -> skor akhir = max(skor sub-sistem)
  -> profil akhir = kategori terburuk
  -> simpan CSV / hasil_fuzzy
```

Titik keputusan utama:

| Keputusan | Lokasi |
| :--- | :--- |
| Skor sub-sistem | `subsystem.sugeno()` |
| Kategori sub-sistem | `subsystem.category()` |
| Skor akhir | `FinalResult.score` |
| Profil akhir | `FinalResult.profile` |
| Profil tanpa data | `FinalResult.profile` |
