Imports System.IO

Public Class DashboardPage
    Inherits PageBase

    Private ReadOnly _status As Action(Of String)
    Private ReadOnly _dataCard As DataGridCard
    Private _running As Boolean

    Public Sub New(status As Action(Of String))
        MyBase.New("Beranda", "Ringkasan data dan hasil perhitungan fuzzy.")
        _status = status

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Color.Transparent
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 148))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim stats As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = True,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }

        Try
            stats.Controls.Add(CreateStatCard("Mahasiswa", Mahasiswa.All().Count.ToString(), Theme.Primary))
            stats.Controls.Add(CreateStatCard("Program Studi", Prodi.All().Count.ToString(), Color.FromArgb(5, 150, 105)))
            stats.Controls.Add(CreateStatCard("Mata Kuliah", MataKuliah.All().Count.ToString(), Color.FromArgb(217, 119, 6)))
            stats.Controls.Add(CreateStatCard("Jenjang", Jenjang.All().Count.ToString(), Color.FromArgb(124, 58, 237)))
        Catch ex As Exception
            stats.Controls.Add(CreateStatCard("Data", "-", Theme.Danger))
        End Try

        root.Controls.Add(stats, 0, 0)

        _dataCard = New DataGridCard("Hasil Perhitungan Fuzzy")
        _dataCard.Margin = New Padding(0, 4, 0, 0)
        Theme.AddColumn(_dataCard.Grid, "Nim", "NIM", 18)
        Theme.AddColumn(_dataCard.Grid, "Nama", "Nama", 34)
        Theme.AddColumn(_dataCard.Grid, "Akademik", "Z Akademik", 14, True, "0.00")
        Theme.AddColumn(_dataCard.Grid, "Kehadiran", "Z Kehadiran", 14, True, "0.00")
        Theme.AddColumn(_dataCard.Grid, "Administrasi", "Z Administrasi", 14, True, "0.00")
        Theme.AddColumn(_dataCard.Grid, "Skor", "Skor Akhir", 13, True, "0.00")
        Theme.AddColumn(_dataCard.Grid, "Profil", "Profil", 18)
        Theme.AddColumn(_dataCard.Grid, "Dihitung", "Dihitung", 22)
        _dataCard.AddAction("Hitung", AddressOf HandleHitung)
        AddHandler _dataCard.Grid.CellFormatting, AddressOf HandleCellFormatting
        root.Controls.Add(_dataCard, 0, 1)

        ContentHost.Controls.Add(root)
        LoadResults()
    End Sub

    Private Sub LoadResults()
        Try
            Dim table = ConnectionHandler.GetTable(
                "SELECT nim AS Nim, nama AS Nama, skor_akademik AS Akademik, " &
                "skor_kehadiran AS Kehadiran, skor_administrasi AS Administrasi, " &
                "skor_akhir AS Skor, profil AS Profil, " &
                "CONVERT(VARCHAR(19), dihitung_pada, 120) AS Dihitung " &
                "FROM hasil_fuzzy ORDER BY skor_akhir DESC, nim")
            _dataCard.BindData(table)
        Catch ex As Exception
            Dim empty As New DataTable()
            empty.Columns.Add("Nim", GetType(String))
            empty.Columns.Add("Nama", GetType(String))
            empty.Columns.Add("Akademik", GetType(Decimal))
            empty.Columns.Add("Kehadiran", GetType(Decimal))
            empty.Columns.Add("Administrasi", GetType(Decimal))
            empty.Columns.Add("Skor", GetType(Decimal))
            empty.Columns.Add("Profil", GetType(String))
            empty.Columns.Add("Dihitung", GetType(String))
            _dataCard.BindData(empty)
            _status("Tabel hasil belum tersedia. Klik Hitung.")
        End Try
    End Sub

    Private Sub HandleCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= _dataCard.Grid.Rows.Count Then Return

        Dim profil = Convert.ToString(_dataCard.Grid.Rows(e.RowIndex).Cells("Profil").Value)
        Select Case profil
            Case "AMAN"
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231)
                e.CellStyle.SelectionBackColor = Color.FromArgb(187, 247, 208)
            Case "RENDAH"
                e.CellStyle.BackColor = Color.FromArgb(254, 249, 195)
                e.CellStyle.SelectionBackColor = Color.FromArgb(253, 240, 138)
            Case "SEDANG"
                e.CellStyle.BackColor = Color.FromArgb(255, 237, 213)
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 215, 170)
            Case "TINGGI"
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202)
            Case Else
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249)
                e.CellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240)
        End Select
        e.CellStyle.ForeColor = Theme.TextDark
    End Sub

    Private Sub HandleHitung(sender As Object, e As EventArgs)
        If _running Then Return
        _running = True
        _dataCard.ActionButton.Enabled = False
        Cursor = Cursors.WaitCursor
        _status("Menghitung fuzzy...")
        Application.DoEvents()

        Try
            Dim root = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\.."))
            Dim script = Path.Combine(root, "inference", "main.py")
            _status("Menghitung dan menyimpan hasil...")
            Application.DoEvents()
            PythonRunner.Run(script, "--save", root)
            _status("Memuat hasil perhitungan...")
            Application.DoEvents()
            LoadResults()
            _status("Perhitungan selesai. " & _dataCard.Grid.Rows.Count.ToString() & " mahasiswa.")
        Catch ex As Exception
            _status("Perhitungan gagal.")
            MessageBox.Show(Me, "Perhitungan fuzzy gagal:" & Environment.NewLine & ex.Message,
                            "Hitung Fuzzy", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
            _running = False
            _dataCard.ActionButton.Enabled = True
        End Try
    End Sub

    Private Function CreateStatCard(title As String, value As String, accent As Color) As RoundedPanel
        Dim card As New RoundedPanel With {
            .Size = New Size(200, 120),
            .Margin = New Padding(0, 0, 14, 14),
            .Padding = New Padding(18, 16, 18, 14)
        }

        Dim lblTitle = Theme.MakeLabel(title, 8.75, FontStyle.Bold)
        lblTitle.ForeColor = Theme.TextMuted
        lblTitle.Location = New Point(18, 15)
        card.Controls.Add(lblTitle)

        Dim lblValue = Theme.MakeLabel(value, 26, FontStyle.Bold)
        lblValue.ForeColor = accent
        lblValue.Location = New Point(16, 38)
        card.Controls.Add(lblValue)

        Dim lblHint = Theme.MakeLabel("total data", 8.5)
        lblHint.ForeColor = Theme.TextMuted
        lblHint.Location = New Point(19, 87)
        card.Controls.Add(lblHint)

        Return card
    End Function

End Class
