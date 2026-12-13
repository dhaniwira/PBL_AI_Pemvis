Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

''' <summary>Jurusan beserta daftar prodi sebagai detail di sisi kanan.</summary>
Public Class JurusanPage
    Inherits UserControl
    Implements IRefreshable

    Private ReadOnly _jurusanPage As CrudPage
    Private ReadOnly _list As New ListView()
    Private ReadOnly _title As Label
    Private ReadOnly _subtitle As Label
    Private ReadOnly _addButton As Button
    Private ReadOnly _editButton As Button
    Private ReadOnly _deleteButton As Button
    Private ReadOnly _importButton As Button
    Private ReadOnly _exportButton As Button
    Private _prodiDef As TableDef

    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Bg

        _jurusanPage = New CrudPage(TableDefs.Jurusan())
        _prodiDef = TableDefs.Prodi()

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 57))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 43))
        Controls.Add(root)

        _jurusanPage.Margin = New Padding(0, 0, 8, 0)
        root.Controls.Add(_jurusanPage, 0, 0)

        Dim detail = Theme.MakeCard()
        detail.Dock = DockStyle.Fill
        detail.Margin = New Padding(8, 0, 0, 0)
        detail.Padding = New Padding(20, 16, 20, 12)
        root.Controls.Add(detail, 1, 0)

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Color.Transparent
        }
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        detail.Controls.Add(layout)

        Dim headingPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}
        _title = Theme.MakeLabel("Prodi", 11, True)
        _title.Location = New Point(0, 0)
        _subtitle = Theme.MakeLabel("Pilih jurusan di sebelah kiri.", 8.5, False, Theme.TextMuted)
        _subtitle.Location = New Point(0, 26)
        headingPanel.Controls.Add(_title)
        headingPanel.Controls.Add(_subtitle)
        layout.Controls.Add(headingPanel, 0, 0)

        _addButton = Theme.MakeButton("Tambah")
        _editButton = Theme.MakeButton("Edit", False)
        _deleteButton = Theme.MakeButton("Hapus", False)
        _importButton = Theme.MakeButton("Impor CSV", False)
        _exportButton = Theme.MakeButton("Ekspor CSV", False)

        Dim actions As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        actions.Controls.Add(_addButton)
        actions.Controls.Add(_editButton)
        actions.Controls.Add(_deleteButton)
        actions.Controls.Add(_importButton)
        actions.Controls.Add(_exportButton)
        layout.Controls.Add(actions, 0, 1)

        _list.View = View.Details
        _list.FullRowSelect = True
        _list.HideSelection = False
        _list.BorderStyle = BorderStyle.None
        _list.Dock = DockStyle.Fill
        _list.Font = Theme.FontOf(9.5)
        _list.BackColor = Theme.Card
        _list.ForeColor = Theme.TextMain
        _list.Columns.Add("ID", 52)
        _list.Columns.Add("Nama Prodi", 320)
        layout.Controls.Add(_list, 0, 2)

        Dim footer As New Label With {
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .ForeColor = Theme.TextMuted,
            .Font = Theme.FontOf(8.5),
            .Text = "0 prodi"
        }
        layout.Controls.Add(footer, 0, 3)

        AddHandler _jurusanPage.SelectionChanged, Sub(sender, e) LoadProdi()
        AddHandler _list.SelectedIndexChanged, Sub(sender, e) UpdateButtons()
        AddHandler _list.Resize, Sub(sender, e) ResizeListColumns()
        AddHandler _addButton.Click, Sub(sender, e) AddProdi()
        AddHandler _editButton.Click, Sub(sender, e) EditProdi()
        AddHandler _deleteButton.Click, Sub(sender, e) DeleteProdi()
        AddHandler _importButton.Click, Sub(sender, e) ImportProdi()
        AddHandler _exportButton.Click, Sub(sender, e) ExportProdi()

        _footer = footer
        UpdateButtons()
    End Sub

    Private _footer As Label

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        _jurusanPage.RefreshData()
        LoadProdi()
    End Sub

    Private ReadOnly Property SelectedJurusan As DataRow
        Get
            Return _jurusanPage.SelectedRow
        End Get
    End Property

    Private Sub LoadProdi()
        Dim jurusan = SelectedJurusan
        _list.Items.Clear()

        If jurusan Is Nothing Then
            _title.Text = "Prodi"
            _subtitle.Text = "Pilih jurusan di sebelah kiri."
            _footer.Text = "0 prodi"
            UpdateButtons()
            Return
        End If

        Dim idJurusan = Convert.ToInt32(jurusan("id_jurusan"))
        _title.Text = "Prodi — " & Convert.ToString(jurusan("nama_jurusan"))

        Try
            Dim data = Db.Query("SELECT id_prodi, nama_prodi FROM Prodi WHERE id_jurusan = @id ORDER BY nama_prodi",
                                New SqlParameter("@id", idJurusan))
            For Each row As DataRow In data.Rows
                Dim item As New ListViewItem(Convert.ToString(row("id_prodi")))
                item.SubItems.Add(Convert.ToString(row("nama_prodi")))
                item.Tag = Convert.ToInt32(row("id_prodi"))
                _list.Items.Add(item)
            Next
            _subtitle.Text = $"{data.Rows.Count} program studi"
            _footer.Text = $"{data.Rows.Count} prodi"
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try

        ResizeListColumns()
        UpdateButtons()
    End Sub

    Private Sub ResizeListColumns()
        If _list.Columns.Count < 2 Then Return
        _list.Columns(1).Width = Math.Max(120, _list.ClientSize.Width - _list.Columns(0).Width - 4)
    End Sub

    Private Sub UpdateButtons()
        Dim hasJurusan = SelectedJurusan IsNot Nothing
        Dim selected = _list.SelectedItems.Count > 0
        _addButton.Enabled = hasJurusan
        _editButton.Enabled = hasJurusan AndAlso selected
        _deleteButton.Enabled = hasJurusan AndAlso selected
        _importButton.Enabled = hasJurusan
        _exportButton.Enabled = hasJurusan AndAlso _list.Items.Count > 0
    End Sub

    Private Function SelectedProdiId() As Integer?
        If _list.SelectedItems.Count = 0 Then Return Nothing
        Return Convert.ToInt32(_list.SelectedItems(0).Tag)
    End Function

    Private Sub AddProdi()
        Dim jurusan = SelectedJurusan
        If jurusan Is Nothing Then Return
        Dim extra As New Dictionary(Of String, Object) From {
            {"id_jurusan", Convert.ToInt32(jurusan("id_jurusan"))}
        }
        Using dialog As New EditorDialog(_prodiDef, Nothing, extra)
            If dialog.ShowDialog(FindForm()) = DialogResult.OK Then LoadProdi()
        End Using
    End Sub

    Private Sub EditProdi()
        Dim idProdi = SelectedProdiId()
        If idProdi Is Nothing Then Return
        Try
            Dim data = Db.Query("SELECT id_prodi, nama_prodi FROM Prodi WHERE id_prodi = @id",
                                New SqlParameter("@id", idProdi.Value))
            If data.Rows.Count = 0 Then Return
            Using dialog As New EditorDialog(_prodiDef, data.Rows(0))
                If dialog.ShowDialog(FindForm()) = DialogResult.OK Then LoadProdi()
            End Using
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub DeleteProdi()
        Dim idProdi = SelectedProdiId()
        If idProdi Is Nothing Then Return
        Dim name = _list.SelectedItems(0).SubItems(1).Text
        If MessageBox.Show($"Hapus prodi {name}?", "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        Try
            Db.Execute("DELETE FROM Prodi WHERE id_prodi = @id", New SqlParameter("@id", idProdi.Value))
            LoadProdi()
        Catch ex As SqlException When ex.Number = 547
            Theme.ShowError("Prodi tidak dapat dihapus karena masih digunakan oleh mahasiswa.")
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub ExportProdi()
        Dim jurusan = SelectedJurusan
        If jurusan Is Nothing Then Return
        Using dialog As New SaveFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .FileName = "Prodi_" & Convert.ToString(jurusan("nama_jurusan")).Replace(" ", "_") & ".csv"
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Try
                Dim rows As New List(Of String())
                For Each item As ListViewItem In _list.Items
                    rows.Add({item.Text, item.SubItems(1).Text})
                Next
                CsvUtil.Write(dialog.FileName, {"id_prodi", "nama_prodi"}, rows)
                Theme.ShowInfo($"Data prodi berhasil diekspor ke:{vbCrLf}{dialog.FileName}")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub ImportProdi()
        Dim jurusan = SelectedJurusan
        If jurusan Is Nothing Then Return
        Using dialog As New OpenFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .Title = "Impor Prodi"
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return

            Try
                Dim csv = CsvUtil.Read(dialog.FileName)
                If Not csv.Headers.Contains("nama_prodi") Then
                    Theme.ShowError("Header CSV harus memiliki kolom nama_prodi.")
                    Return
                End If

                Dim idJurusan = Convert.ToInt32(jurusan("id_jurusan"))
                Dim inserted = 0
                Dim updated = 0
                Dim errors As New List(Of String)

                Using connection = Db.GetConnection()
                    Using transaction = connection.BeginTransaction()
                        Try
                            For index = 0 To csv.Rows.Count - 1
                                Dim savePoint = "prodi" & index
                                transaction.Save(savePoint)
                                Try
                                    Dim row = csv.Rows(index)
                                    Dim name = CsvUtil.Value(row, "nama_prodi")
                                    If name = "" Then Throw New FormatException("Nama prodi kosong.")
                                    If name.Length > 100 Then Throw New FormatException("Nama prodi maksimal 100 karakter.")

                                    Dim idText = CsvUtil.Value(row, "id_prodi")
                                    Dim isUpdate = False
                                    If idText <> "" Then
                                        Dim idProdi As Integer
                                        If Not Integer.TryParse(idText, idProdi) Then Throw New FormatException("ID prodi tidak valid.")
                                        Using command As New SqlCommand("SELECT COUNT(*) FROM Prodi WHERE id_prodi = @id AND id_jurusan = @jurusan", connection, transaction)
                                            command.Parameters.AddWithValue("@id", idProdi)
                                            command.Parameters.AddWithValue("@jurusan", idJurusan)
                                            isUpdate = Convert.ToInt32(command.ExecuteScalar()) > 0
                                        End Using
                                        If isUpdate Then
                                            Using command As New SqlCommand("UPDATE Prodi SET nama_prodi = @nama WHERE id_prodi = @id", connection, transaction)
                                                command.Parameters.AddWithValue("@nama", name)
                                                command.Parameters.AddWithValue("@id", idProdi)
                                                command.ExecuteNonQuery()
                                            End Using
                                        End If
                                    End If

                                    If Not isUpdate Then
                                        Using command As New SqlCommand("INSERT INTO Prodi (id_jurusan, nama_prodi) VALUES (@jurusan, @nama)", connection, transaction)
                                            command.Parameters.AddWithValue("@jurusan", idJurusan)
                                            command.Parameters.AddWithValue("@nama", name)
                                            command.ExecuteNonQuery()
                                        End Using
                                        inserted += 1
                                    Else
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

                LoadProdi()
                Dim message = $"{inserted} prodi ditambahkan, {updated} prodi diperbarui."
                If errors.Count > 0 Then
                    message &= vbCrLf & vbCrLf & $"{errors.Count} baris gagal:" & vbCrLf & String.Join(vbCrLf, errors.Take(10))
                End If
                Theme.ShowInfo(message, "Hasil impor")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub
End Class
