Imports System.IO

Module Logger

    Public Sub LogException(ex As Exception)
        Dim logFilePath As String = Asli.add & "\Errors" & "\" & Guid.NewGuid.ToString & ".txt"
        Dim logDirectory As String = Path.GetDirectoryName(logFilePath)

        ' اگه دایرکتوری وجود نداره، بسازش
        If Not Directory.Exists(logDirectory) Then
            Directory.CreateDirectory(logDirectory)
        End If

        Dim logText As String = String.Format(
            "---------------------------{0}" & Environment.NewLine &
            "Time: {1}" & Environment.NewLine &
            "Message: {2}" & Environment.NewLine &
            "Source: {3}" & Environment.NewLine &
            "TargetSite: {4}" & Environment.NewLine &
            "StackTrace: {5}" & Environment.NewLine,
            Environment.NewLine,
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            ex.Message,
            ex.Source,
            ex.TargetSite,
            ex.StackTrace
        )

        File.AppendAllText(logFilePath, logText)
    End Sub

End Module
