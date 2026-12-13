Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports CliWrap
Imports CliWrap.Buffered

Public Class Form1
    Private Class NavItem
        Public Property Key As String
        Public Property Title As String
        Public Property Subtitle As String
        Public Property Factory As Func(Of UserControl)
    End Class

    Private ReadOnly _navItems As New Dictionary(Of String, NavItem)()
    Private ReadOnly _navButtons As New Dictionary(Of String, Button)()
    Private ReadOnly _pages As New Dictionary(Of String, UserControl)()
    Private ReadOnly _navFlow As New FlowLayoutPanel()
    Private ReadOnly _pageTitle As New Label()
    Private ReadOnly _pageSubtitle As New Label()
    Private ReadOnly _connectionLabel As New Label()
    Private ReadOnly _statusStrip As New StatusStrip()
    Private ReadOnly _statusLabel As New ToolStripStatusLabel("Siap")
    Private _contentHost As Panel
    Private _activeKey As String

    Public Sub New()
        InitializeComponent()

        Text = "Fuzzy Sugeno PNJ — Dashboard Akademik"
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(1280, 800)
        MinimumSize = New Size(1120, 720)
        BackColor = Theme.Bg
        Font = Theme.FontOf(9)
        DoubleBuffered = True

        BuildUi()
        AddHandler Shown, AddressOf FormShown
    End Sub

    Private Async Sub FormShown(sender As Object, e As EventArgs)
        Try
            _connectionLabel.Text = "●  Menghubungkan..."
            _connectionLabel.ForeColor = Theme.Warning
            SetStatus("Menyiapkan database (main.py --init --migration)...")

            Dim result = Await Cli.Wrap("python").
                WithArguments({"main.py", "--init", "--migration"}).
                WithWorkingDirectory(Application.StartupPath).
                WithValidation(CommandResultValidation.None).
                ExecuteBufferedAsync()

            If result.ExitCode <> 0 Then
                Dim detail = If(String.IsNullOrWhiteSpace(result.StandardError), result.StandardOutput, result.StandardError)
                Throw New Exception($"Inisialisasi database gagal (exit code {result.ExitCode}).{vbCrLf}{detail}")
            End If

            _connectionLabel.Text = "●  LocalDB"
            _connectionLabel.ForeColor = Theme.Success
            SetStatus("Siap")
            Navigate("dashboard")
        Catch ex As Exception
            _connectionLabel.Text = "●  Gagal terhubung"
            _connectionLabel.ForeColor = Theme.Danger
            SetStatus("Gagal menyiapkan database.")
            Theme.ShowError("Gagal menyiapkan database." & vbCrLf & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub BuildUi()
        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Theme.Bg
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 240))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        _statusStrip.Dock = DockStyle.Bottom
        _statusStrip.SizingGrip = False
        _statusStrip.BackColor = Color.White
        _statusLabel.ForeColor = Theme.TextMuted
        _statusLabel.Font = Theme.FontOf(8.5)
        _statusStrip.Items.Add(_statusLabel)

        Controls.Add(root)
        Controls.Add(_statusStrip)

        Dim sidebar As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Sidebar,
            .Padding = New Padding(18, 22, 18, 18),
            .Margin = New Padding(0)
        }
        root.Controls.Add(sidebar, 0, 0)

        Dim sidebarLayout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.Transparent
        }
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        sidebar.Controls.Add(sidebarLayout)

        sidebarLayout.Controls.Add(BuildLogo(), 0, 0)

        _navFlow.Dock = DockStyle.Fill
        _navFlow.FlowDirection = FlowDirection.TopDown
        _navFlow.WrapContents = False
        _navFlow.AutoScroll = True
        _navFlow.BackColor = Color.Transparent
        _navFlow.Margin = New Padding(0)
        sidebarLayout.Controls.Add(_navFlow, 0, 1)

        BuildMenu()

        Dim version = Theme.MakeLabel("Fuzzy Sugeno  •  v1.0", 7.5, False, Color.FromArgb(100, 116, 139))
        version.Dock = DockStyle.Fill
        version.TextAlign = ContentAlignment.BottomLeft
        sidebarLayout.Controls.Add(version, 0, 2)

        Dim main As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Bg,
            .Padding = New Padding(28, 18, 28, 24),
            .Margin = New Padding(0)
        }
        root.Controls.Add(main, 1, 0)

        Dim mainLayout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Color.Transparent
        }
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 74))
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        main.Controls.Add(mainLayout)

        Dim header As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.Transparent
        }
        mainLayout.Controls.Add(header, 0, 0)

        _pageTitle.Text = "Dashboard"
        _pageTitle.AutoSize = True
        _pageTitle.Font = Theme.FontOf(16, True)
        _pageTitle.ForeColor = Theme.TextMain
        _pageTitle.Location = New Point(0, 2)
        header.Controls.Add(_pageTitle)

        _pageSubtitle.Text = "Ringkasan data akademik dan risiko mahasiswa"
        _pageSubtitle.AutoSize = True
        _pageSubtitle.Font = Theme.FontOf(9)
        _pageSubtitle.ForeColor = Theme.TextMuted
        _pageSubtitle.Location = New Point(1, 38)
        header.Controls.Add(_pageSubtitle)

        Dim connectionPanel As New Panel With {
            .Dock = DockStyle.Right,
            .Width = 150,
            .BackColor = Color.Transparent
        }
        _connectionLabel.Dock = DockStyle.Fill
        _connectionLabel.Text = "●  Menunggu"
        _connectionLabel.TextAlign = ContentAlignment.MiddleRight
        _connectionLabel.Font = Theme.FontOf(8.5, True)
        _connectionLabel.ForeColor = Theme.TextMuted
        connectionPanel.Controls.Add(_connectionLabel)
        header.Controls.Add(connectionPanel)

        _contentHost = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Bg
        }
        mainLayout.Controls.Add(_contentHost, 0, 1)

        Dim loading = Theme.MakeLabel("Menyiapkan dashboard...", 9, False, Theme.TextMuted)
        loading.Location = New Point(4, 8)
        _contentHost.Controls.Add(loading)
    End Sub

    Private Function BuildLogo() As Control
        Dim panel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}

        Dim badge As New Label With {
            .Text = "FS",
            .BackColor = Theme.Accent,
            .ForeColor = Color.White,
            .Font = Theme.FontOf(10, True),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Size = New Size(36, 36),
            .Location = New Point(0, 4)
        }
        panel.Controls.Add(badge)

        Dim title = Theme.MakeLabel("Fuzzy Sugeno", 11, True, Color.White)
        title.Location = New Point(46, 2)
        panel.Controls.Add(title)

        Dim subtitle = Theme.MakeLabel("PNJ Academic Risk", 8, False, Theme.SidebarMuted)
        subtitle.Location = New Point(47, 24)
        panel.Controls.Add(subtitle)

        Return panel
    End Function

    Private Sub BuildMenu()
        AddSection("MENU")
        AddNav("dashboard", "Dashboard", "Ringkasan data akademik dan risiko mahasiswa",
                Function() New DashboardPage())

        AddSection("MASTER DATA")
        AddNav("jenjang", "Jenjang", "Kelola jenjang dan ketentuan masa studi",
                Function() New CrudPage(TableDefs.Jenjang()))
        AddNav("jurusan", "Jurusan", "Kelola jurusan dan program studi",
                Function() New JurusanPage())
        AddNav("mahasiswa", "Mahasiswa", "Kelola data mahasiswa",
                Function() New CrudPage(TableDefs.Mahasiswa()))
        AddNav("matakuliah", "Mata Kuliah", "Kelola kurikulum mata kuliah",
                Function() New CrudPage(TableDefs.MataKuliah()))

        AddSection("AKADEMIK")
        AddNav("riwayat", "Riwayat Semester", "Kelola periode dan status semester mahasiswa",
                Function() New CrudPage(TableDefs.Riwayat()))
        AddNav("nilai", "Nilai", "Impor nilai per periode dan mata kuliah",
                Function() New NilaiPage())

        AddSection("ANALISIS")
        AddNav("analisis", "Hasil Analisis", "Riwayat hasil inferensi Fuzzy Sugeno",
                Function() New CrudPage(TableDefs.Analisis(), "Jalankan Analisis", AddressOf RunAnalyzeAsync))
    End Sub

    Public Sub SetStatus(text As String)
        If InvokeRequired Then
            Invoke(Sub() _statusLabel.Text = text)
        Else
            _statusLabel.Text = text
        End If
    End Sub

    Private Async Function RunAnalyzeAsync(page As CrudPage) As Task
        SetStatus("Menjalankan analisis Python (main.py --analyze)...")
        Dim scriptPath As String = Path.Combine(Application.StartupPath, "main.py")
        Dim result = Await Cli.Wrap("python").
            WithArguments({scriptPath, "--analyze"}).
            WithWorkingDirectory(AppDomain.CurrentDomain.BaseDirectory).
            WithValidation(CommandResultValidation.None).
            ExecuteBufferedAsync()

        If result.ExitCode = 0 Then
            SetStatus("Analisis selesai (exit code 0). Memuat ulang data...")
            page.RefreshData()
            SetStatus("Analisis selesai dan data berhasil dimuat ulang.")
        Else
            SetStatus($"Analisis gagal (exit code {result.ExitCode}).")
            Dim detail = If(String.IsNullOrWhiteSpace(result.StandardError), result.StandardOutput, result.StandardError)
            Theme.ShowError($"Proses analisis gagal dengan exit code {result.ExitCode}.{vbCrLf}{vbCrLf}{detail}")
        End If
    End Function

    Private Sub AddSection(text As String)
        Dim label As New Label With {
            .Text = text,
            .AutoSize = False,
            .Width = 196,
            .Height = 24,
            .Font = Theme.FontOf(7.5, True),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .TextAlign = ContentAlignment.BottomLeft,
            .Margin = New Padding(6, 12, 0, 4),
            .BackColor = Color.Transparent
        }
        _navFlow.Controls.Add(label)
    End Sub

    Private Sub AddNav(key As String, title As String, subtitle As String, factory As Func(Of UserControl))
        Dim button As New Button With {
            .Text = title,
            .Width = 196,
            .Height = 40,
            .FlatStyle = FlatStyle.Flat,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(14, 0, 0, 0),
            .Font = Theme.FontOf(9.5),
            .BackColor = Theme.Sidebar,
            .ForeColor = Theme.SidebarMuted,
            .Cursor = Cursors.Hand,
            .Margin = New Padding(0, 1, 0, 1)
        }
        button.FlatAppearance.BorderSize = 0
        AddHandler button.Click, Sub(sender, e) Navigate(key)
        AddHandler button.MouseEnter,
            Sub(sender, e)
                If _activeKey <> key Then button.BackColor = Theme.SidebarHover
            End Sub
        AddHandler button.MouseLeave,
            Sub(sender, e)
                If _activeKey <> key Then button.BackColor = Theme.Sidebar
            End Sub

        _navButtons(key) = button
        _navItems(key) = New NavItem With {
            .Key = key,
            .Title = title,
            .Subtitle = subtitle,
            .Factory = factory
        }
        _navFlow.Controls.Add(button)
    End Sub

    Private Sub Navigate(key As String)
        If Not _navItems.ContainsKey(key) Then Return

        Dim item = _navItems(key)
        Dim page As UserControl = Nothing
        If Not _pages.TryGetValue(key, page) Then
            page = item.Factory.Invoke()
            page.Dock = DockStyle.Fill
            page.Visible = False
            _pages(key) = page
            _contentHost.Controls.Add(page)
        End If

        For Each existing In _pages.Values
            existing.Visible = False
        Next

        page.Visible = True
        page.BringToFront()

        _activeKey = key
        _pageTitle.Text = item.Title
        _pageSubtitle.Text = item.Subtitle

        For Each pair In _navButtons
            Dim active = pair.Key = key
            pair.Value.BackColor = If(active, Theme.SidebarActive, Theme.Sidebar)
            pair.Value.ForeColor = If(active, Color.White, Theme.SidebarMuted)
            pair.Value.Font = Theme.FontOf(9.5, active)
        Next

        Dim refreshable = TryCast(page, IRefreshable)
        If refreshable IsNot Nothing Then refreshable.RefreshData()
    End Sub
End Class
