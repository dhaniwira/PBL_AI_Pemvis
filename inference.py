"""
Ekstraksi variabel input Fuzzy Sugeno dari database dan perhitungan
derajat membership (membership function) tiap variabel.
"""
from database import Database
from mu import MU


class FuzzySugenoInference:
    """Menghitung derajat membership 5 variabel input Fuzzy Sugeno."""


    def __init__(self, database=None):
        self.database = database or Database()
        # Titik kurva membership: 4 titik = trapesium, 3 titik = segitiga.
        self.ipk_mu = [
            [0.0, 0.0, 2.0, 2.76],
            [2.0, 2.76, 3.51],
            [2.76, 3.51, 4.0, 4.0]
        ]
        self.ips_mu = [
            [0.0, 0.0, 2.0, 2.5],
            [2.0, 2.75, 3.5],
            [2.75, 3.5, 4.0, 4.0]
        ]
        self.penalti_mu = [
            [0.0, 0.0, 0.0, 1.0],
            [0.0, 1.5, 3.0],
            [2.0, 3.0, 100.0, 100.0]
        ]
        self.cuti_mu = [
            [0.0, 0.0, 0.0, 1.0],
            [0.0, 1.0, 2.0],
            [1.0, 2.0, 14.0, 14.0]
        ]
        self.absen_mu = [
            [0.0, 0.0, 38.0, 76.0],
            [38.0, 76.0, 114.0],
            [76.0, 114.0, 200.0, 200.0]
        ]
        self.risiko_labels = ["Aman", "Rendah", "Sedang", "Tinggi"]

        # Format: [ipk, ips, penalti, ulang, absen, output_z]
        self.rules = [
            # Rule 1 - 27 (IPK=R, IPS=R)
            [0, 0, 0, 0, 0, 100], [0, 0, 0, 0, 1, 100], [0, 0, 0, 0, 2, 100],
            [0, 0, 0, 1, 0, 100], [0, 0, 0, 1, 1, 100], [0, 0, 0, 1, 2, 100],
            [0, 0, 0, 2, 0, 100], [0, 0, 0, 2, 1, 100], [0, 0, 0, 2, 2, 100],
            [0, 0, 1, 0, 0, 100], [0, 0, 1, 0, 1, 100], [0, 0, 1, 0, 2, 100],
            [0, 0, 1, 1, 0, 100], [0, 0, 1, 1, 1, 100], [0, 0, 1, 1, 2, 100],
            [0, 0, 1, 2, 0, 100], [0, 0, 1, 2, 1, 100], [0, 0, 1, 2, 2, 100],
            [0, 0, 2, 0, 0, 100], [0, 0, 2, 0, 1, 100], [0, 0, 2, 0, 2, 100],
            [0, 0, 2, 1, 0, 100], [0, 0, 2, 1, 1, 100], [0, 0, 2, 1, 2, 100],
            [0, 0, 2, 2, 0, 100], [0, 0, 2, 2, 1, 100], [0, 0, 2, 2, 2, 100],

            # Rule 28 - 54 (IPK=R, IPS=C)
            [0, 1, 0, 0, 0, 67],  [0, 1, 0, 0, 1, 67],  [0, 1, 0, 0, 2, 100],
            [0, 1, 0, 1, 0, 100], [0, 1, 0, 1, 1, 100], [0, 1, 0, 1, 2, 100],
            [0, 1, 0, 2, 0, 100], [0, 1, 0, 2, 1, 100], [0, 1, 0, 2, 2, 100],
            [0, 1, 1, 0, 0, 67],  [0, 1, 1, 0, 1, 100], [0, 1, 1, 0, 2, 100],
            [0, 1, 1, 1, 0, 100], [0, 1, 1, 1, 1, 100], [0, 1, 1, 1, 2, 100],
            [0, 1, 1, 2, 0, 100], [0, 1, 1, 2, 1, 100], [0, 1, 1, 2, 2, 100],
            [0, 1, 2, 0, 0, 100], [0, 1, 2, 0, 1, 100], [0, 1, 2, 0, 2, 100],
            [0, 1, 2, 1, 0, 100], [0, 1, 2, 1, 1, 100], [0, 1, 2, 1, 2, 100],
            [0, 1, 2, 2, 0, 100], [0, 1, 2, 2, 1, 100], [0, 1, 2, 2, 2, 100],

            # Rule 55 - 81 (IPK=R, IPS=B)
            [0, 2, 0, 0, 0, 33],  [0, 2, 0, 0, 1, 67],  [0, 2, 0, 0, 2, 100],
            [0, 2, 0, 1, 0, 67],  [0, 2, 0, 1, 1, 100], [0, 2, 0, 1, 2, 100],
            [0, 2, 0, 2, 0, 100], [0, 2, 0, 2, 1, 100], [0, 2, 0, 2, 2, 100],
            [0, 2, 1, 0, 0, 67],  [0, 2, 1, 0, 1, 67],  [0, 2, 1, 0, 2, 100],
            [0, 2, 1, 1, 0, 100], [0, 2, 1, 1, 1, 100], [0, 2, 1, 1, 2, 100],
            [0, 2, 1, 2, 0, 100], [0, 2, 1, 2, 1, 100], [0, 2, 1, 2, 2, 100],
            [0, 2, 2, 0, 0, 100], [0, 2, 2, 0, 1, 100], [0, 2, 2, 0, 2, 100],
            [0, 2, 2, 1, 0, 100], [0, 2, 2, 1, 1, 100], [0, 2, 2, 1, 2, 100],
            [0, 2, 2, 2, 0, 100], [0, 2, 2, 2, 1, 100], [0, 2, 2, 2, 2, 100],

            # Rule 82 - 108 (IPK=C, IPS=R)
            [1, 0, 0, 0, 0, 100], [1, 0, 0, 0, 1, 100], [1, 0, 0, 0, 2, 100],
            [1, 0, 0, 1, 0, 100], [1, 0, 0, 1, 1, 100], [1, 0, 0, 1, 2, 100],
            [1, 0, 0, 2, 0, 100], [1, 0, 0, 2, 1, 100], [1, 0, 0, 2, 2, 100],
            [1, 0, 1, 0, 0, 100], [1, 0, 1, 0, 1, 100], [1, 0, 1, 0, 2, 100],
            [1, 0, 1, 1, 0, 100], [1, 0, 1, 1, 1, 100], [1, 0, 1, 1, 2, 100],
            [1, 0, 1, 2, 0, 100], [1, 0, 1, 2, 1, 100], [1, 0, 1, 2, 2, 100],
            [1, 0, 2, 0, 0, 100], [1, 0, 2, 0, 1, 100], [1, 0, 2, 0, 2, 100],
            [1, 0, 2, 1, 0, 100], [1, 0, 2, 1, 1, 100], [1, 0, 2, 1, 2, 100],
            [1, 0, 2, 2, 0, 100], [1, 0, 2, 2, 1, 100], [1, 0, 2, 2, 2, 100],

            # Rule 109 - 135 (IPK=C, IPS=C)
            [1, 1, 0, 0, 0, 33],  [1, 1, 0, 0, 1, 67],  [1, 1, 0, 0, 2, 100],
            [1, 1, 0, 1, 0, 67],  [1, 1, 0, 1, 1, 100], [1, 1, 0, 1, 2, 100],
            [1, 1, 0, 2, 0, 100], [1, 1, 0, 2, 1, 100], [1, 1, 0, 2, 2, 100],
            [1, 1, 1, 0, 0, 67],  [1, 1, 1, 0, 1, 67],  [1, 1, 1, 0, 2, 100],
            [1, 1, 1, 1, 0, 100], [1, 1, 1, 1, 1, 100], [1, 1, 1, 1, 2, 100],
            [1, 1, 1, 2, 0, 100], [1, 1, 1, 2, 1, 100], [1, 1, 1, 2, 2, 100],
            [1, 1, 2, 0, 0, 100], [1, 1, 2, 0, 1, 100], [1, 1, 2, 0, 2, 100],
            [1, 1, 2, 1, 0, 100], [1, 1, 2, 1, 1, 100], [1, 1, 2, 1, 2, 100],
            [1, 1, 2, 2, 0, 100], [1, 1, 2, 2, 1, 100], [1, 1, 2, 2, 2, 100],

            # Rule 136 - 162 (IPK=C, IPS=B)
            [1, 2, 0, 0, 0, 33],  [1, 2, 0, 0, 1, 33],  [1, 2, 0, 0, 2, 100],
            [1, 2, 0, 1, 0, 67],  [1, 2, 0, 1, 1, 67],  [1, 2, 0, 1, 2, 100],
            [1, 2, 0, 2, 0, 100], [1, 2, 0, 2, 1, 100], [1, 2, 0, 2, 2, 100],
            [1, 2, 1, 0, 0, 33],  [1, 2, 1, 0, 1, 67],  [1, 2, 1, 0, 2, 100],
            [1, 2, 1, 1, 0, 67],  [1, 2, 1, 1, 1, 100], [1, 2, 1, 1, 2, 100],
            [1, 2, 1, 2, 0, 100], [1, 2, 1, 2, 1, 100], [1, 2, 1, 2, 2, 100],
            [1, 2, 2, 0, 0, 100], [1, 2, 2, 0, 1, 100], [1, 2, 2, 0, 2, 100],
            [1, 2, 2, 1, 0, 100], [1, 2, 2, 1, 1, 100], [1, 2, 2, 1, 2, 100],
            [1, 2, 2, 2, 0, 100], [1, 2, 2, 2, 1, 100], [1, 2, 2, 2, 2, 100],

            # Rule 163 - 189 (IPK=B, IPS=R)
            [2, 0, 0, 0, 0, 100], [2, 0, 0, 0, 1, 100], [2, 0, 0, 0, 2, 100],
            [2, 0, 0, 1, 0, 100], [2, 0, 0, 1, 1, 100], [2, 0, 0, 1, 2, 100],
            [2, 0, 0, 2, 0, 100], [2, 0, 0, 2, 1, 100], [2, 0, 0, 2, 2, 100],
            [2, 0, 1, 0, 0, 100], [2, 0, 1, 0, 1, 100], [2, 0, 1, 0, 2, 100],
            [2, 0, 1, 1, 0, 100], [2, 0, 1, 1, 1, 100], [2, 0, 1, 1, 2, 100],
            [2, 0, 1, 2, 0, 100], [2, 0, 1, 2, 1, 100], [2, 0, 1, 2, 2, 100],
            [2, 0, 2, 0, 0, 100], [2, 0, 2, 0, 1, 100], [2, 0, 2, 0, 2, 100],
            [2, 0, 2, 1, 0, 100], [2, 0, 2, 1, 1, 100], [2, 0, 2, 1, 2, 100],
            [2, 0, 2, 2, 0, 100], [2, 0, 2, 2, 1, 100], [2, 0, 2, 2, 2, 100],

            # Rule 190 - 216 (IPK=B, IPS=C)
            [2, 1, 0, 0, 0, 33],  [2, 1, 0, 0, 1, 33],  [2, 1, 0, 0, 2, 100],
            [2, 1, 0, 1, 0, 67],  [2, 1, 0, 1, 1, 67],  [2, 1, 0, 1, 2, 100],
            [2, 1, 0, 2, 0, 100], [2, 1, 0, 2, 1, 100], [2, 1, 0, 2, 2, 100],
            [2, 1, 1, 0, 0, 33],  [2, 1, 1, 0, 1, 67],  [2, 1, 1, 0, 2, 100],
            [2, 1, 1, 1, 0, 67],  [2, 1, 1, 1, 1, 100], [2, 1, 1, 1, 2, 100],
            [2, 1, 1, 2, 0, 100], [2, 1, 1, 2, 1, 100], [2, 1, 1, 2, 2, 100],
            [2, 1, 2, 0, 0, 100], [2, 1, 2, 0, 1, 100], [2, 1, 2, 0, 2, 100],
            [2, 1, 2, 1, 0, 100], [2, 1, 2, 1, 1, 100], [2, 1, 2, 1, 2, 100],
            [2, 1, 2, 2, 0, 100], [2, 1, 2, 2, 1, 100], [2, 1, 2, 2, 2, 100],

            # Rule 217 - 243 (IPK=B, IPS=B)
            [2, 2, 0, 0, 0, 0],   [2, 2, 0, 0, 1, 33],  [2, 2, 0, 0, 2, 100],
            [2, 2, 0, 1, 0, 33],  [2, 2, 0, 1, 1, 67],  [2, 2, 0, 1, 2, 100],
            [2, 2, 0, 2, 0, 100], [2, 2, 0, 2, 1, 100], [2, 2, 0, 2, 2, 100],
            [2, 2, 1, 0, 0, 33],  [2, 2, 1, 0, 1, 33],  [2, 2, 1, 0, 2, 100],
            [2, 2, 1, 1, 0, 67],  [2, 2, 1, 1, 1, 67],  [2, 2, 1, 1, 2, 100],
            [2, 2, 1, 2, 0, 100], [2, 2, 1, 2, 1, 100], [2, 2, 1, 2, 2, 100],
            [2, 2, 2, 0, 0, 100], [2, 2, 2, 0, 1, 100], [2, 2, 2, 0, 2, 100],
            [2, 2, 2, 1, 0, 100], [2, 2, 2, 1, 1, 100], [2, 2, 2, 1, 2, 100],
            [2, 2, 2, 2, 0, 100], [2, 2, 2, 2, 1, 100], [2, 2, 2, 2, 2, 100],
        ]

        self.EKSTRAKSI_SQL = """
    WITH Semester_Terakhir AS (
        SELECT
            r.nim,
            r.id_riwayat,
            r.semester_ke,
            ISNULL(r.ips, 0.00) AS ips_terakhir,
            CAST((r.jumlah_izin_sakit_sks + r.jumlah_alfa_sks) * 50.0 / 60.0 AS DECIMAL(5,2)) AS total_jam_absen,
            (r.jumlah_alfa_sks * 50 + r.menit_telat) AS total_menit_alfa_telat,
            ROW_NUMBER() OVER (PARTITION BY r.nim ORDER BY r.semester_ke DESC) AS rn
        FROM Riwayat_Semester r
    ),
    Hitung_IPK AS (
        SELECT
            r.nim,
            CAST(
                SUM(mk.sks * n.angka_mutu) / NULLIF(SUM(mk.sks), 0)
                AS DECIMAL(3,2)
            ) AS ipk
        FROM Riwayat_Semester r
        INNER JOIN Nilai_Mata_Kuliah n ON r.id_riwayat = n.id_riwayat
        INNER JOIN Mata_Kuliah mk ON n.kode_mk = mk.kode_mk
        GROUP BY r.nim
    ),
    Hitung_Penalti_Dan_UAS AS (
        SELECT
            st.nim,
            SUM(
                CASE
                    WHEN n.huruf_mutu = 'E' THEN 3
                    WHEN n.huruf_mutu = 'D' AND mk.kategori_mk IN ('MKKU', 'MPK') THEN 3
                    WHEN n.huruf_mutu = 'D' AND mk.kategori_mk = 'UMUM' THEN 1
                    ELSE 0
                END
            ) AS skor_penalti,
            MAX(
                CASE
                    WHEN (CAST(n.jumlah_alfa_pertemuan AS FLOAT) / mj.jumlah_pertemuan_per_semester) > 0.20
                    THEN 1 ELSE 0
                END
            ) AS flag_larangan_uas
        FROM Semester_Terakhir st
        INNER JOIN Mahasiswa m ON st.nim = m.nim
        INNER JOIN Master_Jenjang mj ON m.id_jenjang = mj.id_jenjang
        LEFT JOIN Nilai_Mata_Kuliah n ON st.id_riwayat = n.id_riwayat
        LEFT JOIN Mata_Kuliah mk ON n.kode_mk = mk.kode_mk
        WHERE st.rn = 1
        GROUP BY st.nim
    ),
    Hitung_Cuti_Mengulang AS (
        SELECT
            nim,
            COUNT(*) AS jumlah_cuti_mengulang
        FROM Riwayat_Semester
        WHERE status_semester IN (
            'MENGULANG', 'CUTI_NILAI', 'CUTI_ABSEN', 'CUTI_PERMINTAAN', 'TIDAK_REGISTRASI'
        )
        GROUP BY nim
    ),
    Cek_Tidak_Registrasi_Beruntun AS (
        SELECT
            nim,
            MAX(CASE
                WHEN status_semester = 'TIDAK_REGISTRASI'
                AND prev_status = 'TIDAK_REGISTRASI'
                THEN 1 ELSE 0
            END) AS flag_mengundurkan_diri
        FROM (
            SELECT
                nim,
                status_semester,
                LAG(status_semester) OVER (PARTITION BY nim ORDER BY semester_ke) AS prev_status
            FROM Riwayat_Semester
        ) t
        GROUP BY nim
    )
    SELECT
        m.nim,
        m.nama,
        mj.nama_jenjang,
        ISNULL(ipk.ipk, 0.00) AS v1_ipk,
        st.ips_terakhir AS v2_ips_terakhir,
        ISNULL(p.skor_penalti, 0) AS v3_skor_penalti,
        ISNULL(cm.jumlah_cuti_mengulang, 0) AS v4_jumlah_cuti_mengulang,
        st.total_jam_absen AS v5_jam_absen,
        CASE WHEN st.total_menit_alfa_telat >= 1900 THEN 1 ELSE 0 END AS flag_do_absen_menit,
        ISNULL(p.flag_larangan_uas, 0) AS flag_larangan_uas,
        ISNULL(tr.flag_mengundurkan_diri, 0) AS flag_mengundurkan_diri
    FROM Mahasiswa m
    INNER JOIN Master_Jenjang mj ON m.id_jenjang = mj.id_jenjang
    INNER JOIN Semester_Terakhir st ON m.nim = st.nim AND st.rn = 1
    LEFT JOIN Hitung_IPK ipk ON m.nim = ipk.nim
    LEFT JOIN Hitung_Penalti_Dan_UAS p ON m.nim = p.nim
    LEFT JOIN Hitung_Cuti_Mengulang cm ON m.nim = cm.nim
    LEFT JOIN Cek_Tidak_Registrasi_Beruntun tr ON m.nim = tr.nim
    """

    SIMPAN_SQL = """
INSERT INTO Hasil_Analisis_Risiko (
    nim, ipk_input, ips_terakhir_input, skor_penalti_input,
    jumlah_cuti_mengulang_input, jam_absen_input, z_value, z_value_override,
    profil_risiko, flag_do_absen_menit, flag_larangan_uas, flag_mengundurkan_diri
) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
"""

    @staticmethod
    def membership_eval(x, titik):
        x = float(x)
        if len(titik) == 3: # segitiga tiga titik
            return MU.triangle(x, *titik)
        if len(titik) == 4: # trapesium empat titik
            return MU.trapezoid(x, *titik)

    @staticmethod
    def get_risk_label(x):
        if 0 <= x <= 25:
            return "Aman"
        elif 25 <= x <= 50:
            return "Rendah"
        elif 50 <= x <= 75:
            return "Sedang"
        elif 75 <= x <= 100:
            return "Tinggi"

    def retrieve_data(self):
        with self.database.connect() as connection:
            cursor = connection.cursor()
            cursor.execute(self.EKSTRAKSI_SQL)
            kolom = [c[0] for c in cursor.description]
            return [dict(zip(kolom, baris)) for baris in cursor.fetchall()]

    def analyze(self):
        """Hitung derajat membership [rendah, tengah, tinggi] tiap variabel."""
        result = []
        for row in self.retrieve_data():
            v1 = float(row["v1_ipk"] or 0.0)
            v2 = float(row["v2_ips_terakhir"] or 0.0)
            v3 = float(row["v3_skor_penalti"] or 0.0)
            v4 = float(row["v4_jumlah_cuti_mengulang"] or 0.0)
            v5 = float(row["v5_jam_absen"] or 0.0)

            ipk = [self.membership_eval(v1, point) for point in self.ipk_mu]
            ips = [self.membership_eval(v2, point) for point in self.ips_mu]
            penalti = [self.membership_eval(v3, point) for point in self.penalti_mu]
            cuti = [self.membership_eval(v4, point) for point in self.cuti_mu]
            absen = [self.membership_eval(v5, point) for point in self.absen_mu]

            # Evaluasi 243 rule Sugeno Orde-Nol
            alpha = 0.0
            alpha_z = 0.0
            for rule in self.rules:
                _alpha = min(
                    ipk[rule[0]] or 0.0,
                    ips[rule[1]] or 0.0,
                    penalti[rule[2]] or 0.0,
                    cuti[rule[3]] or 0.0,
                    absen[rule[4]] or 0.0,
                )
                alpha += _alpha
                alpha_z += _alpha * rule[5]

            z_value = round(alpha_z / alpha, 2) if alpha > 0 else 0.0
            z_value_override = None
            profil_risiko = self.get_risk_label(z_value)

            # override jika memiliki flag aktif
            if row['flag_larangan_uas'] or row['flag_do_absen_menit'] or row['flag_mengundurkan_diri']:
                z_value_override = 100
                profil_risiko = self.get_risk_label(z_value_override)

            result.append({
                **row,
                "z_value": z_value,
                "z_value_override": z_value_override,
                "profil_risiko": profil_risiko
            })
        return result

    def simpan_hasil(self, hasil):
        """Simpan hasil analyze() sebagai riwayat baru di Hasil_Analisis_Risiko."""
        if not hasil:
            return 0

        baris = [
            (
                h["nim"],
                h["v1_ipk"],
                h["v2_ips_terakhir"],
                h["v3_skor_penalti"],
                h["v4_jumlah_cuti_mengulang"],
                h["v5_jam_absen"],
                h["z_value"],
                h["z_value_override"],
                h["profil_risiko"],
                int(h["flag_do_absen_menit"]),
                int(h["flag_larangan_uas"]),
                int(h["flag_mengundurkan_diri"]),
            )
            for h in hasil
        ]

        with self.database.connect() as connection:
            connection.cursor().executemany(self.SIMPAN_SQL, baris)
        return len(baris)


if __name__ == "__main__":
    engine = FuzzySugenoInference()
    hasil = engine.analyze()
    print(f"{engine.simpan_hasil(hasil)} hasil analisis disimpan.")
    for hasil_satu in hasil:
        print(hasil_satu)
