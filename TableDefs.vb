Imports System.Globalization
Imports System.Linq

Public Enum FieldKind
    TextValue
    IntegerValue
    DecimalValue
    BooleanValue
    Choice
End Enum

Public Class ChoiceItem
    Public ReadOnly Property Value As Object
    Public ReadOnly Property Text As String

    Public Sub New(value As Object, text As String)
        Me.Value = value
        Me.Text = text
    End Sub

    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class

Public Class FieldDef
    Public Property Name As String
    Public Property Label As String
    Public Property Kind As FieldKind = FieldKind.TextValue
    Public Property Required As Boolean
    Public Property MaxLength As Integer
    Public Property DefaultValue As Object
    Public Property Choices As New List(Of ChoiceItem)
    Public Property ChoicesSql As String
    Public Property ChoiceNumeric As Boolean

    ''' <summary>Mengubah isian teks menjadi tipe data yang sesuai untuk SQL Server.</summary>
    Public Function Parse(value As String) As Object
        value = If(value, "").Trim()

        Select Case Kind
            Case FieldKind.IntegerValue
                If value = "" Then Return DBNull.Value
                Dim number As Integer
                If Integer.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, number) Then Return number
                Throw New FormatException($"{Label} harus berupa bilangan bulat.")

            Case FieldKind.DecimalValue
                If value = "" Then Return DBNull.Value
                Dim number As Decimal
                If Decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, number) Then Return number
                If Decimal.TryParse(value.Replace(","c, "."c), NumberStyles.Number, CultureInfo.InvariantCulture, number) Then Return number
                Throw New FormatException($"{Label} harus berupa angka.")

            Case FieldKind.BooleanValue
                Return CsvUtil.ParseBool(value)

            Case FieldKind.Choice
                If value = "" Then Return DBNull.Value
                If ChoiceNumeric Then
                    Dim number As Integer
                    If Integer.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, number) Then Return number
                    Throw New FormatException($"{Label} tidak valid.")
                End If
                Return value

            Case Else
                Return value
        End Select
    End Function

    Public Function FormatValue(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Select Case Kind
            Case FieldKind.BooleanValue
                Return If(CBool(value), "1", "0")
            Case FieldKind.DecimalValue
                Return Convert.ToDecimal(value).ToString("0.####", CultureInfo.InvariantCulture)
            Case FieldKind.IntegerValue
                Return Convert.ToInt32(value).ToString(CultureInfo.InvariantCulture)
            Case Else
                Return Convert.ToString(value)
        End Select
    End Function

    Public Function SelectedValue(value As Object) As ChoiceItem
        If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
        For Each item In Choices
            If Convert.ToString(item.Value) = Convert.ToString(value) Then Return item
        Next
        Return Nothing
    End Function
End Class

Public Class TableDef
    Public Property TableName As String
    Public Property Title As String
    Public Property SelectSql As String
    Public Property KeyColumn As String
    Public Property IdentityKey As Boolean
    Public Property Fields As New List(Of FieldDef)
    Public Property HiddenColumns As New List(Of String)
    Public Property BooleanColumns As New List(Of String)
    Public Property ColumnTitles As New Dictionary(Of String, String)
    Public Property SearchColumns As New List(Of String)
    Public Property ExportColumns As New List(Of String)
    Public Property CanAdd As Boolean = True
    Public Property CanEdit As Boolean = True
    Public Property CanDelete As Boolean = True
    Public Property CanImport As Boolean = True

    Public Function AllExportColumns() As List(Of String)
        If ExportColumns.Count > 0 Then Return ExportColumns
        Dim columns As New List(Of String)
        If Not String.IsNullOrEmpty(KeyColumn) Then columns.Add(KeyColumn)
        For Each field In Fields
            columns.Add(field.Name)
        Next
        Return columns
    End Function

    Public Function FindField(name As String) As FieldDef
        Return Fields.FirstOrDefault(Function(field) field.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function TitleOf(column As String) As String
        Dim title As String = Nothing
        If ColumnTitles.TryGetValue(column, title) Then Return title
        Dim field = FindField(column)
        Return If(field IsNot Nothing, field.Label, column)
    End Function
End Class

Public Module TableDefs
    Private Function AddFields(table As TableDef, ParamArray fields As FieldDef()) As TableDef
        table.Fields.AddRange(fields)
        Return table
    End Function

    Public Function Jenjang() As TableDef
        Dim table As New TableDef With {
            .TableName = "Master_Jenjang",
            .Title = "Jenjang",
            .KeyColumn = "id_jenjang",
            .IdentityKey = True,
            .SelectSql = "SELECT id_jenjang, nama_jenjang, masa_studi_normal_smt, masa_studi_maks_smt, sks_minimal, sks_maksimal, jumlah_pertemuan_per_semester FROM Master_Jenjang ORDER BY nama_jenjang"
        }
        AddFields(table,
            New FieldDef With {.Name = "nama_jenjang", .Label = "Nama Jenjang", .Required = True, .MaxLength = 50},
            New FieldDef With {.Name = "masa_studi_normal_smt", .Label = "Masa Studi Normal (smt)", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 8},
            New FieldDef With {.Name = "masa_studi_maks_smt", .Label = "Masa Studi Maksimal (smt)", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 14},
            New FieldDef With {.Name = "sks_minimal", .Label = "SKS Minimal", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 120},
            New FieldDef With {.Name = "sks_maksimal", .Label = "SKS Maksimal", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 160},
            New FieldDef With {.Name = "jumlah_pertemuan_per_semester", .Label = "Pertemuan per Semester", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 16})
        table.ColumnTitles("id_jenjang") = "ID"
        table.SearchColumns.Add("nama_jenjang")
        Return table
    End Function

    Public Function Jurusan() As TableDef
        Dim table As New TableDef With {
            .TableName = "Jurusan",
            .Title = "Jurusan",
            .KeyColumn = "id_jurusan",
            .IdentityKey = True,
            .SelectSql = "SELECT id_jurusan, nama_jurusan FROM Jurusan ORDER BY nama_jurusan"
        }
        AddFields(table, New FieldDef With {.Name = "nama_jurusan", .Label = "Nama Jurusan", .Required = True, .MaxLength = 100})
        table.ColumnTitles("id_jurusan") = "ID"
        table.SearchColumns.Add("nama_jurusan")
        Return table
    End Function

    Public Function Prodi() As TableDef
        Dim table As New TableDef With {
            .TableName = "Prodi",
            .Title = "Prodi",
            .KeyColumn = "id_prodi",
            .IdentityKey = True,
            .SelectSql = "SELECT id_prodi, id_jurusan, nama_prodi FROM Prodi ORDER BY nama_prodi"
        }
        AddFields(table, New FieldDef With {.Name = "nama_prodi", .Label = "Nama Prodi", .Required = True, .MaxLength = 100})
        table.ColumnTitles("id_prodi") = "ID"
        Return table
    End Function

    Public Function Mahasiswa() As TableDef
        Dim table As New TableDef With {
            .TableName = "Mahasiswa",
            .Title = "Mahasiswa",
            .KeyColumn = "nim",
            .IdentityKey = False,
            .SelectSql = "SELECT m.nim, m.nama, m.id_jenjang, m.id_prodi, j.nama_jenjang, p.nama_prodi " &
                         "FROM Mahasiswa m " &
                         "JOIN Master_Jenjang j ON j.id_jenjang = m.id_jenjang " &
                         "JOIN Prodi p ON p.id_prodi = m.id_prodi " &
                         "ORDER BY m.nim"
        }
        AddFields(table,
            New FieldDef With {.Name = "nim", .Label = "NIM", .Required = True, .MaxLength = 20},
            New FieldDef With {.Name = "nama", .Label = "Nama", .Required = True, .MaxLength = 100},
            New FieldDef With {.Name = "id_jenjang", .Label = "Jenjang", .Kind = FieldKind.Choice, .Required = True, .ChoiceNumeric = True,
                               .ChoicesSql = "SELECT id_jenjang, nama_jenjang FROM Master_Jenjang ORDER BY nama_jenjang"},
            New FieldDef With {.Name = "id_prodi", .Label = "Prodi", .Kind = FieldKind.Choice, .Required = True, .ChoiceNumeric = True,
                               .ChoicesSql = "SELECT p.id_prodi, p.nama_prodi + ' - ' + j.nama_jurusan FROM Prodi p JOIN Jurusan j ON j.id_jurusan = p.id_jurusan ORDER BY p.nama_prodi"})
        table.HiddenColumns.AddRange({"id_jenjang", "id_prodi"})
        table.ColumnTitles("nim") = "NIM"
        table.ColumnTitles("nama") = "Nama"
        table.ColumnTitles("nama_jenjang") = "Jenjang"
        table.ColumnTitles("nama_prodi") = "Prodi"
        table.SearchColumns.AddRange({"nim", "nama", "nama_jenjang", "nama_prodi"})
        Return table
    End Function

    Public Function MataKuliah() As TableDef
        Dim table As New TableDef With {
            .TableName = "Mata_Kuliah",
            .Title = "Mata Kuliah",
            .KeyColumn = "kode_mk",
            .IdentityKey = False,
            .SelectSql = "SELECT kode_mk, nama_mk, sks, kategori_mk FROM Mata_Kuliah ORDER BY kode_mk"
        }
        Dim kategori As New FieldDef With {.Name = "kategori_mk", .Label = "Kategori", .Kind = FieldKind.Choice, .Required = True}
        kategori.Choices.AddRange({New ChoiceItem("UMUM", "UMUM"), New ChoiceItem("MPK", "MPK"), New ChoiceItem("MKKU", "MKKU")})
        AddFields(table,
            New FieldDef With {.Name = "kode_mk", .Label = "Kode MK", .Required = True, .MaxLength = 20},
            New FieldDef With {.Name = "nama_mk", .Label = "Nama Mata Kuliah", .Required = True, .MaxLength = 100},
            New FieldDef With {.Name = "sks", .Label = "SKS", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 2},
            kategori)
        table.ColumnTitles("kode_mk") = "Kode MK"
        table.ColumnTitles("nama_mk") = "Nama Mata Kuliah"
        table.SearchColumns.AddRange({"kode_mk", "nama_mk", "kategori_mk"})
        Return table
    End Function

    Public Function Riwayat() As TableDef
        Dim table As New TableDef With {
            .TableName = "Riwayat_Semester",
            .Title = "Riwayat Semester",
            .KeyColumn = "id_riwayat",
            .IdentityKey = True,
            .SelectSql = "SELECT r.id_riwayat, r.nim, r.semester_ke, r.tahun_akademik, r.status_semester, r.ips, r.jumlah_izin_sakit_sks, r.jumlah_alfa_sks, r.menit_telat, m.nama " &
                         "FROM Riwayat_Semester r JOIN Mahasiswa m ON m.nim = r.nim " &
                         "ORDER BY r.tahun_akademik DESC, r.semester_ke DESC, r.nim"
        }
        Dim status As New FieldDef With {.Name = "status_semester", .Label = "Status Semester", .Kind = FieldKind.Choice, .Required = True}
        status.Choices.AddRange({
            New ChoiceItem("AKTIF", "AKTIF"),
            New ChoiceItem("MENGULANG", "MENGULANG"),
            New ChoiceItem("CUTI_NILAI", "CUTI_NILAI"),
            New ChoiceItem("CUTI_ABSEN", "CUTI_ABSEN"),
            New ChoiceItem("CUTI_PERMINTAAN", "CUTI_PERMINTAAN"),
            New ChoiceItem("CUTI_TIDAK_DIRENCANAKAN", "CUTI_TIDAK_DIRENCANAKAN"),
            New ChoiceItem("TIDAK_REGISTRASI", "TIDAK_REGISTRASI")})
        AddFields(table,
            New FieldDef With {.Name = "nim", .Label = "Mahasiswa", .Kind = FieldKind.Choice, .Required = True,
                               .ChoicesSql = "SELECT nim, nim + ' - ' + nama FROM Mahasiswa ORDER BY nim"},
            New FieldDef With {.Name = "semester_ke", .Label = "Semester Ke", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 1},
            New FieldDef With {.Name = "tahun_akademik", .Label = "Tahun Akademik", .Required = True, .MaxLength = 9},
            status,
            New FieldDef With {.Name = "ips", .Label = "IPS", .Kind = FieldKind.DecimalValue},
            New FieldDef With {.Name = "jumlah_izin_sakit_sks", .Label = "Jumlah Izin/Sakit (SKS)", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 0},
            New FieldDef With {.Name = "jumlah_alfa_sks", .Label = "Jumlah Alfa (SKS)", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 0},
            New FieldDef With {.Name = "menit_telat", .Label = "Menit Telat", .Kind = FieldKind.IntegerValue, .Required = True, .DefaultValue = 0})
        table.ColumnTitles("id_riwayat") = "ID"
        table.ColumnTitles("nim") = "NIM"
        table.ColumnTitles("nama") = "Nama"
        table.ColumnTitles("semester_ke") = "Smt"
        table.ColumnTitles("tahun_akademik") = "Tahun Akademik"
        table.ColumnTitles("status_semester") = "Status"
        table.ColumnTitles("ips") = "IPS"
        table.ColumnTitles("jumlah_izin_sakit_sks") = "Jumlah Izin/Sakit (SKS)"
        table.ColumnTitles("jumlah_alfa_sks") = "Jumlah Alfa (SKS)"
        table.ColumnTitles("menit_telat") = "Menit Telat"
        table.SearchColumns.AddRange({"nim", "nama", "tahun_akademik", "status_semester"})
        Return table
    End Function

    Public Function Analisis() As TableDef
        Dim table As New TableDef With {
            .TableName = "Hasil_Analisis_Risiko",
            .Title = "Hasil Analisis Risiko",
            .KeyColumn = "id_analisis",
            .IdentityKey = True,
            .SelectSql = "WITH LatestAnalisis AS (" &
                         "SELECT h.id_analisis, h.nim, m.nama, h.tanggal_analisis, h.ipk_input, h.ips_terakhir_input, h.skor_penalti_input, " &
                         "h.jumlah_cuti_mengulang_input, h.jam_absen_input, h.z_value, h.z_value_override, h.profil_risiko, " &
                         "h.flag_do_absen_menit, h.flag_larangan_uas, h.flag_mengundurkan_diri, " &
                         "ROW_NUMBER() OVER (PARTITION BY h.nim ORDER BY h.tanggal_analisis DESC, h.id_analisis DESC) AS rn " &
                         "FROM Hasil_Analisis_Risiko h JOIN Mahasiswa m ON m.nim = h.nim" &
                         ") " &
                         "SELECT id_analisis, nim, nama, tanggal_analisis, ipk_input, ips_terakhir_input, skor_penalti_input, " &
                         "jumlah_cuti_mengulang_input, jam_absen_input, z_value, z_value_override, profil_risiko, " &
                         "flag_do_absen_menit, flag_larangan_uas, flag_mengundurkan_diri " &
                         "FROM LatestAnalisis WHERE rn = 1 " &
                         "ORDER BY tanggal_analisis DESC, id_analisis DESC",
            .CanAdd = False,
            .CanEdit = False,
            .CanImport = False
        }
        table.ExportColumns.AddRange({"id_analisis", "nim", "nama", "tanggal_analisis", "ipk_input", "ips_terakhir_input",
            "skor_penalti_input", "jumlah_cuti_mengulang_input", "jam_absen_input", "z_value", "z_value_override", "profil_risiko",
            "flag_do_absen_menit", "flag_larangan_uas", "flag_mengundurkan_diri"})
        table.BooleanColumns.AddRange({"flag_do_absen_menit", "flag_larangan_uas", "flag_mengundurkan_diri"})
        table.ColumnTitles("id_analisis") = "ID"
        table.ColumnTitles("nim") = "NIM"
        table.ColumnTitles("nama") = "Nama"
        table.ColumnTitles("tanggal_analisis") = "Tanggal"
        table.ColumnTitles("ipk_input") = "IPK"
        table.ColumnTitles("ips_terakhir_input") = "IPS Terakhir"
        table.ColumnTitles("skor_penalti_input") = "Skor Penalti"
        table.ColumnTitles("jumlah_cuti_mengulang_input") = "Cuti/Mengulang"
        table.ColumnTitles("jam_absen_input") = "Jam Absen"
        table.ColumnTitles("z_value") = "Skor (Z)"
        table.ColumnTitles("z_value_override") = "Override (Z)"
        table.ColumnTitles("profil_risiko") = "Profil"
        table.ColumnTitles("flag_do_absen_menit") = "DO Absen"
        table.ColumnTitles("flag_larangan_uas") = "Larangan UAS"
        table.ColumnTitles("flag_mengundurkan_diri") = "Mengundurkan Diri"
        table.SearchColumns.AddRange({"nim", "nama", "profil_risiko"})
        Return table
    End Function
End Module
