Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

''' <summary>Impor/ekspor nilai per periode dan mata kuliah.</summary>
Public Class NilaiPage
    Inherits UserControl
    Implements IRefreshable

    Private ReadOnly _tahun As New ComboBox()
    Private ReadOnly _semester As New NumericUpDown()
    Private ReadOnly _mataKuliah As New ComboBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _status As New Label()
    Private _importButton As Button
    Private _exportButton As Button
    Private _deleteButton As Button
    Private _loadButton As Button
    Private _data As New DataTable()
    Private _loading As Boolean

    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Bg

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Color.Transparent
        }
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 170))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Controls.Add(root)

        root.Controls.Add(BuildFilterCard(), 0, 0)
        root.Controls.Add(BuildGridCard(), 0, 1)

        AddHandler _importButton.Click, Sub(sender, e) ImportCsv()
        AddHandler _exportButton.Click, Sub(sender, e) ExportCsv()
        AddHandler _deleteButton.Click, Sub(sender, e) DeleteNilai()
        AddHandler _loadButton.Click, Sub(sender, e) LoadNilai()
        AddHandler _grid.SelectionChanged, Sub(sender, e) UpdateButtons()
        AddHandler _grid.DataBindingComplete, Sub(sender, e) UpdateStatus()
        AddHandler _grid.CellFormatting, AddressOf FormatCell
        AddHandler _semester.ValueChanged, Sub(sender, e) LoadNilai()
        AddHandler _mataKuliah.SelectedIndexChanged,
            Sub(sender, e)
                If Not _loading Then LoadNilai()
            End Sub
    End Sub

    Private Function BuildFilterCard() As Control
        Dim card = Theme.MakeCard()
        card.Dock = DockStyle.Fill
        card.Margin = New Padding(0, 0, 0, 16)
        card.Padding = New Padding(20, 16, 20, 16)

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.Transparent
        }
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        card.Controls.Add(layout)

        Dim title = Theme.MakeLabel("Periode & Mata Kuliah", 10.5, True)
        layout.Controls.Add(title, 0, 0)

        Dim filters As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .WrapContents = False,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }

        _tahun.DropDownStyle = ComboBoxStyle.DropDown
        _tahun.Font = Theme.FontOf(9.5)
        _tahun.Width = 110
        _tahun.Margin = New Padding(0, 7, 20, 0)

        _semester.Minimum = 1
        _semester.Maximum = 14
        _semester.Value = 1
        _semester.Font = Theme.FontOf(9.5)
        _semester.Width = 64
        _semester.Margin = New Padding(0, 7, 20, 0)

        _mataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        _mataKuliah.Font = Theme.FontOf(9.5)
        _mataKuliah.Width = 360
        _mataKuliah.Margin = New Padding(0, 7, 0, 0)

        filters.Controls.Add(FieldLabel("Tahun Akademik"))
        filters.Controls.Add(_tahun)
        filters.Controls.Add(FieldLabel("Semester"))
        filters.Controls.Add(_semester)
        filters.Controls.Add(FieldLabel("Mata Kuliah"))
        filters.Controls.Add(_mataKuliah)
        layout.Controls.Add(filters, 0, 1)

        Dim actions As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .WrapContents = False,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }

        _importButton = Theme.MakeButton("Impor CSV")
        _exportButton = Theme.MakeButton("Ekspor CSV", False)
        _deleteButton = Theme.MakeButton("Hapus Nilai", False)
        _loadButton = Theme.MakeButton("Muat", False)
        _deleteButton.ForeColor = Theme.Danger
        actions.Controls.Add(_importButton)
        actions.Controls.Add(_exportButton)
        actions.Controls.Add(_deleteButton)
        actions.Controls.Add(_loadButton)

        Dim hint = Theme.MakeLabel("Format CSV: nim, nama_mahasiswa, na, jumlah_alfa", 8.5, False, Theme.TextMuted)
        hint.Margin = New Padding(16, 10, 0, 0)
        actions.Controls.Add(hint)
        layout.Controls.Add(actions, 0, 2)

        Return card
    End Function

    Private Function FieldLabel(text As String) As Label
        Dim label = Theme.MakeLabel(text, 8.5, True, Theme.TextMuted)
        label.Margin = New Padding(0, 12, 8, 0)
        Return label
    End Function

    Private Function BuildGridCard() As Control
        Dim card = Theme.MakeCard()
        card.Dock = DockStyle.Fill
        card.Margin = New Padding(0, 8, 0, 0)
        card.Padding = New Padding(20, 14, 20, 10)

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.Transparent
        }
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 38))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        card.Controls.Add(layout)

        Dim header As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}
        Dim title = Theme.MakeLabel("Daftar Nilai", 10.5, True)
        title.Location = New Point(0, 6)
        header.Controls.Add(title)
        layout.Controls.Add(header, 0, 0)

        Theme.StyleGrid(_grid)
        layout.Controls.Add(_grid, 0, 1)

        _status.Dock = DockStyle.Fill
        _status.TextAlign = ContentAlignment.MiddleLeft
        _status.Font = Theme.FontOf(8.5)
        _status.ForeColor = Theme.TextMuted
        _status.Text = "Pilih periode dan mata kuliah."
        layout.Controls.Add(_status, 0, 2)

        Return card
    End Function

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        LoadYears()
        LoadMataKuliah()
        LoadNilai()
    End Sub

    Private Sub LoadYears()
        _loading = True
        Try
            Dim selected = _tahun.Text.Trim()
            Dim years As New SortedSet(Of String)()
            Dim now = DateTime.Now
            Dim start = If(now.Month >= 8, now.Year, now.Year - 1)
            For offset = -3 To 3
                years.Add($"{start + offset}/{start + offset + 1}")
            Next

            Try
                Dim existing = Db.Query("SELECT DISTINCT tahun_akademik FROM Riwayat_Semester")
                For Each row As DataRow In existing.Rows
                    Dim value = Convert.ToString(row(0))
                    If value.Length > 0 Then years.Add(value)
                Next
            Catch
                ' Riwayat boleh masih kosong saat pertama kali dipakai.
            End Try

            _tahun.Items.Clear()
            For Each academicYear In years
                _tahun.Items.Add(academicYear)
            Next

            If selected <> "" Then
                _tahun.Text = selected
            Else
                _tahun.Text = $"{start}/{start + 1}"
            End If
        Finally
            _loading = False
        End Try
    End Sub

    Private Sub LoadMataKuliah()
        _loading = True
        Try
            Dim selected = Convert.ToString(_mataKuliah.SelectedValue)
            Dim data = Db.Query("SELECT kode_mk, kode_mk + ' - ' + nama_mk AS display FROM Mata_Kuliah ORDER BY kode_mk")
            _mataKuliah.DataSource = data
            _mataKuliah.DisplayMember = "display"
            _mataKuliah.ValueMember = "kode_mk"

            If selected <> "" Then
                For Each row As DataRow In data.Rows
                    If Convert.ToString(row("kode_mk")) = selected Then
                        _mataKuliah.SelectedValue = selected
                        Exit For
                    End If
                Next
            End If
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        Finally
            _loading = False
        End Try
    End Sub

    Private Sub LoadNilai()
        If _loading Then Return
        If _mataKuliah.SelectedValue Is Nothing Then
            _data = New DataTable()
            _grid.DataSource = _data
            _status.Text = "Belum ada mata kuliah. Tambahkan melalui menu Mata Kuliah."
            UpdateButtons()
            Return
        End If

        Try
            Dim currentRow = SelectedRow()
            _data = Db.Query(
                "SELECT n.id_nilai, m.nim, m.nama, n.nilai_akhir AS na, n.jumlah_alfa_pertemuan AS jumlah_alfa, n.huruf_mutu, n.angka_mutu " &
                "FROM Nilai_Mata_Kuliah n " &
                "JOIN Riwayat_Semester r ON r.id_riwayat = n.id_riwayat " &
                "JOIN Mahasiswa m ON m.nim = r.nim " &
                "WHERE n.kode_mk = @mk AND r.semester_ke = @smt AND r.tahun_akademik = @tahun " &
                "ORDER BY m.nim",
                New SqlParameter("@mk", _mataKuliah.SelectedValue),
                New SqlParameter("@smt", Convert.ToInt32(_semester.Value)),
                New SqlParameter("@tahun", _tahun.Text.Trim()))

            _grid.DataSource = _data
            ConfigureGrid()
            UpdateStatus()

            If currentRow IsNot Nothing Then
                For Each row As DataGridViewRow In _grid.Rows
                    If Convert.ToString(row.Cells("id_nilai").Value) = Convert.ToString(currentRow("id_nilai")) Then
                        row.Selected = True
                        For Each cell As DataGridViewCell In row.Cells
                            If cell.OwningColumn.Visible Then
                                _grid.CurrentCell = cell
                                Exit For
                            End If
                        Next
                        Exit For
                    End If
                Next
            End If
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
        UpdateButtons()
    End Sub

    Private Sub ConfigureGrid()
        Dim titles As New Dictionary(Of String, String) From {
            {"nim", "NIM"},
            {"nama", "Nama"},
            {"na", "NA"},
            {"jumlah_alfa", "Jumlah Alfa"},
            {"huruf_mutu", "Huruf"},
            {"angka_mutu", "Angka"}
        }

        For Each column As DataGridViewColumn In _grid.Columns
            Dim name = column.DataPropertyName
            column.HeaderText = If(titles.ContainsKey(name), titles(name), name)
            column.MinimumWidth = 80
            column.FillWeight = If(name = "nama", 180, 100)
            If name = "id_nilai" Then column.Visible = False
        Next
    End Sub

    Private Function SelectedRow() As DataRow
        If _grid.CurrentRow Is Nothing Then Return Nothing
        Dim viewRow = TryCast(_grid.CurrentRow.DataBoundItem, DataRowView)
        Return If(viewRow IsNot Nothing, viewRow.Row, Nothing)
    End Function

    Private Sub FormatCell(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse e.Value Is DBNull.Value Then Return
        If TypeOf e.Value Is Decimal Then
            e.Value = Convert.ToDecimal(e.Value).ToString("0.##", CultureInfo.InvariantCulture)
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub UpdateStatus()
        _status.Text = $"{_grid.Rows.Count} nilai"
    End Sub

    Private Sub UpdateButtons()
        Dim hasRow = SelectedRow() IsNot Nothing
        _deleteButton.Enabled = hasRow
        _exportButton.Enabled = _grid.Rows.Count > 0
        _importButton.Enabled = _mataKuliah.SelectedValue IsNot Nothing
    End Sub

    Private Sub ImportCsv()
        If _mataKuliah.SelectedValue Is Nothing Then
            Theme.ShowInfo("Pilih mata kuliah terlebih dahulu.")
            Return
        End If

        Dim tahun = _tahun.Text.Trim()
        If Not Regex.IsMatch(tahun, "^\d{4}/\d{4}$") Then
            Theme.ShowInfo("Tahun akademik harus berformat YYYY/YYYY, misalnya 2026/2027.")
            Return
        End If

        Using dialog As New OpenFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .Title = "Impor Nilai"
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return

            Try
                Dim csv = CsvUtil.Read(dialog.FileName)
                Dim required As String() = {"nim", "nama_mahasiswa", "na", "jumlah_alfa"}
                Dim missing = required.Where(Function(column) Not csv.Headers.Contains(column)).ToList()
                If missing.Count > 0 Then
                    Theme.ShowError("Header CSV tidak lengkap. Kolom yang hilang: " & String.Join(", ", missing))
                    Return
                End If

                Dim inserted = 0
                Dim updated = 0
                Dim warnings As New List(Of String)
                Dim errors As New List(Of String)
                Dim kodeMk = Convert.ToString(_mataKuliah.SelectedValue)
                Dim semester = Convert.ToInt32(_semester.Value)

                Using connection = Db.GetConnection()
                    Using transaction = connection.BeginTransaction()
                        Try
                            For index = 0 To csv.Rows.Count - 1
                                Dim savePoint = "nilai" & index
                                transaction.Save(savePoint)
                                Try
                                    Dim row = csv.Rows(index)
                                    Dim nim = CsvUtil.Value(row, "nim")
                                    Dim nama = CsvUtil.Value(row, "nama_mahasiswa")
                                    Dim nilaiText = CsvUtil.Value(row, "na")
                                    Dim alfaText = CsvUtil.Value(row, "jumlah_alfa")

                                    If nim = "" Then Throw New FormatException("NIM kosong.")
                                    If nama = "" Then Throw New FormatException("Nama Mahasiswa kosong.")

                                    Dim nilai As Decimal
                                    If Not Decimal.TryParse(nilaiText.Replace(","c, "."c), NumberStyles.Number, CultureInfo.InvariantCulture, nilai) Then
                                        Throw New FormatException("NA harus berupa angka.")
                                    End If
                                    If nilai < 0 OrElse nilai > 100 Then Throw New FormatException("NA harus antara 0 dan 100.")

                                    Dim alfa As Integer
                                    If Not Integer.TryParse(alfaText, alfa) OrElse alfa < 0 Then
                                        Throw New FormatException("Jumlah alfa harus berupa bilangan bulat >= 0.")
                                    End If

                                    Dim namaDatabase As String
                                    Using command As New SqlCommand("SELECT nama FROM Mahasiswa WHERE nim = @nim", connection, transaction)
                                        command.Parameters.AddWithValue("@nim", nim)
                                        namaDatabase = Convert.ToString(command.ExecuteScalar())
                                    End Using
                                    If namaDatabase = "" Then Throw New FormatException($"NIM {nim} tidak ditemukan.")

                                    If Not namaDatabase.Equals(nama, StringComparison.OrdinalIgnoreCase) Then
                                        warnings.Add($"Baris {index + 2}: nama CSV '{nama}' berbeda dengan database '{namaDatabase}'.")
                                    End If

                                    Dim idRiwayat As Integer
                                    Using command As New SqlCommand(
                                        "SELECT TOP 1 id_riwayat FROM Riwayat_Semester WHERE nim = @nim AND semester_ke = @smt AND tahun_akademik = @tahun ORDER BY id_riwayat",
                                        connection, transaction)
                                        command.Parameters.AddWithValue("@nim", nim)
                                        command.Parameters.AddWithValue("@smt", semester)
                                        command.Parameters.AddWithValue("@tahun", tahun)
                                        Dim value = command.ExecuteScalar()
                                        If value IsNot Nothing AndAlso value IsNot DBNull.Value Then idRiwayat = Convert.ToInt32(value)
                                    End Using

                                    If idRiwayat = 0 Then
                                        Using command As New SqlCommand(
                                            "INSERT INTO Riwayat_Semester (nim, semester_ke, tahun_akademik, status_semester) VALUES (@nim, @smt, @tahun, 'AKTIF'); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                                            connection, transaction)
                                            command.Parameters.AddWithValue("@nim", nim)
                                            command.Parameters.AddWithValue("@smt", semester)
                                            command.Parameters.AddWithValue("@tahun", tahun)
                                            idRiwayat = Convert.ToInt32(command.ExecuteScalar())
                                        End Using
                                    End If

                                    Dim idNilai As Integer
                                    Using command As New SqlCommand(
                                        "SELECT TOP 1 id_nilai FROM Nilai_Mata_Kuliah WHERE id_riwayat = @riwayat AND kode_mk = @mk ORDER BY id_nilai",
                                        connection, transaction)
                                        command.Parameters.AddWithValue("@riwayat", idRiwayat)
                                        command.Parameters.AddWithValue("@mk", kodeMk)
                                        Dim value = command.ExecuteScalar()
                                        If value IsNot Nothing AndAlso value IsNot DBNull.Value Then idNilai = Convert.ToInt32(value)
                                    End Using

                                    If idNilai = 0 Then
                                        Using command As New SqlCommand(
                                            "INSERT INTO Nilai_Mata_Kuliah (id_riwayat, kode_mk, nilai_akhir, jumlah_alfa_pertemuan) VALUES (@riwayat, @mk, @nilai, @alfa)",
                                            connection, transaction)
                                            command.Parameters.AddWithValue("@riwayat", idRiwayat)
                                            command.Parameters.AddWithValue("@mk", kodeMk)
                                            command.Parameters.AddWithValue("@nilai", nilai)
                                            command.Parameters.AddWithValue("@alfa", alfa)
                                            command.ExecuteNonQuery()
                                        End Using
                                        inserted += 1
                                    Else
                                        Using command As New SqlCommand(
                                            "UPDATE Nilai_Mata_Kuliah SET nilai_akhir = @nilai, jumlah_alfa_pertemuan = @alfa WHERE id_nilai = @id",
                                            connection, transaction)
                                            command.Parameters.AddWithValue("@nilai", nilai)
                                            command.Parameters.AddWithValue("@alfa", alfa)
                                            command.Parameters.AddWithValue("@id", idNilai)
                                            command.ExecuteNonQuery()
                                        End Using
                                        updated += 1
                                    End If
                                Catch ex As Exception
                                    transaction.Rollback(savePoint)
                                    errors.Add($"Baris {index + 2}: {ex.Message}")
                                End Try
                            Next
                            transaction.Commit()
                        Catch
                            transaction.Rollback()
                            Throw
                        End Try
                    End Using
                End Using

                LoadNilai()

                Dim message = $"{inserted} nilai ditambahkan, {updated} nilai diperbarui."
                If warnings.Count > 0 Then
                    message &= vbCrLf & vbCrLf & $"{warnings.Count} baris memakai nama dari database:" & vbCrLf &
                               String.Join(vbCrLf, warnings.Take(5))
                End If
                If errors.Count > 0 Then
                    message &= vbCrLf & vbCrLf & $"{errors.Count} baris gagal:" & vbCrLf &
                               String.Join(vbCrLf, errors.Take(10))
                End If
                Theme.ShowInfo(message, "Hasil impor nilai")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub ExportCsv()
        If _data Is Nothing OrElse _data.Rows.Count = 0 Then
            Theme.ShowInfo("Tidak ada nilai untuk diekspor pada periode ini.")
            Return
        End If

        Using dialog As New SaveFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .FileName = $"Nilai_{_mataKuliah.SelectedValue}_{_tahun.Text.Replace("/", "-")}_Smt{_semester.Value}.csv"
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Try
                Dim rows As New List(Of String())
                For Each row As DataRow In _data.Rows
                    rows.Add({
                        Convert.ToString(row("nim")),
                        Convert.ToString(row("nama")),
                        Convert.ToDecimal(row("na")).ToString("0.##", CultureInfo.InvariantCulture),
                        Convert.ToString(row("jumlah_alfa"), CultureInfo.InvariantCulture)
                    })
                Next
                CsvUtil.Write(dialog.FileName, {"nim", "nama_mahasiswa", "na", "jumlah_alfa"}, rows)
                Theme.ShowInfo($"Nilai berhasil diekspor ke:{vbCrLf}{dialog.FileName}")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub DeleteNilai()
        Dim row = SelectedRow()
        If row Is Nothing Then Return
        Dim nim = Convert.ToString(row("nim"))
        Dim nama = Convert.ToString(row("nama"))
        If MessageBox.Show($"Hapus nilai {nama} ({nim})?", "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        Try
            Db.Execute("DELETE FROM Nilai_Mata_Kuliah WHERE id_nilai = @id", New SqlParameter("@id", row("id_nilai")))
            LoadNilai()
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub
End Class
