Imports System.IO

Public Class ImportPage
    Inherits PageBase

    Private ReadOnly _prodiList As List(Of Prodi)
    Private ReadOnly _txtMahasiswaFile As TextBox
    Private ReadOnly _cmbJurusan As ComboBox
    Private ReadOnly _cmbProdi As ComboBox
    Private ReadOnly _txtMataKuliahFile As TextBox
    Private ReadOnly _txtMappingFile As TextBox
    Private ReadOnly _txtNilaiFile As TextBox
    Private ReadOnly _cmbTahun As ComboBox
    Private ReadOnly _numSemester As NumericUpDown
    Private ReadOnly _cmbMkProdi As ComboBox

    Public Sub New()
        MyBase.New("Impor Data", "Impor mahasiswa, mata kuliah, mapping prodi, dan nilai dari CSV.")

        _prodiList = Prodi.All()
        _txtMahasiswaFile = MakeFileBox()
        _txtMataKuliahFile = MakeFileBox()
        _txtMappingFile = MakeFileBox()
        _txtNilaiFile = MakeFileBox()
        _cmbJurusan = Theme.MakeComboBox()
        _cmbProdi = Theme.MakeComboBox()
        _cmbTahun = Theme.MakeComboBox()
        _numSemester = Theme.MakeNumeric(1, 14, 1)
        _cmbMkProdi = Theme.MakeComboBox()

        Dim grid As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 2,
            .BackColor = Color.Transparent
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
        grid.RowStyles.Add(New RowStyle(SizeType.Percent, 50))

        grid.Controls.Add(BuildMahasiswaCard(), 0, 0)
        grid.Controls.Add(BuildMataKuliahCard(), 1, 0)
        grid.Controls.Add(BuildMappingCard(), 0, 1)
        grid.Controls.Add(BuildNilaiCard(), 1, 1)
        ContentHost.Controls.Add(grid)

        Try
            LoadJurusan()
            LoadTahun()
            LoadMkProdi()
        Catch ex As Exception
            Theme.ShowError(Me, ex)
        End Try
    End Sub
    Private Shared Function MakeFileBox() As TextBox
        Dim box = Theme.MakeTextBox()
        box.ReadOnly = True
        box.BackColor = Color.FromArgb(248, 250, 252)
        Return box
    End Function

    Private Function NewCard(title As String, subtitle As String) As FormCard
        Return New FormCard(title, subtitle) With {
            .Margin = New Padding(0, 0, 12, 12)
        }
    End Function

    Private Function BuildMahasiswaCard() As FormCard
        Dim card = NewCard("Impor Mahasiswa", "CSV: nim,nama. Pilih jurusan dan prodi tujuan.")
        card.AddField("File CSV", _txtMahasiswaFile)
        card.AddField("Jurusan", _cmbJurusan)
        card.AddField("Program Studi", _cmbProdi)

        AddHandler _cmbJurusan.SelectedIndexChanged, AddressOf HandleJurusanChanged
        AddFileAction(card, _txtMahasiswaFile)
        AddImportAction(card, AddressOf HandleImportMahasiswa)
        Return card
    End Function

    Private Function BuildMataKuliahCard() As FormCard
        Dim card = NewCard("Impor Mata Kuliah", "CSV: kode,nama. Semester, kategori, dan SKS opsional.")
        card.AddField("File CSV", _txtMataKuliahFile)
        AddFileAction(card, _txtMataKuliahFile)
        AddImportAction(card, AddressOf HandleImportMataKuliah)
        Return card
    End Function

    Private Function BuildMappingCard() As FormCard
        Dim card = NewCard("Mapping Mata Kuliah", "CSV: kode_mk,prodi.")
        card.AddField("File CSV", _txtMappingFile)
        AddFileAction(card, _txtMappingFile)
        AddImportAction(card, AddressOf HandleImportMapping)
        Return card
    End Function

    Private Function BuildNilaiCard() As FormCard
        Dim card = NewCard("Impor Nilai", "CSV: nim,na,alfa,izin,sakit,telat.")
        card.AddField("File CSV", _txtNilaiFile)
        card.AddField("Tahun Akademik", _cmbTahun)
        card.AddField("Semester", _numSemester)
        card.AddField("Mata Kuliah Prodi", _cmbMkProdi)
        AddFileAction(card, _txtNilaiFile)
        AddImportAction(card, AddressOf HandleImportNilai)
        Return card
    End Function

    Private Sub AddFileAction(card As FormCard, target As TextBox)
        Dim button = Theme.SecondaryButton("Pilih File")
        card.Actions.Controls.Add(button)
        AddHandler button.Click, Sub(sender, e) ChooseFile(target)
    End Sub

    Private Sub AddImportAction(card As FormCard, handler As EventHandler)
        Dim button = Theme.PrimaryButton("Impor")
        card.Actions.Controls.Add(button)
        AddHandler button.Click, handler
    End Sub

    Private Sub ChooseFile(target As TextBox)
        Using dialog As New OpenFileDialog()
            dialog.Filter = "CSV (*.csv)|*.csv|Semua file (*.*)|*.*"
            dialog.CheckFileExists = True
            dialog.InitialDirectory = IO.Path.GetFullPath(
                IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\..\inference"))
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                target.Text = dialog.FileName
            End If
        End Using
    End Sub

    Private Sub LoadJurusan()
        _cmbJurusan.Items.Clear()
        For Each item In Jurusan.All()
            _cmbJurusan.Items.Add(New ComboItem(item.Id, item.Nama))
        Next
        If _cmbJurusan.Items.Count > 0 Then _cmbJurusan.SelectedIndex = 0
    End Sub

    Private Sub LoadProdi()
        Dim idJurusan = Theme.SelectedComboId(_cmbJurusan)
        _cmbProdi.Items.Clear()
        If Not idJurusan.HasValue Then Return

        For Each item In _prodiList.Where(Function(x) x.IdJurusan = idJurusan.Value)
            _cmbProdi.Items.Add(New ComboItem(item.Id, item.Nama))
        Next
        If _cmbProdi.Items.Count > 0 Then _cmbProdi.SelectedIndex = 0
    End Sub

    Private Sub HandleJurusanChanged(sender As Object, e As EventArgs)
        LoadProdi()
    End Sub

    Private Sub LoadTahun()
        _cmbTahun.Items.Clear()
        For Each item In TahunAkademik.All()
            _cmbTahun.Items.Add(New ComboItem(
                item.Id, item.TahunMulai.ToString() & "/" & item.TahunSelesai.ToString() &
                " " & item.Semester))
        Next
        If _cmbTahun.Items.Count > 0 Then _cmbTahun.SelectedIndex = 0
    End Sub

    Private Sub LoadMkProdi()
        Dim mkById = MataKuliah.All().ToDictionary(Function(x) x.Id)
        Dim prodiById = _prodiList.ToDictionary(Function(x) x.Id, Function(x) x.Nama)

        _cmbMkProdi.Items.Clear()
        For Each item In MkProdi.All()
            Dim mk As MataKuliah = Nothing
            If mkById.TryGetValue(item.IdMk, mk) Then
                Dim namaProdi = ""
                If prodiById.ContainsKey(item.IdProdi) Then namaProdi = prodiById(item.IdProdi)
                _cmbMkProdi.Items.Add(New ComboItem(item.Id,
                    mk.Kode & " - " & mk.Nama & " (" & namaProdi & ")"))
            End If
        Next
        If _cmbMkProdi.Items.Count > 0 Then _cmbMkProdi.SelectedIndex = 0
    End Sub

    Private Sub HandleImportMahasiswa(sender As Object, e As EventArgs)
        Dim idProdi = Theme.SelectedComboId(_cmbProdi)
        If Not File.Exists(_txtMahasiswaFile.Text) OrElse Not idProdi.HasValue Then
            ShowWarning("Pilih file CSV dan program studi terlebih dahulu.")
            Return
        End If

        Try
            ShowResult("Impor Mahasiswa", CsvImport.ImportMahasiswa(_txtMahasiswaFile.Text, idProdi.Value))
        Catch ex As Exception
            Theme.ShowError(Me, ex)
        End Try
    End Sub

    Private Sub HandleImportMataKuliah(sender As Object, e As EventArgs)
        If Not File.Exists(_txtMataKuliahFile.Text) Then
            ShowWarning("Pilih file CSV terlebih dahulu.")
            Return
        End If

        Try
            ShowResult("Impor Mata Kuliah", CsvImport.ImportMataKuliah(_txtMataKuliahFile.Text))
        Catch ex As Exception
            Theme.ShowError(Me, ex)
        End Try
    End Sub

    Private Sub HandleImportMapping(sender As Object, e As EventArgs)
        If Not File.Exists(_txtMappingFile.Text) Then
            ShowWarning("Pilih file CSV terlebih dahulu.")
            Return
        End If

        Try
            ShowResult("Impor Mapping", CsvImport.ImportMapping(_txtMappingFile.Text))
        Catch ex As Exception
            Theme.ShowError(Me, ex)
        End Try
    End Sub

    Private Sub HandleImportNilai(sender As Object, e As EventArgs)
        Dim idTahun = Theme.SelectedComboId(_cmbTahun)
        Dim idMkProdi = Theme.SelectedComboId(_cmbMkProdi)
        If Not File.Exists(_txtNilaiFile.Text) OrElse Not idTahun.HasValue OrElse
           Not idMkProdi.HasValue Then
            ShowWarning("Pilih file CSV, tahun akademik, dan mata kuliah prodi terlebih dahulu.")
            Return
        End If

        Try
            ShowResult("Impor Nilai", CsvImport.ImportNilai(
                _txtNilaiFile.Text, idMkProdi.Value, idTahun.Value,
                Convert.ToInt32(_numSemester.Value)))
        Catch ex As Exception
            Theme.ShowError(Me, ex)
        End Try
    End Sub

    Private Sub ShowWarning(message As String)
        MessageBox.Show(Me, message, "Impor Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub ShowResult(title As String, result As ImportResult)
        MessageBox.Show(Me, result.Summary(), title,
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
