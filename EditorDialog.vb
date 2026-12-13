Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

''' <summary>Dialog tambah/edit yang dibangun otomatis dari definisi tabel.</summary>
Public Class EditorDialog
    Inherits Form

    Private ReadOnly _table As TableDef
    Private ReadOnly _original As DataRow
    Private ReadOnly _extra As Dictionary(Of String, Object)
    Private ReadOnly _inputs As New Dictionary(Of String, Control)

    Public Sub New(table As TableDef, original As DataRow, Optional extraValues As Dictionary(Of String, Object) = Nothing)
        _table = table
        _original = original
        _extra = If(extraValues, New Dictionary(Of String, Object)())

        Text = If(_original Is Nothing, "Tambah ", "Edit ") & table.Title
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        BackColor = Theme.Bg
        Font = Theme.FontOf(9)
        ClientSize = New Size(520, Math.Min(700, 190 + table.Fields.Count * 76))

        BuildUi()
    End Sub

    Private Sub BuildUi()
        Dim footer As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 64,
            .BackColor = Theme.Card
        }
        AddHandler footer.Paint,
            Sub(sender, e)
                Using pen As New Pen(Theme.Border)
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0)
                End Using
            End Sub

        Dim actions As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .Padding = New Padding(20, 14, 20, 12),
            .BackColor = Theme.Card
        }
        Dim saveButton = Theme.MakeButton("Simpan", True)
        saveButton.Width = 96
        Dim cancelButton = Theme.MakeButton("Batal", False)
        cancelButton.Width = 88
        AddHandler saveButton.Click, Sub(sender, e) SaveData()
        AddHandler cancelButton.Click, Sub(sender, e) DialogResult = DialogResult.Cancel
        actions.Controls.Add(saveButton)
        actions.Controls.Add(cancelButton)
        footer.Controls.Add(actions)

        Dim scrollPanel As New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .Padding = New Padding(24, 20, 24, 8),
            .BackColor = Theme.Bg
        }

        Dim content As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .ColumnCount = 1,
            .BackColor = Color.Transparent
        }

        Dim hint = Theme.MakeLabel("Kolom dengan tanda * wajib diisi.", 8.5, False, Theme.TextMuted)
        hint.Margin = New Padding(0, 0, 0, 16)
        content.Controls.Add(hint)

        For Each field In _table.Fields
            content.Controls.Add(BuildField(field))
        Next

        scrollPanel.Controls.Add(content)
        Controls.Add(scrollPanel)
        Controls.Add(footer)
        AcceptButton = saveButton
        CancelButton = cancelButton
    End Sub

    Private Function BuildField(field As FieldDef) As Control
        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .ColumnCount = 1,
            .Margin = New Padding(0, 0, 0, 12),
            .BackColor = Color.Transparent
        }

        Dim labelText = field.Label & If(field.Required, " *", "")
        Dim label = Theme.MakeLabel(labelText, 8.5, True, Theme.TextMuted)
        label.Margin = New Padding(0, 0, 0, 5)
        row.Controls.Add(label)

        Dim input As Control

        Select Case field.Kind
            Case FieldKind.Choice
                Dim combo As New ComboBox With {
                    .DropDownStyle = ComboBoxStyle.DropDownList,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = Theme.FontOf(9.5),
                    .Dock = DockStyle.Top,
                    .Height = 32
                }
                LoadChoices(field, combo)
                input = combo

            Case FieldKind.BooleanValue
                Dim check As New CheckBox With {
                    .Text = "Ya",
                    .Font = Theme.FontOf(9.5),
                    .AutoSize = True,
                    .ForeColor = Theme.TextMain,
                    .Margin = New Padding(0, 4, 0, 4)
                }
                input = check

            Case Else
                Dim textBox As New TextBox With {
                    .BorderStyle = BorderStyle.FixedSingle,
                    .Font = Theme.FontOf(9.5),
                    .Dock = DockStyle.Top,
                    .Height = 32
                }
                If field.MaxLength > 0 Then textBox.MaxLength = field.MaxLength
                input = textBox
        End Select

        input.Margin = New Padding(0)
        row.Controls.Add(input)
        _inputs(field.Name) = input

        SetInitialValue(field, input)
        Return row
    End Function

    Private Sub LoadChoices(field As FieldDef, combo As ComboBox)
        combo.Items.Clear()

        If Not String.IsNullOrWhiteSpace(field.ChoicesSql) Then
            Dim choices = Db.Query(field.ChoicesSql)
            For Each row As DataRow In choices.Rows
                Dim value As Object = row(0)
                If field.ChoiceNumeric Then value = Convert.ToInt32(value)
                combo.Items.Add(New ChoiceItem(value, Convert.ToString(row(1))))
            Next
        Else
            For Each item In field.Choices
                combo.Items.Add(item)
            Next
        End If
    End Sub

    Private Sub SetInitialValue(field As FieldDef, input As Control)
        Dim value As Object = Nothing
        If _original IsNot Nothing AndAlso _original.Table.Columns.Contains(field.Name) Then
            value = _original(field.Name)
        ElseIf field.DefaultValue IsNot Nothing Then
            value = field.DefaultValue
        End If

        If TypeOf input Is ComboBox Then
            Dim combo = DirectCast(input, ComboBox)
            If value IsNot Nothing AndAlso value IsNot DBNull.Value Then
                For index = 0 To combo.Items.Count - 1
                    Dim item = DirectCast(combo.Items(index), ChoiceItem)
                    If Convert.ToString(item.Value) = Convert.ToString(value) Then
                        combo.SelectedIndex = index
                        Exit For
                    End If
                Next
            End If
        ElseIf TypeOf input Is CheckBox Then
            DirectCast(input, CheckBox).Checked = value IsNot Nothing AndAlso value IsNot DBNull.Value AndAlso Convert.ToBoolean(value)
        Else
            DirectCast(input, TextBox).Text = field.FormatValue(value)
        End If
    End Sub

    Private Sub SaveData()
        Try
            Dim values As New Dictionary(Of String, Object)

            For Each field In _table.Fields
                Dim input = _inputs(field.Name)
                Dim value As Object

                If TypeOf input Is ComboBox Then
                    Dim combo = DirectCast(input, ComboBox)
                    If combo.SelectedItem Is Nothing Then
                        If field.Required Then Throw New FormatException($"{field.Label} wajib dipilih.")
                        value = DBNull.Value
                    Else
                        value = DirectCast(combo.SelectedItem, ChoiceItem).Value
                    End If
                ElseIf TypeOf input Is CheckBox Then
                    value = DirectCast(input, CheckBox).Checked
                Else
                    Dim text = input.Text.Trim()
                    If field.Required AndAlso text = "" Then Throw New FormatException($"{field.Label} wajib diisi.")
                    If field.MaxLength > 0 AndAlso text.Length > field.MaxLength Then
                        Throw New FormatException($"{field.Label} maksimal {field.MaxLength} karakter.")
                    End If
                    value = field.Parse(text)
                End If

                values(field.Name) = value
            Next

            SaveToDatabase(values)
            DialogResult = DialogResult.OK
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub SaveToDatabase(values As Dictionary(Of String, Object))
        Using connection = Db.GetConnection()
            Using transaction = connection.BeginTransaction()
                Try
                    If _original Is Nothing Then
                        InsertRow(connection, transaction, values)
                    Else
                        UpdateRow(connection, transaction, values)
                    End If
                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Sub InsertRow(connection As SqlConnection, transaction As SqlTransaction, values As Dictionary(Of String, Object))
        Dim columns As New List(Of String)
        Dim parameterNames As New List(Of String)
        Using command As New SqlCommand With {.Connection = connection, .Transaction = transaction}
            Dim index = 0

            For Each pair In values
                If pair.Value Is DBNull.Value AndAlso Not _table.FindField(pair.Key).Required Then Continue For
                Dim parameterName = "@v" & index
                columns.Add("[" & pair.Key & "]")
                parameterNames.Add(parameterName)
                command.Parameters.AddWithValue(parameterName, If(pair.Value, DBNull.Value))
                index += 1
            Next

            For Each pair In _extra
                Dim parameterName = "@e" & index
                columns.Add("[" & pair.Key & "]")
                parameterNames.Add(parameterName)
                command.Parameters.AddWithValue(parameterName, If(pair.Value, DBNull.Value))
                index += 1
            Next

            command.CommandText = $"INSERT INTO [{_table.TableName}] ({String.Join(", ", columns)}) VALUES ({String.Join(", ", parameterNames)})"
            command.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub UpdateRow(connection As SqlConnection, transaction As SqlTransaction, values As Dictionary(Of String, Object))
        Using command As New SqlCommand With {.Connection = connection, .Transaction = transaction}
            Dim assignments As New List(Of String)
            Dim index = 0

            For Each pair In values
                Dim parameterName = "@v" & index
                assignments.Add($"[{pair.Key}] = {parameterName}")
                command.Parameters.AddWithValue(parameterName, If(pair.Value, DBNull.Value))
                index += 1
            Next

            command.Parameters.AddWithValue("@key", _original(_table.KeyColumn))
            command.CommandText = $"UPDATE [{_table.TableName}] SET {String.Join(", ", assignments)} WHERE [{_table.KeyColumn}] = @key"
            command.ExecuteNonQuery()
        End Using
    End Sub
End Class
