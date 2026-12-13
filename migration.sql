/*
    DDL ONLY - Struktur database Fuzzy Sugeno PNJ.
    File database.mdf diharapkan berada satu folder dengan file Python.
    Skrip ini tidak berisi INSERT/seed data maupun query ekstraksi.
*/

CREATE TABLE Master_Jenjang (
    id_jenjang INT IDENTITY(1,1) PRIMARY KEY,
    nama_jenjang VARCHAR(50) NOT NULL,
    masa_studi_normal_smt INT NOT NULL,
    masa_studi_maks_smt INT NOT NULL,
    sks_minimal INT NOT NULL,
    sks_maksimal INT NOT NULL,
    jumlah_pertemuan_per_semester INT NOT NULL DEFAULT 16
);
GO

CREATE TABLE Jurusan (
    id_jurusan INT IDENTITY(1,1) PRIMARY KEY,
    nama_jurusan VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Prodi (
    id_prodi INT IDENTITY(1,1) PRIMARY KEY,
    id_jurusan INT NOT NULL FOREIGN KEY REFERENCES Jurusan(id_jurusan),
    nama_prodi VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Mahasiswa (
    nim VARCHAR(20) PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    id_jenjang INT NOT NULL FOREIGN KEY REFERENCES Master_Jenjang(id_jenjang),
    id_prodi INT NOT NULL FOREIGN KEY REFERENCES Prodi(id_prodi)
);
GO

CREATE TABLE Mata_Kuliah (
    kode_mk VARCHAR(20) PRIMARY KEY,
    nama_mk VARCHAR(100) NOT NULL,
    sks INT NOT NULL,
    kategori_mk VARCHAR(10) NOT NULL
        CHECK (kategori_mk IN ('UMUM', 'MPK', 'MKKU'))
);
GO

CREATE TABLE Riwayat_Semester (
    id_riwayat INT IDENTITY(1,1) PRIMARY KEY,
    nim VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES Mahasiswa(nim),
    semester_ke INT NOT NULL,
    tahun_akademik VARCHAR(9) NOT NULL,
    status_semester VARCHAR(30) NOT NULL CHECK (status_semester IN (
        'AKTIF',
        'MENGULANG',
        'CUTI_NILAI',
        'CUTI_ABSEN',
        'CUTI_PERMINTAAN',
        'CUTI_TIDAK_DIRENCANAKAN',
        'TIDAK_REGISTRASI'
    )),
    ips DECIMAL(3,2) NULL,
    jumlah_izin_sakit_sks INT NOT NULL DEFAULT 0,    -- SKS pertemuan (1 SKS = 50 menit)
    jumlah_alfa_sks INT NOT NULL DEFAULT 0,          -- SKS pertemuan (1 SKS = 50 menit)
    menit_telat INT NOT NULL DEFAULT 0               -- menit
);
GO

CREATE TABLE Nilai_Mata_Kuliah (
    id_nilai INT IDENTITY(1,1) PRIMARY KEY,
    id_riwayat INT NOT NULL FOREIGN KEY REFERENCES Riwayat_Semester(id_riwayat),
    kode_mk VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES Mata_Kuliah(kode_mk),
    nilai_akhir DECIMAL(5,2) NOT NULL CHECK (nilai_akhir BETWEEN 0 AND 100),
    huruf_mutu VARCHAR(2) NULL CHECK (
        huruf_mutu IN ('A','A-','B+','B','B-','C+','C','D','E')
    ),
    angka_mutu DECIMAL(2,1) NULL,
    jumlah_alfa_pertemuan INT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Hasil_Analisis_Risiko (
    id_analisis INT IDENTITY(1,1) PRIMARY KEY,
    nim VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES Mahasiswa(nim),
    tanggal_analisis DATETIME NOT NULL DEFAULT GETDATE(),
    ipk_input DECIMAL(3,2) NOT NULL,
    ips_terakhir_input DECIMAL(3,2) NOT NULL,
    skor_penalti_input INT NOT NULL,
    jumlah_cuti_mengulang_input INT NOT NULL,
    jam_absen_input DECIMAL(5,2) NOT NULL,
    z_value DECIMAL(5,2) NOT NULL,
    z_value_override DECIMAL(5,2),
    profil_risiko VARCHAR(10) NOT NULL
        CHECK (profil_risiko IN ('Aman', 'Rendah', 'Sedang', 'Tinggi')),
    flag_do_absen_menit BIT NOT NULL DEFAULT 0,
    flag_larangan_uas BIT NOT NULL DEFAULT 0,
    flag_mengundurkan_diri BIT NOT NULL DEFAULT 0
);
GO

CREATE TRIGGER trg_Hitung_Nilai_Mutu
ON Nilai_Mata_Kuliah
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE n
    SET
        huruf_mutu = CASE
            WHEN i.nilai_akhir >= 81.0 THEN 'A'
            WHEN i.nilai_akhir >= 76.0 THEN 'A-'
            WHEN i.nilai_akhir >= 72.0 THEN 'B+'
            WHEN i.nilai_akhir >= 68.0 THEN 'B'
            WHEN i.nilai_akhir >= 64.0 THEN 'B-'
            WHEN i.nilai_akhir >= 60.0 THEN 'C+'
            WHEN i.nilai_akhir >= 56.0 THEN 'C'
            WHEN i.nilai_akhir >= 41.0 THEN 'D'
            ELSE 'E'
        END,
        angka_mutu = CASE
            WHEN i.nilai_akhir >= 81.0 THEN 4.0
            WHEN i.nilai_akhir >= 76.0 THEN 3.7
            WHEN i.nilai_akhir >= 72.0 THEN 3.3
            WHEN i.nilai_akhir >= 68.0 THEN 3.0
            WHEN i.nilai_akhir >= 64.0 THEN 2.7
            WHEN i.nilai_akhir >= 60.0 THEN 2.3
            WHEN i.nilai_akhir >= 56.0 THEN 2.0
            WHEN i.nilai_akhir >= 41.0 THEN 1.0
            ELSE 0.0
        END
    FROM Nilai_Mata_Kuliah AS n
    INNER JOIN inserted AS i ON n.id_nilai = i.id_nilai;
END;
GO
