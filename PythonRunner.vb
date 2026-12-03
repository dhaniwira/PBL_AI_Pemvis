Imports System.Diagnostics

Public Module PythonRunner

    Public Function FindPython() As String
        For Each candidate In {"python", "python3", "py"}
            Try
                Dim info As New ProcessStartInfo With {
                    .FileName = candidate,
                    .Arguments = "--version",
                    .UseShellExecute = False,
                    .CreateNoWindow = True,
                    .RedirectStandardOutput = True,
                    .RedirectStandardError = True
                }
                Using proc = Process.Start(info)
                    If proc IsNot Nothing AndAlso
                       proc.WaitForExit(5000) AndAlso
                       proc.ExitCode = 0 Then
                        Return candidate
                    End If
                End Using
            Catch
            End Try
        Next
        Return Nothing
    End Function

    Public Function Quote(value As String) As String
        Dim q = ChrW(34).ToString()
        Return q & value.Replace(q, q & q) & q
    End Function

    Public Function Run(script As String, arguments As String, workingDirectory As String) As String
        Dim python = FindPython()
        If String.IsNullOrEmpty(python) Then
            Throw New InvalidOperationException(
                "Python tidak ditemukan di PATH. Pasang Python 3 lalu jalankan ulang aplikasi.")
        End If

        Dim info As New ProcessStartInfo With {
            .FileName = python,
            .Arguments = Quote(script) & If(String.IsNullOrWhiteSpace(arguments), "", " " & arguments),
            .WorkingDirectory = workingDirectory,
            .UseShellExecute = False,
            .CreateNoWindow = True,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True
        }

        Using proc = Process.Start(info)
            If proc Is Nothing Then
                Throw New InvalidOperationException("Python tidak dapat dijalankan.")
            End If

            Dim stdout = proc.StandardOutput.ReadToEndAsync()
            Dim stderr = proc.StandardError.ReadToEndAsync()
            proc.WaitForExit()

            Dim output = stdout.Result
            Dim errorText = stderr.Result
            If proc.ExitCode <> 0 Then
                Dim pesan = If(String.IsNullOrWhiteSpace(errorText), output, errorText)
                Throw New InvalidOperationException(pesan.Trim())
            End If
            Return output
        End Using
    End Function

End Module
