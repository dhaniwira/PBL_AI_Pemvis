Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms

Public Class RiskChartItem
    Public Property Label As String
    Public Property Count As Integer
    Public Property BarColor As Color
End Class

''' <summary>Grafik batang ringan untuk distribusi profil risiko.</summary>
Public Class RiskChart
    Inherits Control

    Public Property Items As New List(Of RiskChartItem)()

    Public Sub New()
        DoubleBuffered = True
        BackColor = Theme.Card
        Dock = DockStyle.Fill
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim maxValue = Math.Max(1, If(Items.Count = 0, 0, Items.Max(Function(item) item.Count)))
        Dim labelFont = Theme.FontOf(9)
        Dim valueFont = Theme.FontOf(9, True)

        Dim y = 4
        For Each item In Items
            Using labelBrush As New SolidBrush(Theme.TextMain)
                e.Graphics.DrawString(item.Label, labelFont, labelBrush, 0, y)
            End Using
            Using valueBrush As New SolidBrush(Theme.TextMuted)
                Dim text = item.Count.ToString(CultureInfo.InvariantCulture)
                Dim size = e.Graphics.MeasureString(text, valueFont)
                e.Graphics.DrawString(text, valueFont, valueBrush, Width - size.Width, y)
            End Using

            Dim trackRectangle As New Rectangle(0, y + 24, Math.Max(0, Width - 1), 8)
            Using trackPath = Theme.RoundedPath(trackRectangle, 4)
                Using trackBrush As New SolidBrush(Theme.Track)
                    e.Graphics.FillPath(trackBrush, trackPath)
                End Using
            End Using

            If item.Count > 0 Then
                Dim barWidth = CInt(Math.Max(4, (Width - 1) * (item.Count / maxValue)))
                Dim barRectangle As New Rectangle(0, y + 24, barWidth, 8)
                Using barPath = Theme.RoundedPath(barRectangle, 4)
                    Using barBrush As New SolidBrush(item.BarColor)
                        e.Graphics.FillPath(barBrush, barPath)
                    End Using
                End Using
            End If

            y += 42
        Next

        labelFont.Dispose()
        valueFont.Dispose()
    End Sub
End Class

Public Class DashboardPage
    Inherits UserControl
    Implements IRefreshable

    Private ReadOnly _statMahasiswa As Label
    Private ReadOnly _statJurusan As Label
    Private ReadOnly _statProdi As Label
    Private ReadOnly _statMk As Label
    Private ReadOnly _chart As New RiskChart()
    Private ReadOnly _sumNilai As Label
    Private ReadOnly _sumRata As Label
    Private ReadOnly _sumAlfa As Label
    Private ReadOnly _sumRisiko As Label
    Private ReadOnly _sumAnalisis As Label
    Private ReadOnly _grid As New DataGridView()

    Public Sub New()
        Dock = DockStyle.Fill
        BackColor = Theme.Bg

        _statMahasiswa = Theme.MakeLabel("0", 22, True)
        _statJurusan = Theme.MakeLabel("0", 22, True)
        _statProdi = Theme.MakeLabel("0", 22, True)
        _statMk = Theme.MakeLabel("0", 22, True)
        _sumNilai = Theme.MakeLabel("0", 11, True)
        _sumRata = Theme.MakeLabel("0", 11, True)
        _sumAlfa = Theme.MakeLabel("0", 11, True)
        _sumRisiko = Theme.MakeLabel("0", 11, True)
        _sumAnalisis = Theme.MakeLabel("0", 11, True)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Color.Transparent
        }
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 112))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 220))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 16))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Controls.Add(root)

        root.Controls.Add(BuildStats(), 0, 0)
        root.Controls.Add(BuildMiddle(), 0, 2)
        root.Controls.Add(BuildRecent(), 0, 4)

        AddHandler _grid.CellFormatting, AddressOf FormatRecentCell
    End Sub

    Private Function BuildStats() As Control
        Dim stats As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Color.Transparent
        }
        For index = 0 To 3
            stats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        Next

        stats.Controls.Add(CreateStatCard("Mahasiswa", _statMahasiswa, "mahasiswa terdaftar", Theme.Accent, 0), 0, 0)
        stats.Controls.Add(CreateStatCard("Jurusan", _statJurusan, "jurusan aktif", Theme.Success, 1), 1, 0)
        stats.Controls.Add(CreateStatCard("Prodi", _statProdi, "program studi", Theme.Warning, 2), 2, 0)
        stats.Controls.Add(CreateStatCard("Mata Kuliah", _statMk, "mata kuliah", Color.FromArgb(14, 165, 233), 3), 3, 0)
        Return stats
    End Function

    Private Function CreateStatCard(title As String, valueLabel As Label, caption As String, accent As Color, index As Integer) As Control
        Dim card = Theme.MakeCard()
        card.Dock = DockStyle.Fill
        card.Padding = New Padding(0)
        card.Margin = New Padding(0, 0, If(index = 3, 0, 16), 0)

        Dim bar As New Panel With {
            .BackColor = accent,
            .Dock = DockStyle.Left,
            .Width = 4
        }
        card.Controls.Add(bar)

        Dim titleLabel = Theme.MakeLabel(title, 8.5, True, Theme.TextMuted)
        titleLabel.Location = New Point(18, 14)
        card.Controls.Add(titleLabel)

        valueLabel.Location = New Point(18, 34)
        card.Controls.Add(valueLabel)

        Dim captionLabel = Theme.MakeLabel(caption, 8, False, Theme.TextMuted)
        captionLabel.Location = New Point(18, 80)
        card.Controls.Add(captionLabel)

        Return card
    End Function

    Private Function BuildMiddle() As Control
        Dim middle As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent
        }
        middle.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55))
        middle.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45))

        Dim riskCard = Theme.MakeCard()
        riskCard.Dock = DockStyle.Fill
        riskCard.Margin = New Padding(0, 0, 8, 0)
        riskCard.Padding = New Padding(20, 14, 20, 12)

        Dim riskLayout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Color.Transparent
        }
        riskLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32))
        riskLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        riskCard.Controls.Add(riskLayout)

        Dim riskTitle = Theme.MakeLabel("Distribusi Profil Risiko", 10.5, True)
        riskLayout.Controls.Add(riskTitle, 0, 0)
        riskLayout.Controls.Add(_chart, 0, 1)
        middle.Controls.Add(riskCard, 0, 0)

        Dim summaryCard = Theme.MakeCard()
        summaryCard.Dock = DockStyle.Fill
        summaryCard.Margin = New Padding(8, 0, 0, 0)
        summaryCard.Padding = New Padding(20, 14, 20, 12)

        Dim summaryLayout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 6,
            .BackColor = Color.Transparent
        }
        summaryLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62))
        summaryLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38))
        summaryLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        For index = 1 To 5
            summaryLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 20))
        Next
        summaryCard.Controls.Add(summaryLayout)

        Dim summaryTitle = Theme.MakeLabel("Ringkasan Nilai", 10.5, True)
        summaryLayout.Controls.Add(summaryTitle, 0, 0)
        summaryLayout.SetColumnSpan(summaryTitle, 2)

        AddSummaryRow(summaryLayout, 1, "Nilai tercatat", _sumNilai)
        AddSummaryRow(summaryLayout, 2, "Rata-rata NA", _sumRata)
        AddSummaryRow(summaryLayout, 3, "Total alfa", _sumAlfa)
        AddSummaryRow(summaryLayout, 4, "Risiko tinggi", _sumRisiko)
        AddSummaryRow(summaryLayout, 5, "Hasil analisis", _sumAnalisis)
        middle.Controls.Add(summaryCard, 1, 0)

        Return middle
    End Function

    Private Sub AddSummaryRow(layout As TableLayoutPanel, rowIndex As Integer, label As String, valueLabel As Label)
        Dim nameLabel = Theme.MakeLabel(label, 9, False, Theme.TextMuted)
        nameLabel.Dock = DockStyle.Fill
        nameLabel.TextAlign = ContentAlignment.MiddleLeft
        valueLabel.Dock = DockStyle.Fill
        valueLabel.TextAlign = ContentAlignment.MiddleRight
        layout.Controls.Add(nameLabel, 0, rowIndex)
        layout.Controls.Add(valueLabel, 1, rowIndex)
    End Sub

    Private Function BuildRecent() As Control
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
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 22))
        card.Controls.Add(layout)

        Dim header As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}
        Dim title = Theme.MakeLabel("Nilai Terbaru", 10.5, True)
        title.Location = New Point(0, 4)
        header.Controls.Add(title)
        layout.Controls.Add(header, 0, 0)

        Theme.StyleGrid(_grid)
        layout.Controls.Add(_grid, 0, 1)

        Dim status = Theme.MakeLabel("8 data terakhir", 8.5, False, Theme.TextMuted)
        status.Dock = DockStyle.Fill
        status.TextAlign = ContentAlignment.MiddleLeft
        layout.Controls.Add(status, 0, 2)

        Return card
    End Function

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        Try
            Dim counts = Db.Query(
                "SELECT " &
                "(SELECT COUNT(*) FROM Mahasiswa) AS mahasiswa, " &
                "(SELECT COUNT(*) FROM Jurusan) AS jurusan, " &
                "(SELECT COUNT(*) FROM Prodi) AS prodi, " &
                "(SELECT COUNT(*) FROM Mata_Kuliah) AS mk, " &
                "(SELECT COUNT(*) FROM Nilai_Mata_Kuliah) AS nilai, " &
                "(SELECT COUNT(*) FROM Hasil_Analisis_Risiko) AS analisis, " &
                "(SELECT COUNT(*) FROM Hasil_Analisis_Risiko WHERE profil_risiko = 'Tinggi') AS risiko_tinggi, " &
                "(SELECT ISNULL(SUM(jumlah_alfa_pertemuan), 0) FROM Nilai_Mata_Kuliah) AS total_alfa, " &
                "(SELECT ISNULL(AVG(CAST(nilai_akhir AS DECIMAL(5,2))), 0) FROM Nilai_Mata_Kuliah) AS rata_na")

            If counts.Rows.Count > 0 Then
                Dim row = counts.Rows(0)
                _statMahasiswa.Text = Convert.ToString(row("mahasiswa"))
                _statJurusan.Text = Convert.ToString(row("jurusan"))
                _statProdi.Text = Convert.ToString(row("prodi"))
                _statMk.Text = Convert.ToString(row("mk"))
                _sumNilai.Text = Convert.ToString(row("nilai"))
                _sumRata.Text = Convert.ToDecimal(row("rata_na")).ToString("0.00", CultureInfo.InvariantCulture)
                _sumAlfa.Text = Convert.ToString(row("total_alfa"))
                _sumRisiko.Text = Convert.ToString(row("risiko_tinggi"))
                _sumAnalisis.Text = Convert.ToString(row("analisis"))
            End If

            LoadRiskChart()
            LoadRecent()
        Catch ex As Exception
            Theme.ShowError(ex.Message)
        End Try
    End Sub

    Private Sub LoadRiskChart()
        Dim profiles = New Dictionary(Of String, Integer) From {
            {"Aman", 0}, {"Rendah", 0}, {"Sedang", 0}, {"Tinggi", 0}
        }

        Dim data = Db.Query("SELECT profil_risiko, COUNT(*) AS jumlah FROM Hasil_Analisis_Risiko GROUP BY profil_risiko")
        For Each row As DataRow In data.Rows
            Dim profile = Convert.ToString(row("profil_risiko"))
            If profiles.ContainsKey(profile) Then profiles(profile) = Convert.ToInt32(row("jumlah"))
        Next

        _chart.Items = New List(Of RiskChartItem) From {
            New RiskChartItem With {.Label = "Aman", .Count = profiles("Aman"), .BarColor = Theme.Success},
            New RiskChartItem With {.Label = "Rendah", .Count = profiles("Rendah"), .BarColor = Color.FromArgb(14, 165, 233)},
            New RiskChartItem With {.Label = "Sedang", .Count = profiles("Sedang"), .BarColor = Theme.Warning},
            New RiskChartItem With {.Label = "Tinggi", .Count = profiles("Tinggi"), .BarColor = Theme.Danger}
        }
        _chart.Invalidate()
    End Sub

    Private Sub LoadRecent()
        Dim data = Db.Query(
            "SELECT TOP 8 m.nim, m.nama, mk.nama_mk, r.tahun_akademik, n.nilai_akhir, n.huruf_mutu " &
            "FROM Nilai_Mata_Kuliah n " &
            "JOIN Riwayat_Semester r ON r.id_riwayat = n.id_riwayat " &
            "JOIN Mahasiswa m ON m.nim = r.nim " &
            "JOIN Mata_Kuliah mk ON mk.kode_mk = n.kode_mk " &
            "ORDER BY n.id_nilai DESC")

        _grid.DataSource = data
        Dim titles As New Dictionary(Of String, String) From {
            {"nim", "NIM"},
            {"nama", "Nama"},
            {"nama_mk", "Mata Kuliah"},
            {"tahun_akademik", "Tahun"},
            {"nilai_akhir", "NA"},
            {"huruf_mutu", "Huruf"}
        }
        For Each column As DataGridViewColumn In _grid.Columns
            column.HeaderText = If(titles.ContainsKey(column.DataPropertyName), titles(column.DataPropertyName), column.DataPropertyName)
            column.FillWeight = If(column.DataPropertyName = "nama" OrElse column.DataPropertyName = "nama_mk", 180, 90)
            column.MinimumWidth = 70
        Next
    End Sub

    Private Sub FormatRecentCell(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.Value Is Nothing OrElse e.Value Is DBNull.Value Then Return
        If TypeOf e.Value Is Decimal Then
            e.Value = Convert.ToDecimal(e.Value).ToString("0.##", CultureInfo.InvariantCulture)
            e.FormattingApplied = True
        End If
    End Sub
End Class
