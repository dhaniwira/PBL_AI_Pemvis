Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

''' <summary>Halaman CRUD generik untuk tabel master dan tabel hasil analisis.</summary>
Public Class CrudPage
    Inherits UserControl
    Implements IRefreshable

    Private ReadOnly _table As TableDef
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _search As New TextBox()
    Private ReadOnly _status As New Label()
    Private ReadOnly _addButton As Button
    Private ReadOnly _editButton As Button
    Private ReadOnly _deleteButton As Button
    Private ReadOnly _importButton As Button
    Private ReadOnly _exportButton As Button
    Private ReadOnly _refreshButton As Button
    Private ReadOnly _actionButton As Button
    Private ReadOnly _actionHandler As Func(Of CrudPage, Task)
    Private _data As New DataTable()

    Public Event SelectionChanged As EventHandler

    Public ReadOnly Property Table As TableDef
        Get
            Return _table
        End Get
    End Property

    Public ReadOnly Property SelectedRow As DataRow
        Get
            If _grid.CurrentRow Is Nothing Then Return Nothing
            Dim viewRow = TryCast(_grid.CurrentRow.DataBoundItem, DataRowView)
            Return If(viewRow IsNot Nothing, viewRow.Row, Nothing)
        End Get
    End Property

    Public ReadOnly Property SelectedKey As Object
        Get
            Dim row = SelectedRow
            If row Is Nothing Then Return Nothing
            Return row(_table.KeyColumn)
        End Get
    End Property

    Public Sub New(table As TableDef, Optional actionTitle As String = Nothing, Optional actionHandler As Func(Of CrudPage, Task) = Nothing)
        _table = table
        _actionHandler = actionHandler
        Dock = DockStyle.Fill
        BackColor = Theme.Bg

        Dim card = Theme.MakeCard()
        card.Dock = DockStyle.Fill
        card.Padding = New Padding(20, 16, 20, 12)
        Controls.Add(card)

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.Transparent
        }
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        card.Controls.Add(layout)

        _addButton = Theme.MakeButton("Tambah")
        _editButton = Theme.MakeButton("Edit", False)
        _deleteButton = Theme.MakeButton("Hapus", False)
        _importButton = Theme.MakeButton("Impor CSV", False)
        _exportButton = Theme.MakeButton("Ekspor CSV", False)
        _refreshButton = Theme.MakeButton("Muat Ulang", False)
        If Not String.IsNullOrWhiteSpace(actionTitle) AndAlso actionHandler IsNot Nothing Then
            _actionButton = Theme.MakeButton(actionTitle)
            AddHandler _actionButton.Click, AddressOf ActionButtonClick
        End If

        layout.Controls.Add(BuildToolbar(), 0, 0)

        Theme.StyleGrid(_grid)
        AddHandler _grid.SelectionChanged, AddressOf GridSelectionChanged
        AddHandler _grid.CellFormatting, AddressOf GridCellFormatting
        AddHandler _grid.DataBindingComplete, AddressOf GridDataBindingComplete
        AddHandler _grid.CellDoubleClick, AddressOf GridCellDoubleClick
        layout.Controls.Add(_grid, 0, 1)

        _status.Dock = DockStyle.Fill
        _status.TextAlign = ContentAlignment.MiddleLeft
        _status.ForeColor = Theme.TextMuted
        _status.Font = Theme.FontOf(8.5)
        layout.Controls.Add(_status, 0, 2)

        _addButton.Visible = _table.CanAdd
        _editButton.Visible = _table.CanEdit
        _deleteButton.Visible = _table.CanDelete
        _importButton.Visible = _table.CanImport
        _exportButton.Visible = True

        AddHandler _addButton.Click, Sub(sender, e) AddRow()
        AddHandler _editButton.Click, Sub(sender, e) EditRow()
        AddHandler _deleteButton.Click, Sub(sender, e) DeleteRow()
        AddHandler _importButton.Click, Sub(sender, e) ImportRows()
        AddHandler _exportButton.Click, Sub(sender, e) ExportRows()
        AddHandler _refreshButton.Click, Sub(sender, e) RefreshData()
        AddHandler _search.TextChanged, Sub(sender, e) ApplyFilter()

        UpdateButtons()
    End Sub

    Private Function BuildToolbar() As Control
        Dim toolbar As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0, 0, 0, 8)
        }
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 250))
        toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        _search.Dock = DockStyle.Fill
        _search.Font = Theme.FontOf(9.5)
        _search.BorderStyle = BorderStyle.FixedSingle
        _search.PlaceholderText = "Cari data..."
        _search.Margin = New Padding(0, 4, 16, 4)
        toolbar.Controls.Add(_search, 0, 0)

        Dim actions As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        If _actionButton IsNot Nothing Then
            actions.Controls.Add(_actionButton)
        End If
        actions.Controls.Add(_addButton)
        actions.Controls.Add(_editButton)
        actions.Controls.Add(_deleteButton)
        actions.Controls.Add(_importButton)
        actions.Controls.Add(_exportButton)
        actions.Controls.Add(_refreshButton)
        toolbar.Controls.Add(actions, 1, 0)

        Return toolbar
    End Function

    Private Async Sub ActionButtonClick(sender As Object, e As EventArgs)
        If _actionHandler Is Nothing OrElse _actionButton Is Nothing Then Return
        _actionButton.Enabled = False
        Try
            Await _actionHandler(Me)
        Catch ex As Exception
            Theme.ShowError("Gagal menjalankan aksi." & vbCrLf & vbCrLf & ex.Message)
        Finally
            _actionButton.Enabled = True
        End Try
    End Sub

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        Try
            Dim previousKey = SelectedKey
            _data = Db.Query(_table.SelectSql)
            _grid.DataSource = _data
            ConfigureColumns()
            ApplyFilter()
            RestoreSelection(previousKey)
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub ConfigureColumns()
        For Each column As DataGridViewColumn In _grid.Columns
            Dim name = column.DataPropertyName
            column.HeaderText = _table.TitleOf(name)
            column.SortMode = DataGridViewColumnSortMode.Automatic
            column.MinimumWidth = 70
            column.FillWeight = If(name = "nama" OrElse name.EndsWith("nama", StringComparison.OrdinalIgnoreCase), 160, 100)

            If _table.HiddenColumns.Contains(name) Then column.Visible = False
            If name = _table.KeyColumn AndAlso _table.IdentityKey Then column.Visible = False
        Next
    End Sub

    Private Sub RestoreSelection(previousKey As Object)
        If previousKey Is Nothing OrElse _grid.Columns(_table.KeyColumn) Is Nothing Then Return
        For Each row As DataGridViewRow In _grid.Rows
            If Convert.ToString(row.Cells(_table.KeyColumn).Value) = Convert.ToString(previousKey) Then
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
    End Sub

    Private Sub ApplyFilter()
        If _data Is Nothing Then Return
        Try
            Dim keyword = _search.Text.Trim().Replace("'", "''")
            If keyword = "" Then
                _data.DefaultView.RowFilter = ""
            Else
                Dim conditions As New List(Of String)
                For Each column As DataColumn In _data.Columns
                    Dim columnName = column.ColumnName
                    If column.DataType Is GetType(String) Then
                        conditions.Add($"[{columnName}] LIKE '%{keyword}%'")
                    ElseIf column.DataType Is GetType(Boolean) Then
                        Dim key = keyword.ToLowerInvariant()
                        If key = "ya" OrElse key = "y" OrElse key = "true" OrElse key = "1" Then
                            conditions.Add($"[{columnName}] = True")
                        ElseIf key = "tidak" OrElse key = "t" OrElse key = "false" OrElse key = "0" Then
                            conditions.Add($"[{columnName}] = False")
                        End If
                        conditions.Add($"CONVERT([{columnName}], 'System.String') LIKE '%{keyword}%'")
                    Else
                        conditions.Add($"CONVERT([{columnName}], 'System.String') LIKE '%{keyword}%'")
                    End If
                Next
                _data.DefaultView.RowFilter = If(conditions.Count > 0, String.Join(" OR ", conditions), "")
            End If
        Catch
            ' Kata kunci yang belum valid cukup diabaikan sampai pengguna selesai mengetik.
        End Try
        UpdateStatus()
    End Sub

    Private Sub UpdateStatus()
        Dim shown = _grid.Rows.Count
        Dim total = If(_data Is Nothing, 0, _data.Rows.Count)
        _status.Text = If(shown = total, $"{total} data", $"Menampilkan {shown} dari {total} data")
    End Sub

    Private Sub UpdateButtons()
        Dim hasRow = SelectedRow IsNot Nothing
        _editButton.Enabled = hasRow AndAlso _table.CanEdit
        _deleteButton.Enabled = hasRow AndAlso _table.CanDelete
    End Sub

    Private Sub GridSelectionChanged(sender As Object, e As EventArgs)
        UpdateButtons()
        RaiseEvent SelectionChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub GridDataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        ApplyRiskRowColors()
        UpdateStatus()
        UpdateButtons()
    End Sub

    Private Sub ApplyRiskRowColors()
        If Not _grid.Columns.Contains("profil_risiko") Then Return
        For Each row As DataGridViewRow In _grid.Rows
            If row.IsNewRow Then Continue For
            Dim profil = Convert.ToString(row.Cells("profil_risiko").Value).Trim()
            Select Case profil
                Case "Aman"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231)
                Case "Rendah"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(224, 242, 254)
                Case "Sedang"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195)
                Case "Tinggi"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226)
                Case Else
                    row.DefaultCellStyle.BackColor = Color.Empty
            End Select
            row.DefaultCellStyle.ForeColor = Theme.TextMain
        Next
    End Sub

    Private Sub GridCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse e.Value Is DBNull.Value Then Return
        If TypeOf e.Value Is Boolean AndAlso Not TypeOf _grid.Columns(e.ColumnIndex) Is DataGridViewCheckBoxColumn Then
            e.Value = If(CBool(e.Value), "Ya", "Tidak")
            e.FormattingApplied = True
        ElseIf TypeOf e.Value Is Decimal Then
            e.Value = Convert.ToDecimal(e.Value).ToString("0.##", CultureInfo.InvariantCulture)
            e.FormattingApplied = True
        ElseIf TypeOf e.Value Is DateTime Then
            e.Value = Convert.ToDateTime(e.Value).ToString("dd MMM yyyy HH:mm", CultureInfo.InvariantCulture)
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub GridCellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso _table.CanEdit Then EditRow()
    End Sub

    Private Sub AddRow()
        If Not _table.CanAdd Then Return
        Using dialog As New EditorDialog(_table, Nothing)
            If dialog.ShowDialog(FindForm()) = DialogResult.OK Then
                RefreshData()
                RestoreSelection(_data.Rows.Cast(Of DataRow)().Select(Function(row) row(_table.KeyColumn)).LastOrDefault())
            End If
        End Using
    End Sub

    Private Sub EditRow()
        If Not _table.CanEdit Then Return
        Dim row = SelectedRow
        If row Is Nothing Then Return
        Dim key = row(_table.KeyColumn)
        Using dialog As New EditorDialog(_table, row)
            If dialog.ShowDialog(FindForm()) = DialogResult.OK Then
                RefreshData()
                RestoreSelection(key)
            End If
        End Using
    End Sub

    Private Sub DeleteRow()
        If Not _table.CanDelete Then Return
        Dim row = SelectedRow
        If row Is Nothing Then Return
        Dim label = _table.TitleOf(_table.KeyColumn) & " " & Convert.ToString(row(_table.KeyColumn))
        If MessageBox.Show($"Hapus {label}?", "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        Try
            Db.Execute($"DELETE FROM [{_table.TableName}] WHERE [{_table.KeyColumn}] = @key", New SqlParameter("@key", row(_table.KeyColumn)))
            RefreshData()
        Catch ex As SqlException When ex.Number = 547
            Theme.ShowError("Data tidak dapat dihapus karena masih digunakan oleh data lain.")
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub ExportRows()
        Using dialog As New SaveFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .FileName = _table.TableName & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Try
                Dim columns = _table.AllExportColumns()
                Dim rows As New List(Of String())
                For Each row As DataRow In _data.Rows
                    Dim values As New List(Of String)
                    For Each columnName In columns
                        values.Add(If(_data.Columns.Contains(columnName), FormatCsvValue(row(columnName)), ""))
                    Next
                    rows.Add(values.ToArray())
                Next
                CsvUtil.Write(dialog.FileName, columns, rows)
                Theme.ShowInfo($"Data berhasil diekspor ke:{vbCrLf}{dialog.FileName}")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub

    Private Function FormatCsvValue(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        If TypeOf value Is Boolean Then Return If(CBool(value), "1", "0")
        If TypeOf value Is Date Then Return Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        If TypeOf value Is Decimal Then Return Convert.ToDecimal(value).ToString("0.####", CultureInfo.InvariantCulture)
        Return Convert.ToString(value, CultureInfo.InvariantCulture)
    End Function

    Private Sub ImportRows()
        If Not _table.CanImport Then Return
        Using dialog As New OpenFileDialog With {
            .Filter = "CSV (*.csv)|*.csv",
            .Title = "Impor " & _table.Title
        }
            If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return

            Try
                Dim csv = CsvUtil.Read(dialog.FileName)
                Dim missing = _table.Fields.Where(Function(field) Not csv.Headers.Contains(field.Name.ToLowerInvariant())).
                    Select(Function(field) field.Name).ToList()

                If Not _table.IdentityKey AndAlso Not csv.Headers.Contains(_table.KeyColumn.ToLowerInvariant()) Then
                    missing.Add(_table.KeyColumn)
                End If

                If missing.Count > 0 Then
                    Theme.ShowError("Header CSV tidak lengkap. Kolom yang hilang: " & String.Join(", ", missing))
                    Return
                End If

                Dim inserted = 0
                Dim updated = 0
                Dim errors As New List(Of String)

                Using connection = Db.GetConnection()
                    Using transaction = connection.BeginTransaction()
                        Try
                            For index = 0 To csv.Rows.Count - 1
                                Dim savePoint = "row" & index
                                transaction.Save(savePoint)
                                Try
                                    If ImportRow(connection, transaction, csv.Rows(index)) Then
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

                RefreshData()

                Dim message = $"{inserted} data ditambahkan, {updated} data diperbarui."
                If errors.Count > 0 Then
                    message &= vbCrLf & vbCrLf & $"{errors.Count} baris gagal:" & vbCrLf &
                               String.Join(vbCrLf, errors.Take(10))
                    If errors.Count > 10 Then message &= vbCrLf & "..."
                End If
                Theme.ShowInfo(message, "Hasil impor")
            Catch ex As Exception
                Theme.ShowError(ex.Message)
            End Try
        End Using
    End Sub

    Private Function ImportRow(connection As SqlConnection, transaction As SqlTransaction, row As Dictionary(Of String, String)) As Boolean
        Dim values As New Dictionary(Of String, Object)

        For Each field In _table.Fields
            Dim text = CsvUtil.Value(row, field.Name)
            If field.Required AndAlso text = "" Then Throw New FormatException($"{field.Label} kosong.")
            If field.MaxLength > 0 AndAlso text.Length > field.MaxLength Then
                Throw New FormatException($"{field.Label} maksimal {field.MaxLength} karakter.")
            End If
            values(field.Name) = field.Parse(text)
        Next

        Dim keyText = CsvUtil.Value(row, _table.KeyColumn)
        Dim keyValue As Object = Nothing
        Dim exists As Boolean

        If _table.IdentityKey Then
            If keyText <> "" Then
                Dim identity As Integer
                If Not Integer.TryParse(keyText, identity) Then Throw New FormatException("Kolom ID tidak valid.")
                keyValue = identity
                exists = RowExists(connection, transaction, keyValue)
            End If
        Else
            If keyText = "" Then Throw New FormatException($"{_table.TitleOf(_table.KeyColumn)} kosong.")
            keyValue = keyText
            values(_table.KeyColumn) = keyText
            exists = RowExists(connection, transaction, keyValue)
        End If

        If exists Then
            UpdateImportedRow(connection, transaction, values, keyValue)
            Return False
        End If

        InsertImportedRow(connection, transaction, values, keyValue)
        Return True
    End Function

    Private Function RowExists(connection As SqlConnection, transaction As SqlTransaction, keyValue As Object) As Boolean
        Using command As New SqlCommand($"SELECT COUNT(*) FROM [{_table.TableName}] WHERE [{_table.KeyColumn}] = @key", connection, transaction)
            command.Parameters.AddWithValue("@key", keyValue)
            Return Convert.ToInt32(command.ExecuteScalar()) > 0
        End Using
    End Function

    Private Sub InsertImportedRow(connection As SqlConnection, transaction As SqlTransaction,
                                  values As Dictionary(Of String, Object), identityValue As Object)
        Dim columns As New List(Of String)
        Dim parameters As New List(Of String)
        Dim hasIdentity = _table.IdentityKey AndAlso identityValue IsNot Nothing

        Using command As New SqlCommand With {.Connection = connection, .Transaction = transaction}
            Dim index = 0
            If hasIdentity Then
                columns.Add($"[{_table.KeyColumn}]")
                parameters.Add("@id")
                command.Parameters.AddWithValue("@id", identityValue)
            End If

            For Each pair In values
                If pair.Value Is DBNull.Value AndAlso Not _table.FindField(pair.Key).Required Then Continue For
                Dim parameterName = "@v" & index
                columns.Add($"[{pair.Key}]")
                parameters.Add(parameterName)
                command.Parameters.AddWithValue(parameterName, If(pair.Value, DBNull.Value))
                index += 1
            Next

            command.CommandText = $"INSERT INTO [{_table.TableName}] ({String.Join(", ", columns)}) VALUES ({String.Join(", ", parameters)})"

            If hasIdentity Then
                Using identityOn As New SqlCommand($"SET IDENTITY_INSERT [{_table.TableName}] ON", connection, transaction)
                    identityOn.ExecuteNonQuery()
                End Using
            End If

            Try
                command.ExecuteNonQuery()
            Finally
                If hasIdentity Then
                    Using identityOff As New SqlCommand($"SET IDENTITY_INSERT [{_table.TableName}] OFF", connection, transaction)
                        identityOff.ExecuteNonQuery()
                    End Using
                End If
            End Try
        End Using
    End Sub

    Private Sub UpdateImportedRow(connection As SqlConnection, transaction As SqlTransaction,
                                  values As Dictionary(Of String, Object), keyValue As Object)
        Using command As New SqlCommand With {.Connection = connection, .Transaction = transaction}
            Dim assignments As New List(Of String)
            Dim index = 0

            For Each pair In values
                If _table.IdentityKey AndAlso pair.Key = _table.KeyColumn Then Continue For
                Dim parameterName = "@v" & index
                assignments.Add($"[{pair.Key}] = {parameterName}")
                command.Parameters.AddWithValue(parameterName, If(pair.Value, DBNull.Value))
                index += 1
            Next

            command.Parameters.AddWithValue("@key", keyValue)
            command.CommandText = $"UPDATE [{_table.TableName}] SET {String.Join(", ", assignments)} WHERE [{_table.KeyColumn}] = @key"
            command.ExecuteNonQuery()
        End Using
    End Sub
End Class
