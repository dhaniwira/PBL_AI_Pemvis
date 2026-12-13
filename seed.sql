/*
    Seed data contoh dari Database.mdf (PBL_AI_Pemvis).
    Idempoten: aman dijalankan berulang, data yang sudah ada tidak diduplikasi.
    Jalankan:
        sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d FuzzySugenoPNJ -i seed.sql -f 65001

    Catatan pemetaan:
    - jenjang.kode -> Master_Jenjang.nama_jenjang; SKS min/maks memakai asumsi
      kurikulum (D3 108/120, D4 144/160) karena data sumber tidak memuatnya.
    - tahun_akademik sumber 2025/2026 (GANJIL & GENAP) -> "2025/2026".
    - status "mangkir" -> TIDAK_REGISTRASI, mengulang = 1 -> MENGULANG.
    - jumlah_izin_sakit_sks / jumlah_alfa_sks dihitung dari detail_mk dalam
      SKS pertemuan (1 SKS = 50 menit); menit_telat dalam menit.
    - Hasil_Analisis_Risiko tidak di-seed; tabel itu diisi oleh proses inferensi.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

/* 1. Jenjang */
INSERT INTO Master_Jenjang (nama_jenjang, masa_studi_normal_smt, masa_studi_maks_smt, sks_minimal, sks_maksimal, jumlah_pertemuan_per_semester)
SELECT v.nama, v.normal, v.maks, v.sks_min, v.sks_maks, 16
FROM (VALUES
    ('D3', 6, 10, 108, 120),
    ('D4', 8, 14, 144, 160)
) v(nama, normal, maks, sks_min, sks_maks)
WHERE NOT EXISTS (SELECT 1 FROM Master_Jenjang j WHERE j.nama_jenjang = v.nama);

/* 2. Jurusan */
INSERT INTO Jurusan (nama_jurusan)
SELECT v.nama
FROM (VALUES ('Teknik Informatika dan Komputer')) v(nama)
WHERE NOT EXISTS (SELECT 1 FROM Jurusan j WHERE j.nama_jurusan = v.nama);

/* 3. Prodi */
INSERT INTO Prodi (id_jurusan, nama_prodi)
SELECT j.id_jurusan, v.nama
FROM (VALUES
    ('Teknik Informatika'),
    ('Teknik Multimedia dan Jaringan'),
    ('Teknik Multimedia Digital')
) v(nama)
CROSS JOIN Jurusan j
WHERE j.nama_jurusan = 'Teknik Informatika dan Komputer'
  AND NOT EXISTS (SELECT 1 FROM Prodi p WHERE p.nama_prodi = v.nama);

/* 4. Mahasiswa (semua prodi Teknik Informatika, jenjang D4) */
DECLARE @jenjang_d4 INT = (SELECT id_jenjang FROM Master_Jenjang WHERE nama_jenjang = 'D4');
DECLARE @prodi_ti INT = (SELECT id_prodi FROM Prodi WHERE nama_prodi = 'Teknik Informatika');

INSERT INTO Mahasiswa (nim, nama, id_jenjang, id_prodi)
SELECT v.nim, v.nama, @jenjang_d4, @prodi_ti
FROM (VALUES
    ('2407411034', 'GABRIEL HALOMOAN REYVANKA TAMPUBOLON'),
    ('2507411011', 'Zahir Hadi Athallah'),
    ('2507411012', 'Farkhan Abdilah'),
    ('2507411013', 'Asna Qonita'),
    ('2507411014', 'Naveta Candra Chairullah'),
    ('2507411015', 'Fikrah Fathoni Siregar'),
    ('2507411016', 'Kesya Rizqia Nurramadhani'),
    ('2507411017', 'Rizka Cahya Meilani Putri'),
    ('2507411018', 'Puji Sulaiman'),
    ('2507411019', 'Arif Wicaksono'),
    ('2507411020', 'Dhani Wira Saputra'),
    ('2507411043', 'Mohamad Malik Fadillah Arwin'),
    ('2507411045', 'Arjuna Widyadhana'),
    ('2507411046', 'Zhafira Safahasna Labibah'),
    ('2507411047', 'Valentino Marcel Tulus N'),
    ('2507411048', 'Chelsea Glorya Sijabat'),
    ('2507411049', 'Annisa Azzahra Anggoro'),
    ('2507411050', 'Nabilla Dwi Wardani'),
    ('2507411073', 'Farrell Dilosy'),
    ('2507411074', 'Irfan Oesman Asa'),
    ('2507411075', 'Muhammad Rafif Mughni'),
    ('2507411076', 'Andreas Aryasatya Erland Gunawan'),
    ('2507411077', 'Muhammad Nabil Fikri'),
    ('2507411079', 'Adam Rizky Rahmadan'),
    ('2507411080', 'Reyfan Okta Firdaus'),
    ('2507411081', 'Syarif Lazuardi'),
    ('2507411082', 'Nabil Wahdi'),
    ('2507419001', 'Demo Aman'),
    ('2507419002', 'Demo Rendah'),
    ('2507419003', 'Demo Sedang'),
    ('2507419004', 'Demo Tinggi Akademik'),
    ('2507419005', 'Demo Tinggi Kehadiran'),
    ('2507419006', 'Demo Tinggi Administrasi'),
    ('2507419007', 'Demo Tanpa Data')
) v(nim, nama)
WHERE NOT EXISTS (SELECT 1 FROM Mahasiswa m WHERE m.nim = v.nim);

/* 5. Mata kuliah */
INSERT INTO Mata_Kuliah (kode_mk, nama_mk, sks, kategori_mk)
SELECT v.kode, v.nama, v.sks, v.kategori
FROM (VALUES
    ('TIK101', 'Pendidikan Agama', 2, 'MPK'),
    ('TIK102', 'Pancasila', 2, 'MPK'),
    ('TIK103', 'Bahasa Indonesia', 2, 'MPK'),
    ('TIK104', 'Kewarganegaraan', 2, 'MPK'),
    ('TIK105', 'Bahasa Inggris untuk TIK', 2, 'UMUM'),
    ('TIK106', 'Matematika Diskrit', 2, 'UMUM'),
    ('TIK107', 'Pengantar Teknologi Informasi & Komunikasi', 2, 'MKKU'),
    ('TIK108', 'Algoritma & Pemrograman', 2, 'MKKU'),
    ('TIK109', 'Teknologi Multimedia', 2, 'MKKU'),
    ('TIK110', 'Sistem Operasi', 2, 'MKKU'),
    ('TIK111', 'Organisasi & Arsitektur Komputer', 2, 'MKKU'),
    ('TIK112', 'Piranti Komputer', 2, 'MKKU'),
    ('TIK113', 'Jaringan Komputer', 2, 'MKKU'),
    ('TIK114', 'Pengantar Desain Komunikasi Visual', 2, 'MKKU'),
    ('TIK115', 'Pengantar Jaringan Komputer', 3, 'MKKU'),
    ('TIK116', 'Pengantar Multimedia', 3, 'MKKU'),
    ('TIK201', 'Pendidikan Agama (Genap)', 2, 'MPK'),
    ('TIK202', 'Pancasila (Genap)', 2, 'MPK'),
    ('TIK203', 'Kepemimpinan & Pengembangan Karakter', 2, 'UMUM'),
    ('TIK204', 'English for IT Professional', 2, 'UMUM'),
    ('TIK205', 'Etika dan Hukum TIK', 2, 'UMUM'),
    ('TIK206', 'Aljabar Linier', 2, 'UMUM'),
    ('TIK207', 'Aljabar Linear Geometrik', 2, 'UMUM'),
    ('TIK208', 'Algoritma & Struktur Data', 2, 'MKKU'),
    ('TIK209', 'Sistem Basis Data', 2, 'MKKU'),
    ('TIK210', 'Pemrograman Berorientasi Objek', 2, 'MKKU'),
    ('TIK211', 'Pemrograman Web Dasar', 2, 'MKKU'),
    ('TIK212', 'Rekayasa Perangkat Lunak', 2, 'MKKU'),
    ('TIK213', 'Sistem Informasi Manajemen', 2, 'MKKU'),
    ('TIK214', 'Jaringan Komputer (Genap)', 2, 'MKKU'),
    ('TIK215', 'Teknik Digital', 2, 'MKKU'),
    ('TIK216', 'Jaringan Komputer Lanjut', 2, 'MKKU'),
    ('TIK217', 'Interaksi Manusia dan Komputer', 2, 'MKKU'),
    ('TIK218', 'Multimedia Lanjut', 3, 'MKKU'),
    ('TIK219', 'Struktur Data', 2, 'MKKU'),
    ('TIK220', 'Prinsip dan Desain Animasi', 2, 'MKKU'),
    ('TIK221', 'Desain UI/UX (TMD)', 3, 'MKKU'),
    ('TIK222', 'Sistem Basis Data (TMD)', 3, 'MKKU'),
    ('TIK223', 'Menggambar', 3, 'MKKU'),
    ('TIK224', 'Desain Komunikasi Visual Lanjut', 2, 'MKKU'),
    ('TIK301', 'Bahasa Indonesia (Sem 3)', 2, 'MPK'),
    ('TIK302', 'Kewarganegaraan (Sem 3)', 2, 'MPK'),
    ('TIK303', 'Metode Numerik', 2, 'UMUM'),
    ('TIK304', 'English for IT Professional (Sem 3)', 2, 'UMUM'),
    ('TIK305', 'Hukum dan Etika', 2, 'UMUM'),
    ('TIK306', 'Kewirausahaan Bidang TIK', 2, 'UMUM'),
    ('TIK307', 'Desain UI/UX', 2, 'MKKU'),
    ('TIK308', 'Manajemen Proyek TIK', 2, 'MKKU'),
    ('TIK309', 'Analisis dan Desain Sistem Informasi', 2, 'MKKU'),
    ('TIK310', 'Pemrograman Visual', 2, 'MKKU'),
    ('TIK311', 'Pemrograman Basis Data', 2, 'MKKU'),
    ('TIK312', 'Kecerdasan Buatan', 2, 'MKKU'),
    ('TIK313', 'Grafika Komputer', 2, 'MKKU'),
    ('TIK314', 'Sistem Terdistribusi', 2, 'MKKU'),
    ('TIK315', 'Pemrograman Web Lanjut', 2, 'MKKU'),
    ('TIK316', 'Pemrograman Web (Front, Back End)', 2, 'MKKU'),
    ('TIK317', 'Sistem Embedded', 3, 'MKKU'),
    ('TIK318', 'Organisasi dan Arsitektur Komputer (Sem 3)', 2, 'MKKU'),
    ('TIK319', 'Pemrograman Berorientasi Objek (Sem 3)', 2, 'MKKU'),
    ('TIK320', 'Infrastruktur Jaringan / Perutean dan Penyambungan', 2, 'MKKU'),
    ('TIK321', 'Keamanan Komputer', 2, 'MKKU'),
    ('TIK322', 'Rekayasa Perangkat Lunak (Sem 3)', 2, 'MKKU'),
    ('TIK323', 'Rekayasa Perangkat Lunak Multimedia', 2, 'MKKU'),
    ('TIK324', 'Pemodelan 3D', 3, 'MKKU'),
    ('TIK325', 'Desain Web', 2, 'MKKU'),
    ('TIK326', 'Sistem Operasi (Sem 3)', 2, 'MKKU'),
    ('TIK327', 'Perancangan dan Pengembangan Game', 2, 'MKKU'),
    ('TIK401', 'Statistika dan Probabilitas', 2, 'UMUM'),
    ('TIK402', 'Etika dan Hukum TIK (Sem 4)', 2, 'UMUM'),
    ('TIK403', 'Kewirausahaan Bidang TIK (Sem 4)', 2, 'UMUM'),
    ('TIK404', 'Metode Penelitian', 2, 'UMUM'),
    ('TIK405', 'Bahasa Inggris untuk Komunikasi', 2, 'UMUM'),
    ('TIK406', 'Metode Statistika', 2, 'UMUM'),
    ('TIK407', 'Cloud Computing', 2, 'MKKU'),
    ('TIK408', 'Sistem Pendukung Keputusan', 2, 'MKKU'),
    ('TIK409', 'Mobile Computing', 2, 'MKKU'),
    ('TIK410', 'Pengolahan Citra Digital', 2, 'MKKU'),
    ('TIK411', 'Software Quality Assurance', 2, 'MKKU'),
    ('TIK412', 'Mobile Programming', 2, 'MKKU'),
    ('TIK413', 'Keamanan Informasi', 2, 'MKKU'),
    ('TIK414', 'Framework Programming', 2, 'MKKU'),
    ('TIK415', 'Teknologi Nirkabel', 2, 'MKKU'),
    ('TIK416', 'Keamanan Sistem Informasi', 2, 'MKKU'),
    ('TIK417', 'Teknologi Virtualisasi', 2, 'MKKU'),
    ('TIK418', 'Pemrograman Perangkat Jaringan', 2, 'MKKU'),
    ('TIK419', 'Wireless Sensor Network', 2, 'MKKU'),
    ('TIK420', 'Kriptografi', 2, 'MKKU'),
    ('TIK421', 'Jaringan Server', 2, 'MKKU'),
    ('TIK422', 'Manajemen Proyek Multimedia', 2, 'MKKU'),
    ('TIK423', 'Pemrograman Game 2D', 3, 'MKKU'),
    ('TIK424', 'Teknik Audio Video', 3, 'MKKU'),
    ('TIK425', 'Pemrograman Web', 2, 'MKKU'),
    ('TIK426', 'Multimedia Authoring & Scripting', 3, 'MKKU'),
    ('TIK427', 'Animasi 3D', 3, 'MKKU'),
    ('TIK501', 'Etika Profesional', 2, 'UMUM'),
    ('TIK502', 'Komunikasi Profesional', 3, 'UMUM'),
    ('TIK503', 'Perencanaan Sistem', 3, 'MKKU'),
    ('TIK504', 'Dokumentasi Sistem', 3, 'MKKU'),
    ('TIK505', 'Requirement Engineering', 3, 'MKKU'),
    ('TIK506', 'Implementasi Sistem', 3, 'MKKU'),
    ('TIK507', 'Pemodelan Sistem', 3, 'MKKU'),
    ('TIK508', 'Dokumentasi Jaringan', 3, 'MKKU'),
    ('TIK509', 'Pemodelan Jaringan', 3, 'MKKU'),
    ('TIK510', 'Perancangan dan Perencanaan Jaringan', 3, 'MKKU'),
    ('TIK511', 'Analisis Permintaan Jaringan', 3, 'MKKU'),
    ('TIK512', 'Implementasi Jaringan', 3, 'MKKU'),
    ('TIK513', 'Pra Produksi', 3, 'MKKU'),
    ('TIK514', 'Produksi', 4, 'MKKU'),
    ('TIK515', 'Pengujian dan Evaluasi', 3, 'MKKU'),
    ('TIK516', 'Pasca Produksi', 4, 'MKKU'),
    ('TIK517', 'Dokumentasi Produk', 2, 'MKKU'),
    ('TIK601', 'Metodologi Penelitian (Sem 6)', 2, 'UMUM'),
    ('TIK602', 'English Proficiency Test Preparation', 2, 'UMUM'),
    ('TIK603', 'Kewirausahaan Bidang TIK (Sem 6)', 2, 'UMUM'),
    ('TIK604', 'Kewirausahaan Multimedia', 2, 'UMUM'),
    ('TIK605', 'Machine Learning', 2, 'MKKU'),
    ('TIK606', 'Proyek Kekhususan Bidang Teknik Informatika', 2, 'MKKU'),
    ('TIK607', 'Natural Language Processing', 2, 'MKKU'),
    ('TIK608', 'Internet of Things', 2, 'MKKU'),
    ('TIK609', 'Data Mining & Big Data', 2, 'MKKU'),
    ('TIK610', 'Keamanan Cloud / Keamanan Cyber', 2, 'MKKU'),
    ('TIK611', 'Pemrograman Bergerak', 2, 'MKKU'),
    ('TIK612', 'Jaringan VoIP', 2, 'MKKU'),
    ('TIK613', 'Proyek Kekhususan Bidang TMJ', 2, 'MKKU'),
    ('TIK614', 'Kompresi Data', 2, 'MKKU'),
    ('TIK615', 'Jaringan Enterprise', 2, 'MKKU'),
    ('TIK616', 'Sistem Terdistribusi (Sem 6)', 2, 'MKKU'),
    ('TIK617', 'Kecerdasan Buatan untuk Game', 3, 'MKKU'),
    ('TIK618', 'Mixed Reality', 2, 'MKKU'),
    ('TIK619', 'Project Kekhususan Multimedia', 2, 'MKKU'),
    ('TIK620', 'Sistem Embedded Multimedia', 3, 'MKKU'),
    ('TIK621', 'Pemrograman Game 3D', 3, 'MKKU'),
    ('TIK801', 'Kewarganegaraan (Sem 8)', 2, 'MPK'),
    ('TIK802', 'Kecerdasan Buatan (Sem 8)', 2, 'MKKU'),
    ('TIK803', 'English Proficiency Test Preparation (Sem 8)', 2, 'UMUM')
) v(kode, nama, sks, kategori)
WHERE NOT EXISTS (SELECT 1 FROM Mata_Kuliah mk WHERE mk.kode_mk = v.kode);

/* 6. Riwayat semester (hanya mahasiswa demo yang punya riwayat di sumber) */
INSERT INTO Riwayat_Semester (nim, semester_ke, tahun_akademik, status_semester, ips, jumlah_izin_sakit_sks, jumlah_alfa_sks, menit_telat)
SELECT v.nim, v.semester, v.tahun, v.status, v.ips, v.jumlah_izin_sakit_sks, v.jumlah_alfa_sks, v.menit_telat
FROM (VALUES
    ('2507419001', 2, '2025/2026', 'AKTIF', 3.50, 0, 1, 0),
    ('2507419002', 1, '2025/2026', 'AKTIF', 2.80, 0, 0, 0),
    ('2507419002', 2, '2025/2026', 'AKTIF', 2.50, 0, 4, 0),
    ('2507419003', 1, '2025/2026', 'AKTIF', 2.60, 0, 0, 0),
    ('2507419003', 2, '2025/2026', 'AKTIF', 2.20, 1, 5, 0),
    ('2507419004', 1, '2025/2026', 'AKTIF', 2.80, 0, 0, 0),
    ('2507419004', 2, '2025/2026', 'MENGULANG', 1.50, 0, 2, 0),
    ('2507419005', 1, '2025/2026', 'AKTIF', 3.10, 0, 0, 0),
    ('2507419005', 2, '2025/2026', 'AKTIF', 3.20, 3, 20, 0),
    ('2507419006', 1, '2025/2026', 'TIDAK_REGISTRASI', 3.00, 0, 0, 0),
    ('2507419006', 2, '2025/2026', 'TIDAK_REGISTRASI', 3.00, 0, 0, 0)
) v(nim, semester, tahun, status, ips, jumlah_izin_sakit_sks, jumlah_alfa_sks, menit_telat)
WHERE NOT EXISTS (
    SELECT 1 FROM Riwayat_Semester r
    WHERE r.nim = v.nim AND r.semester_ke = v.semester AND r.tahun_akademik = v.tahun
);

/* 7. Nilai mata kuliah */
INSERT INTO Nilai_Mata_Kuliah (id_riwayat, kode_mk, nilai_akhir, jumlah_alfa_pertemuan)
SELECT r.id_riwayat, v.kode, v.nilai, v.alfa
FROM (VALUES
    ('2507419001', 2, '2025/2026', 'TIK203', 88.00, 0),
    ('2507419001', 2, '2025/2026', 'TIK204', 85.00, 0),
    ('2507419001', 2, '2025/2026', 'TIK206', 90.00, 1),
    ('2507419001', 2, '2025/2026', 'TIK208', 82.00, 0),
    ('2507419001', 2, '2025/2026', 'TIK209', 86.00, 0),
    ('2507419001', 2, '2025/2026', 'TIK210', 84.00, 0),
    ('2507419002', 2, '2025/2026', 'TIK203', 75.00, 1),
    ('2507419002', 2, '2025/2026', 'TIK204', 78.00, 0),
    ('2507419002', 2, '2025/2026', 'TIK206', 72.00, 2),
    ('2507419002', 2, '2025/2026', 'TIK208', 70.00, 0),
    ('2507419002', 2, '2025/2026', 'TIK209', 74.00, 1),
    ('2507419002', 2, '2025/2026', 'TIK210', 76.00, 0),
    ('2507419003', 2, '2025/2026', 'TIK203', 55.00, 0),
    ('2507419003', 2, '2025/2026', 'TIK204', 58.00, 0),
    ('2507419003', 2, '2025/2026', 'TIK206', 65.00, 2),
    ('2507419003', 2, '2025/2026', 'TIK208', 62.00, 1),
    ('2507419003', 2, '2025/2026', 'TIK209', 60.00, 1),
    ('2507419003', 2, '2025/2026', 'TIK210', 66.00, 1),
    ('2507419004', 2, '2025/2026', 'TIK203', 70.00, 0),
    ('2507419004', 2, '2025/2026', 'TIK204', 72.00, 0),
    ('2507419004', 2, '2025/2026', 'TIK206', 65.00, 1),
    ('2507419004', 2, '2025/2026', 'TIK208', 45.00, 0),
    ('2507419004', 2, '2025/2026', 'TIK209', 55.00, 1),
    ('2507419004', 2, '2025/2026', 'TIK210', 68.00, 0),
    ('2507419005', 2, '2025/2026', 'TIK203', 85.00, 8),
    ('2507419005', 2, '2025/2026', 'TIK204', 82.00, 4),
    ('2507419005', 2, '2025/2026', 'TIK206', 80.00, 3),
    ('2507419005', 2, '2025/2026', 'TIK208', 84.00, 2),
    ('2507419005', 2, '2025/2026', 'TIK209', 83.00, 2),
    ('2507419005', 2, '2025/2026', 'TIK210', 86.00, 1),
    ('2507419006', 2, '2025/2026', 'TIK203', 85.00, 0),
    ('2507419006', 2, '2025/2026', 'TIK204', 84.00, 0),
    ('2507419006', 2, '2025/2026', 'TIK206', 86.00, 0),
    ('2507419006', 2, '2025/2026', 'TIK208', 83.00, 0),
    ('2507419006', 2, '2025/2026', 'TIK209', 85.00, 0),
    ('2507419006', 2, '2025/2026', 'TIK210', 87.00, 0)
) v(nim, semester, tahun, kode, nilai, alfa)
JOIN Riwayat_Semester r ON r.nim = v.nim AND r.semester_ke = v.semester AND r.tahun_akademik = v.tahun
JOIN Mata_Kuliah mk ON mk.kode_mk = v.kode
WHERE NOT EXISTS (
    SELECT 1 FROM Nilai_Mata_Kuliah n WHERE n.id_riwayat = r.id_riwayat AND n.kode_mk = v.kode
);

COMMIT TRANSACTION;

SELECT 'Master_Jenjang' AS tabel, COUNT(*) AS baris FROM Master_Jenjang
UNION ALL SELECT 'Jurusan', COUNT(*) FROM Jurusan
UNION ALL SELECT 'Prodi', COUNT(*) FROM Prodi
UNION ALL SELECT 'Mahasiswa', COUNT(*) FROM Mahasiswa
UNION ALL SELECT 'Mata_Kuliah', COUNT(*) FROM Mata_Kuliah
UNION ALL SELECT 'Riwayat_Semester', COUNT(*) FROM Riwayat_Semester
UNION ALL SELECT 'Nilai_Mata_Kuliah', COUNT(*) FROM Nilai_Mata_Kuliah;
