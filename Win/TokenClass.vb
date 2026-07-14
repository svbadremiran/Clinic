Imports System.IO
Imports System.Reflection
Imports System.Runtime.Remoting.Messaging
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json

Public Class TokenClass
    Public Function IsConnect() As Integer
        Try
            Dim objSDK As New SDK.Service() 'ComboBox1.SelectedIndex + 1, ComboBox2.SelectedIndex + 1
#Disable Warning BC42025 ' Access of shared member, constant member, enum member or nested type through an instance
            Dim sss As String = objSDK.VersionInfo.ToString()
#Enable Warning BC42025 ' Access of shared member, constant member, enum member or nested type through an instance
            Dim pattern As String = "(\d+)\s+days"
            Dim match As Match = Regex.Match(sss, pattern)
            If match.Success Then
                Return Integer.Parse(match.Groups(1).Value)
            Else
                Return -1
            End If
        Catch ex As Exception
            Return -1
        Finally
        End Try
    End Function

    Public Function GetBimehFile() As List(Of Item)
        Dim lst As New List(Of Item)
        Dim byteData As Byte() = My.Resources.bimeh
        Dim jsonContent As String = Encoding.UTF8.GetString(byteData).Replace("```", "").Replace("json", "")
        Return JsonConvert.DeserializeObject(Of List(Of Item))(jsonContent)
    End Function
End Class
Public Class Item
    Public Property Code As Integer
    Public Property Value As String
End Class
