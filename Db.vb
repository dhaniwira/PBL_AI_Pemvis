Imports System.Data
Imports System.IO
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient

''' <summary>
''' Akses database terpusat. Connection string ditulis langsung di sini
''' (tanpa .env) dan file database.mdf dicari di folder proyek.
''' </summary>
Public Module Db
    Public Const ServerName As String = "(localdb)\MSSQLLocalDB"
    Public Const DatabaseName As String = "FuzzySugenoPNJ"

    Private _projectRoot As String

    Public ReadOnly Property ProjectRoot As String
        Get
            If _projectRoot Is Nothing Then _projectRoot = FindProjectRoot()
            Return _projectRoot
        End Get
    End Property

    Public ReadOnly Property DatabasePath As String
        Get

            Return Path.Combine(Application.StartupPath, "database.mdf")
        End Get
    End Property

    Private Function FindProjectRoot() As String
        Dim folder = New DirectoryInfo(Application.StartupPath)
        For level = 0 To 5
            If folder Is Nothing Then Exit For
            If File.Exists(Path.Combine(folder.FullName, "migration.sql")) Then
                Return folder.FullName
            End If
            folder = folder.Parent
        Next
        Return Application.StartupPath
    End Function

    Public Function ConnectionString() As String
        Return $"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={DatabasePath};Integrated Security=True"
    End Function

    Public Function GetConnection() As SqlConnection
        Dim connection As New SqlConnection(ConnectionString())
        connection.Open()
        Return connection
    End Function


    Public Function Query(sql As String, ParamArray parameters As SqlParameter()) As DataTable
        Using connection = GetConnection()
            Using command As New SqlCommand(sql, connection)
                If parameters.Length > 0 Then command.Parameters.AddRange(parameters)
                Using adapter As New SqlDataAdapter(command)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    Return table
                End Using
            End Using
        End Using
    End Function

    Public Function Execute(sql As String, ParamArray parameters As SqlParameter()) As Integer
        Using connection = GetConnection()
            Using command As New SqlCommand(sql, connection)
                If parameters.Length > 0 Then command.Parameters.AddRange(parameters)
                Return command.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray parameters As SqlParameter()) As Object
        Using connection = GetConnection()
            Using command As New SqlCommand(sql, connection)
                If parameters.Length > 0 Then command.Parameters.AddRange(parameters)
                Dim result = command.ExecuteScalar()
                If result Is DBNull.Value Then Return Nothing
                Return result
            End Using
        End Using
    End Function
End Module
