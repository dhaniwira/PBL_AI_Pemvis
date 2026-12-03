Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.Data.SqlClient

Public Class ImportResult
    Public Property Inserted As Integer
    Public Property Updated As Integer
    Public Property Skipped As Integer
    Public ReadOnly Property Errors As New List(Of String)()

    Public Function Summary() As String
        Dim text = "Baru: " & Inserted.ToString() &
                   ", diperbarui: " & Updated.ToString() &
                   ", dilewati: " & Skipped.ToString() & "."
        For i As Integer = 0 To Math.Min(4, Errors.Count - 1)
            text &= Environment.NewLine & "- " & Errors(i)
        Next
        Return text
    End Function
End Class

Public Module CsvImport

    Public Function ImportMahasiswa(path As String, idProdi As Integer) As ImportResult
        Dim result As New ImportResult()
        Dim rows = ReadCsv(path)
        Dim map = HeaderMap(rows(0))

        For i As Integer = 1 To rows.Count - 1
            Dim nim = Cell(rows(i), map, "nim")
            Dim nama = Cell(rows(i), map, "nama", "nama_mahasiswa")

            If String.IsNullOrWhiteSpace(nim) OrElse String.IsNullOrWhiteSpace(nama) Then
                result.Skipped += 1
                Continue For
            End If

            Dim exists = ScalarInt("SELECT COUNT(*) FROM mahasiswa WHERE nim = @nim",
                                   ConnectionHandler.Parameter("@nim", nim))
            If exists.GetValueOrDefault() > 0 Then
                ConnectionHandler.ExecuteNonQuery(
                    "UPDATE mahasiswa SET id_prodi = @prodi, nama = @nama WHERE nim = @nim",
                    ConnectionHandler.Parameter("@prodi", idProdi),
                    ConnectionHandler.Parameter("@nama", nama),
                    ConnectionHandler.Parameter("@nim", nim))
                result.Updated += 1
            Else
                ConnectionHandler.ExecuteNonQuery(
                    "INSERT INTO mahasiswa " &
                    "(nim, id_prodi, nama, angkatan, kelas, semester_berjalan, masa_studi) " &
                    "VALUES (@nim, @prodi, @nama, @angkatan, '-', 1, 0)",
                    ConnectionHandler.Parameter("@nim", nim),
                    ConnectionHandler.Parameter("@prodi", idProdi),
                    ConnectionHandler.Parameter("@nama", nama),
                    ConnectionHandler.Parameter("@angkatan", AngkatanFromNim(nim)))
                result.Inserted += 1
            End If
        Next

        Return result
    End Function

    Public Function ImportMataKuliah(path As String) As ImportResult
        Dim result As New ImportResult()
        Dim rows = ReadCsv(path)
        Dim map = HeaderMap(rows(0))

        For i As Integer = 1 To rows.Count - 1
            Dim kode = Cell(rows(i), map, "kode")
            Dim nama = Cell(rows(i), map, "nama")
            If String.IsNullOrWhiteSpace(kode) OrElse String.IsNullOrWhiteSpace(nama) Then
                result.Skipped += 1
                Continue For
            End If

            Dim semester = ParseRange(Cell(rows(i), map, "semester"), 1, 1, 8)
            Dim kategori = Cell(rows(i), map, "kategori").ToUpperInvariant()
            If kategori <> "MPK" AndAlso kategori <> "MKKU" AndAlso kategori <> "UMUM" Then
                kategori = "UMUM"
            End If
            Dim sks = ParseRange(Cell(rows(i), map, "sks"), 2, 1, 8)

            Dim exists = ScalarInt("SELECT COUNT(*) FROM mata_kuliah WHERE kode = @kode",
                                   ConnectionHandler.Parameter("@kode", kode))
            If exists.GetValueOrDefault() > 0 Then
                ConnectionHandler.ExecuteNonQuery(
                    "UPDATE mata_kuliah SET nama = @nama, semester = @semester, " &
                    "kategori = @kategori, sks = @sks WHERE kode = @kode",
                    ConnectionHandler.Parameter("@nama", nama),
                    ConnectionHandler.Parameter("@semester", semester),
                    ConnectionHandler.Parameter("@kategori", kategori),
                    ConnectionHandler.Parameter("@sks", sks),
                    ConnectionHandler.Parameter("@kode", kode))
                result.Updated += 1
            Else
                ConnectionHandler.ExecuteNonQuery(
                    "INSERT INTO mata_kuliah (kode, nama, semester, kategori, sks) " &
                    "VALUES (@kode, @nama, @semester, @kategori, @sks)",
                    ConnectionHandler.Parameter("@kode", kode),
                    ConnectionHandler.Parameter("@nama", nama),
                    ConnectionHandler.Parameter("@semester", semester),
                    ConnectionHandler.Parameter("@kategori", kategori),
                    ConnectionHandler.Parameter("@sks", sks))
                result.Inserted += 1
            End If
        Next

        Return result
    End Function

    Public Function ImportMapping(path As String) As ImportResult
        Dim result As New ImportResult()
        Dim rows = ReadCsv(path)
        Dim map = HeaderMap(rows(0))

        For i As Integer = 1 To rows.Count - 1
            Dim kode = Cell(rows(i), map, "kode_mk", "kode")
            Dim prodi = Cell(rows(i), map, "prodi", "nama_prodi")
            If String.IsNullOrWhiteSpace(kode) OrElse String.IsNullOrWhiteSpace(prodi) Then
                result.Skipped += 1
                Continue For
            End If

            Dim idMk = ScalarInt("SELECT id FROM mata_kuliah WHERE kode = @kode",
                                 ConnectionHandler.Parameter("@kode", kode))
            Dim idProdi = ScalarInt("SELECT id FROM prodi WHERE LOWER(nama) = LOWER(@nama)",
                                    ConnectionHandler.Parameter("@nama", prodi))

            If Not idMk.HasValue OrElse Not idProdi.HasValue Then
                result.Skipped += 1
                result.Errors.Add(kode & " / " & prodi & ": kode MK atau prodi tidak ditemukan.")
                Continue For
            End If

            Dim inserted = ConnectionHandler.ExecuteNonQuery(
                "IF NOT EXISTS (SELECT 1 FROM mk_prodi WHERE id_mk = @mk AND id_prodi = @prodi) " &
                "INSERT INTO mk_prodi (id_mk, id_prodi) VALUES (@mk, @prodi)",
                ConnectionHandler.Parameter("@mk", idMk.Value),
                ConnectionHandler.Parameter("@prodi", idProdi.Value))

            If inserted > 0 Then
                result.Inserted += 1
            Else
                result.Skipped += 1
            End If
        Next

        Return result
    End Function

    Public Function ImportNilai(path As String, idMkProdi As Integer,
                                idTahun As Integer, semester As Integer) As ImportResult
        Dim result As New ImportResult()
        Dim rows = ReadCsv(path)
        Dim map = HeaderMap(rows(0))

        For i As Integer = 1 To rows.Count - 1
            Dim nim = Cell(rows(i), map, "nim")
            If String.IsNullOrWhiteSpace(nim) Then
                result.Skipped += 1
                Continue For
            End If

            Dim naText = Cell(rows(i), map, "na", "nilai_akhir")
            Dim na As Decimal? = Nothing
            If Not String.IsNullOrWhiteSpace(naText) Then
                Dim value As Decimal
                If Not Decimal.TryParse(naText, NumberStyles.Number, CultureInfo.InvariantCulture, value) OrElse
                   value < 0D OrElse value > 100D Then
                    result.Skipped += 1
                    result.Errors.Add(nim & ": nilai akhir harus 0-100.")
                    Continue For
                End If
                na = value
            End If

            Dim exists = ScalarInt("SELECT COUNT(*) FROM mahasiswa WHERE nim = @nim",
                                   ConnectionHandler.Parameter("@nim", nim))
            If Not exists.HasValue OrElse exists.Value = 0 Then
                result.Skipped += 1
                result.Errors.Add(nim & ": mahasiswa tidak ditemukan.")
                Continue For
            End If

            Dim idRiwayat = ScalarInt(
                "SELECT TOP 1 id FROM riwayat_studi " &
                "WHERE nim = @nim AND id_tahun_akademik = @tahun AND semester = @semester " &
                "ORDER BY id DESC",
                ConnectionHandler.Parameter("@nim", nim),
                ConnectionHandler.Parameter("@tahun", idTahun),
                ConnectionHandler.Parameter("@semester", semester))

            If Not idRiwayat.HasValue Then
                idRiwayat = Convert.ToInt32(ConnectionHandler.ExecuteScalar(
                    "INSERT INTO riwayat_studi " &
                    "(nim, id_tahun_akademik, semester, mengulang, status, ips, ipk) " &
                    "VALUES (@nim, @tahun, @semester, 0, 'aktif', NULL, NULL); " &
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    ConnectionHandler.Parameter("@nim", nim),
                    ConnectionHandler.Parameter("@tahun", idTahun),
                    ConnectionHandler.Parameter("@semester", semester)))
            End If

            Dim detailExists = ScalarInt(
                "SELECT COUNT(*) FROM detail_mk " &
                "WHERE id_riwayat_studi = @riwayat AND id_mk_prodi = @mk",
                ConnectionHandler.Parameter("@riwayat", idRiwayat.Value),
                ConnectionHandler.Parameter("@mk", idMkProdi))

            Dim alfa = ParseCount(Cell(rows(i), map, "alfa"))
            Dim izin = ParseCount(Cell(rows(i), map, "izin"))
            Dim sakit = ParseCount(Cell(rows(i), map, "sakit"))
            Dim telat = ParseCount(Cell(rows(i), map, "telat"))

            If detailExists.GetValueOrDefault() > 0 Then
                ConnectionHandler.ExecuteNonQuery(
                    "UPDATE detail_mk SET nilai_akhir = @na, alfa = @alfa, izin = @izin, " &
                    "sakit = @sakit, telat = @telat " &
                    "WHERE id_riwayat_studi = @riwayat AND id_mk_prodi = @mk",
                    ConnectionHandler.Parameter("@na", If(na.HasValue, CObj(na.Value), CObj(DBNull.Value))),
                    ConnectionHandler.Parameter("@alfa", alfa),
                    ConnectionHandler.Parameter("@izin", izin),
                    ConnectionHandler.Parameter("@sakit", sakit),
                    ConnectionHandler.Parameter("@telat", telat),
                    ConnectionHandler.Parameter("@riwayat", idRiwayat.Value),
                    ConnectionHandler.Parameter("@mk", idMkProdi))
                result.Updated += 1
            Else
                ConnectionHandler.ExecuteNonQuery(
                    "INSERT INTO detail_mk " &
                    "(id_riwayat_studi, id_mk_prodi, nilai_akhir, alfa, izin, sakit, telat) " &
                    "VALUES (@riwayat, @mk, @na, @alfa, @izin, @sakit, @telat)",
                    ConnectionHandler.Parameter("@riwayat", idRiwayat.Value),
                    ConnectionHandler.Parameter("@mk", idMkProdi),
                    ConnectionHandler.Parameter("@na", If(na.HasValue, CObj(na.Value), CObj(DBNull.Value))),
                    ConnectionHandler.Parameter("@alfa", alfa),
                    ConnectionHandler.Parameter("@izin", izin),
                    ConnectionHandler.Parameter("@sakit", sakit),
                    ConnectionHandler.Parameter("@telat", telat))
                result.Inserted += 1
            End If
        Next

        Return result
    End Function

    Private Function ReadCsv(path As String) As List(Of String())
        If Not File.Exists(path) Then
            Throw New FileNotFoundException("File CSV tidak ditemukan.", path)
        End If

        Dim rows As New List(Of String())()
        For Each line In File.ReadAllLines(path)
            If Not String.IsNullOrWhiteSpace(line) Then
                rows.Add(ParseLine(line))
            End If
        Next
        If rows.Count = 0 Then
            Throw New InvalidDataException("File CSV kosong.")
        End If
        Return rows
    End Function

    Private Function ParseLine(line As String) As String()
        Dim fields As New List(Of String)()
        Dim buffer As New StringBuilder()
        Dim inQuotes As Boolean = False
        Dim quoteChar As Char = ChrW(34)

        For i As Integer = 0 To line.Length - 1
            Dim ch = line(i)
            If ch = quoteChar Then
                If inQuotes AndAlso i + 1 < line.Length AndAlso line(i + 1) = quoteChar Then
                    buffer.Append(quoteChar)
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf ch = ","c AndAlso Not inQuotes Then
                fields.Add(buffer.ToString())
                buffer.Clear()
            Else
                buffer.Append(ch)
            End If
        Next

        fields.Add(buffer.ToString())
        Return fields.ToArray()
    End Function

    Private Function HeaderMap(header As String()) As Dictionary(Of String, Integer)
        Dim map As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        For i As Integer = 0 To header.Length - 1
            Dim key = header(i).Trim().TrimStart(ChrW(65279))
            If Not String.IsNullOrWhiteSpace(key) Then
                map(key) = i
            End If
        Next
        Return map
    End Function

    Private Function Cell(row As String(), map As Dictionary(Of String, Integer),
                          ParamArray names As String()) As String
        For Each name In names
            Dim index As Integer
            If map.TryGetValue(name, index) AndAlso index < row.Length Then
                Return row(index).Trim()
            End If
        Next
        Return ""
    End Function

    Private Function ScalarInt(sql As String, ParamArray parameters() As SqlParameter) As Integer?
        Dim value = ConnectionHandler.ExecuteScalar(sql, parameters)
        If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
        Return Convert.ToInt32(value)
    End Function

    Private Function ParseCount(text As String) As Integer
        Dim value As Integer
        If Integer.TryParse(text, value) AndAlso value >= 0 Then Return value
        Return 0
    End Function

    Private Function ParseRange(text As String, fallback As Integer,
                                minimum As Integer, maximum As Integer) As Integer
        Dim value As Integer
        If Integer.TryParse(text, value) AndAlso value >= minimum AndAlso value <= maximum Then
            Return value
        End If
        Return fallback
    End Function

    Private Function AngkatanFromNim(nim As String) As Integer
        If nim.Length >= 2 Then
            Dim tahun As Integer
            If Integer.TryParse(nim.Substring(0, 2), tahun) Then
                Return 2000 + tahun
            End If
        End If
        Return Date.Now.Year
    End Function

End Module
