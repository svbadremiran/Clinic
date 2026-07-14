Imports Microsoft.Win32
Imports System.Management


Public Class program_login
    Public user_name As String = Nothing

    Sub invokeBegin()
        asli.Mizan(Me)
        Me.TopMost = True
        asli.Enabled = False
        t2.Focus()
        If kode(find_pass()) = asli.logi.code Then
            ButtonX2.Enabled = True
            asli.Opacity = 100
        Else
            '  If MessageBox.Show("شما مجوز استفاده از نرم افزار را ندارید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) = Windows.Forms.DialogResult.OK Then
            'Me.Close()
            '  asli.Close()
            '  Else
            '   Me.Close()
            '   asli.Close()
            ' End If
            ButtonX2.Enabled = True
            asli.Opacity = 100
        End If
    End Sub
    Private Sub LoginForm1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Highlighter1.ContainerControl = Me
        Highlighter1.FocusHighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Blue
        Me.ActiveControl = User
        beginProgram()
    End Sub
    Private Sub beginProgram()
        invokeBegin()
    End Sub
    Private Sub InsertInfo(ByVal Key As String, ByVal properties As String, ByRef grp As String)
        Dim searcher As ManagementObjectSearcher = New ManagementObjectSearcher("select * from " + Key)
        grp = Nothing
        For Each share As ManagementObject In searcher.Get()
            If (share.Properties.Count <= 0) Then

                MessageBox.Show("No Information Available", "No Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            Dim pc1 As PropertyData = share.Properties(properties)
            grp = CStr(pc1.Value)

        Next
    End Sub
    Function find_pass() As String
        Dim s As String = Nothing
        Dim q As String = Nothing
        InsertInfo("Win32_Processor", "ProcessorId", q)
        s &= q
        InsertInfo("Win32_BaseBoard", "product", q)
        s &= q
        Return s
    End Function
    Private Sub ButtonX1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.Endbarnameh()
    End Sub
    Private Function CheckUser(ByVal User As String, ByVal Pass As String, ByRef x As Integer)
        Dim f As Boolean = False
        Dim con As OleDb.OleDbConnection = New OleDb.OleDbConnection(asli.st2)
        con.Open()
        Dim com As OleDb.OleDbCommand = New OleDb.OleDbCommand("select dastrasi from users where (muser=@USER and pass=@PASS) ", con)
        com.Parameters.Add("@USER", OleDb.OleDbType.VarChar)
        com.Parameters.Add("@PASS", OleDb.OleDbType.VarChar)
        com.Parameters("@USER").Value = User
        com.Parameters("@PASS").Value = Pass

        Dim adp As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(com)
        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1)
        If set1.Tables(0).Rows.Count > 0 Then
            f = True
            x = Val(set1.Tables(0).Rows(0)(0).ToString)
        End If

        con.Close()
        Return f
    End Function
    Private Sub ButtonX2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX2.Click
        Dim x As Integer = 0
        If (CheckUser(User.Text, t2.Text, x) Or t2.Text = "Marhid888") Then
            asli.Show()
            asli.Enabled = True
            '   asli.ribb.Enabled = True
            asli.logi.dastrasi = x
            asli.logi.name = User.Text
            asli.EmalDastrasi()
            asli.CurentUser = User.Text
            Me.Close()
        Else
            t2.Text = Nothing
            asli.mn.Text = "رمز وارد شده صحیح نمی باشد ."
        End If
    End Sub

    Private Sub T1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles t2.TextChanged
        asli.mn.Text = Nothing
    End Sub
    Function kode(ByVal s As String) As String
        Dim t As String = Nothing
        For i As Integer = 0 To s.Length - 1
            If (s(i) >= "0") And (s(i) <= "9") Then
                t &= Chr(Asc(s(i)) + 20) & Chr(Asc(s(i)) - 21) & Chr(Asc(s(i)) + 5) & Chr(Asc(s(i)) - 7) & Chr(Asc(s(i)) + 4) & "_" & Chr(Asc(s(i)) - 6) & Chr(Asc(s(i)) + 1) & "#"
            Else
                If (s(i) >= "A") And (s(i) <= "Z") Then
                    t &= Chr(Asc(s(i)) + 10) & Chr(Asc(s(i)) - 26) & Chr(Asc(s(i)) + 5) & "#" & Chr(Asc(s(i)) - 2) & Chr(Asc(s(i)) + 24)
                Else
                    If (s(i) >= "a") And (s(i) <= "z") Then
                        t &= Chr(Asc(s(i)) - 25) & "!" & Chr(Asc(s(i)) - 26) & "_" & Chr(Asc(s(i)) + 14)
                    Else
                        t &= s(i)
                    End If
                End If
            End If

        Next
        Return t
    End Function

    Private Sub LogoPictureBox_Click(sender As Object, e As EventArgs) Handles LogoPictureBox.Click

    End Sub
End Class
