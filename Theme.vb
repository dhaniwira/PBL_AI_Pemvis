Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Interface IRefreshable
    Sub RefreshData()
End Interface

''' <summary>Warna, font, dan pembuat kontrol agar tampilan konsisten.</summary>
Public Module Theme
    Public ReadOnly Bg As Color = Color.FromArgb(246, 247, 251)
    Public ReadOnly Card As Color = Color.White
    Public ReadOnly Sidebar As Color = Color.FromArgb(23, 32, 51)
    Public ReadOnly SidebarHover As Color = Color.FromArgb(38, 50, 74)
    Public ReadOnly SidebarActive As Color = Color.FromArgb(49, 46, 129)
    Public ReadOnly SidebarMuted As Color = Color.FromArgb(148, 163, 184)
    Public ReadOnly Accent As Color = Color.FromArgb(79, 70, 229)
    Public ReadOnly AccentSoft As Color = Color.FromArgb(238, 242, 255)
    Public ReadOnly TextMain As Color = Color.FromArgb(15, 23, 42)
    Public ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)
    Public ReadOnly Border As Color = Color.FromArgb(226, 232, 240)
    Public ReadOnly Danger As Color = Color.FromArgb(220, 38, 38)
    Public ReadOnly DangerSoft As Color = Color.FromArgb(254, 242, 242)
    Public ReadOnly Success As Color = Color.FromArgb(22, 163, 74)
    Public ReadOnly Warning As Color = Color.FromArgb(202, 138, 4)
    Public ReadOnly Track As Color = Color.FromArgb(241, 245, 249)

    Public Function FontOf(size As Single, Optional bold As Boolean = False) As Font
        Return New Font("Segoe UI", size, If(bold, FontStyle.Bold, FontStyle.Regular), GraphicsUnit.Point)
    End Function

    Public Function MakeButton(text As String, Optional primary As Boolean = True) As Button
        Dim button As New Button With {
            .Text = text,
            .AutoSize = False,
            .Height = 36,
            .Width = TextRenderer.MeasureText(text, FontOf(9)).Width + 34,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = If(primary, Accent, Card),
            .ForeColor = If(primary, Color.White, TextMain),
            .Font = FontOf(9),
            .Cursor = Cursors.Hand,
            .Margin = New Padding(0, 0, 8, 0)
        }
        button.FlatAppearance.BorderSize = If(primary, 0, 1)
        button.FlatAppearance.BorderColor = Border
        AddHandler button.MouseEnter,
            Sub(sender, e)
                If primary Then
                    button.BackColor = Color.FromArgb(67, 56, 202)
                Else
                    button.BackColor = AccentSoft
                End If
            End Sub
        AddHandler button.MouseLeave,
            Sub(sender, e)
                button.BackColor = If(primary, Accent, Card)
            End Sub
        Return button
    End Function

    Public Function MakeLabel(text As String, size As Single, Optional bold As Boolean = False,
                              Optional foreColor As Color? = Nothing) As Label
        Return New Label With {
            .Text = text,
            .AutoSize = True,
            .UseMnemonic = False,
            .Font = FontOf(size, bold),
            .ForeColor = If(foreColor.HasValue, foreColor.Value, TextMain),
            .BackColor = Color.Transparent
        }
    End Function

    Public Function MakeCard() As Panel
        Dim panel As New Panel With {
            .BackColor = Card,
            .Padding = New Padding(20),
            .Margin = New Padding(0)
        }
        AddHandler panel.Paint,
            Sub(sender, e)
                Using pen As New Pen(Border)
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1)
                End Using
            End Sub
        Return panel
    End Function

    Public Sub StyleGrid(grid As DataGridView)
        grid.BackgroundColor = Card
        grid.BorderStyle = BorderStyle.None
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted
        grid.ColumnHeadersDefaultCellStyle.Font = FontOf(8.5, True)
        grid.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
        grid.ColumnHeadersHeight = 42
        grid.RowTemplate.Height = 40
        grid.DefaultCellStyle.BackColor = Card
        grid.DefaultCellStyle.ForeColor = TextMain
        grid.DefaultCellStyle.SelectionBackColor = AccentSoft
        grid.DefaultCellStyle.SelectionForeColor = TextMain
        grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
        grid.DefaultCellStyle.Font = FontOf(9)
        grid.GridColor = Track
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.RowHeadersVisible = False
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.Dock = DockStyle.Fill
    End Sub

    Public Function RoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))
        If diameter <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If
        Dim arc As New Rectangle(rect.Location, New Size(diameter, diameter))
        path.AddArc(arc, 180, 90)
        arc.X = rect.Right - diameter
        path.AddArc(arc, 270, 90)
        arc.Y = rect.Bottom - diameter
        path.AddArc(arc, 0, 90)
        arc.X = rect.Left
        path.AddArc(arc, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Sub ShowError(message As String, Optional title As String = "Terjadi kesalahan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Sub ShowInfo(message As String, Optional title As String = "Informasi")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Module
