Imports System.IO
Imports System.Linq
Imports System.Text
Imports Microsoft.VisualBasic.FileIO

Public Class CsvData
    Public Property Headers As New List(Of String)
    Public Property Rows As New List(Of Dictionary(Of String, String))
End Class

''' <summary>Baca/tulis CSV dengan dukungan tanda kutip dan koma di dalam nilai.</summary>
Public Module CsvUtil
    Public Function Read(path As String) As CsvData
        Dim result As New CsvData()

        Using parser As New TextFieldParser(path, Encoding.UTF8, True)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True

            If parser.EndOfData Then Return result

            Dim headerFields = parser.ReadFields()
            For Each header In headerFields
                result.Headers.Add(header.Trim().ToLowerInvariant())
            Next

            While Not parser.EndOfData
                Dim fields = parser.ReadFields()
                Dim row As New Dictionary(Of String, String)
                For index = 0 To result.Headers.Count - 1
                    row(result.Headers(index)) = If(index < fields.Length, fields(index), "").Trim()
                Next
                result.Rows.Add(row)
            End While
        End Using

        Return result
    End Function

    Public Sub Write(path As String, headers As IEnumerable(Of String), rows As IEnumerable(Of String()))
        Using writer As New StreamWriter(path, False, New UTF8Encoding(True))
            writer.WriteLine(String.Join(",", headers.Select(AddressOf Quote)))
            For Each row In rows
                writer.WriteLine(String.Join(",", row.Select(AddressOf Quote)))
            Next
        End Using
    End Sub

    Public Function Quote(value As String) As String
        value = If(value, "")
        If value.Contains("""") OrElse value.Contains(",") OrElse value.Contains(vbCr) OrElse value.Contains(vbLf) Then
            Return """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

    Public Function Value(row As Dictionary(Of String, String), key As String) As String
        Dim found As String = Nothing
        If row.TryGetValue(key.ToLowerInvariant(), found) Then Return found.Trim()
        Return ""
    End Function

    Public Function ParseBool(value As String) As Boolean
        value = value.Trim().ToLowerInvariant()
        Return value = "1" OrElse value = "true" OrElse value = "ya" OrElse value = "yes"
    End Function
End Module
