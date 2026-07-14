Imports DevComponents.DotNetBar

Public Class UserEdit
    Dim con As OleDb.OleDbConnection = New OleDb.OleDbConnection(asli.st2)
    Private Sub dars_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub create_dars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        con.Open()
        asli.Mizan(Me)
        edit_grid(T5.Text)
        Me.ActiveControl = dastrasi
      
    End Sub
    Sub edit_grid(ByVal s As String)

        Dim adp As OleDb.OleDbDataAdapter
        If (s.Trim <> "") Then
            adp = New OleDb.OleDbDataAdapter("select a.id,a.muser,a.pass,b.name  from users a,tips b  where(a.muser like '%" & s.Trim & "%')and(a.dastrasi=b.id) order by a.muser", con)
        Else
            adp = New OleDb.OleDbDataAdapter("select  a.id,a.muser,a.pass,b.name  from users a,tips b where (a.dastrasi=b.id) order by a.muser", con)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد "
        DorosDataGridView.Columns(1).HeaderText = "نام کاربری"
        DorosDataGridView.Columns(2).HeaderText = "گذرواژه"
        DorosDataGridView.Columns(3).HeaderText = "دسترسی "
        With DorosDataGridView
            .Columns(0).Width = 0.1 * .Width
            .Columns(1).Width = 0.25 * .Width
            .Columns(2).Width = 0.25 * .Width
            .Columns(3).Width = 0.3 * .Width
        End With

    End Sub
    Function sel_one(ByVal s As String) As String
        Dim p As String = Nothing
        Dim d As DataTable = sel(s)
        If d.Rows.Count > 0 Then
            If Not IsDBNull(d.Rows(0)(0)) Then
                p = CStr(d.Rows(0)(0))
            Else
                p = "0"
            End If
        End If
        Return p
    End Function
    Public Sub upd(ByVal s As String)

        Dim com As OleDb.OleDbCommand = New OleDb.OleDbCommand(s, con)
        com.ExecuteNonQuery()

    End Sub
    Function sel(ByVal s As String) As DataTable
        Dim com As OleDb.OleDbCommand = New OleDb.OleDbCommand(s, con)
        Dim adp As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter(com)
        Dim set1 As DataSet = New DataSet("set2")
        set1.Clear()
        adp.Fill(set1, "ostad")
        Dim d As System.Data.DataTable = set1.Tables(0)
        Return d
    End Function
    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles user.TextChanged, pass.TextChanged
        If sender.name.ToString.ToLower = "user" Then
            asli.mn.Text = ""
        End If

        If (sender.text <> "") Then
            sender.BackColor = Color.White
            asli.mn.Text = Nothing
        Else
            sender.BackColor = Color.Red
            asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If

    End Sub
    Private Sub ComboBoxEx1_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles dastrasi.SelectedIndexChanged
        If (dastrasi.SelectedIndex >= 0) Then
            dastrasi.BackColor = Color.White
            asli.mn.Text = Nothing
            Me.ActiveControl = user
        Else
            dastrasi.BackColor = Color.Red
            asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T1_TextChanged(user, e)
        T1_TextChanged(pass, e)
        ComboBoxEx1_SelectedIndexChanged(dastrasi, e)
        If user.Text = "" Or pass.Text = "" Or dastrasi.SelectedIndex < 0 Then
            Exit Sub
        End If
        If sel("select id from users where muser ='" & user.Text & "'").Rows.Count > 0 And T4.Text.Trim = "" Then
            asli.mn.Text = "نام کاربری مورد نظر برای کاربر دیگری تعریف شده است."
            Exit Sub
        End If
        If T4.Text <> "" Then
            If sel("select id from users where id =" & T4.Text).Rows.Count > 0 Then
                upd("update users a set muser='" & user.Text & "' , pass='" & pass.Text & "', dastrasi=" & (dastrasi.SelectedIndex + 1).ToString & " where id=" & T4.Text)
            End If
        Else

            ButtonX2.Enabled = False
            upd("insert into Users  (muser,pass,dastrasi) values('" & user.Text & "','" & pass.Text & "'," & (dastrasi.SelectedIndex + 1).ToString & ")")
        End If
        asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
        edit_grid(T5.Text)
        user.Text = Nothing
        T4.Text = Nothing
        pass.Text = Nothing
        ' ComboBoxEx1.SelectedItem = Nothing
        user.BackColor = Color.White
        pass.BackColor = Color.White
        ' ComboBoxEx1.Text = "نوع محصول را انتخاب کنید..."
        ' ComboBoxEx1.BackColor = Color.White
        ButtonX2.Enabled = False
        asli.mn.Text = Nothing
    End Sub

    Private Sub ButtonX1_Click_3(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX1.Click
        con.Close()
        asli.ribb.Enabled = True
        Me.Close()
    End Sub

    Private Sub T4_TextChanged(sender As System.Object, e As System.EventArgs) Handles T4.TextChanged
        If T4.Text <> "" Then
            ButtonX2.Enabled = True
        Else
            ButtonX2.Enabled = False
        End If
    End Sub
    Function find_id(ByVal addad As Integer, ByVal tbl As String) As Integer
        Dim kod As Integer = addad + 1
        Dim d As System.Data.DataTable = sel("select id from " & tbl)
        If d.Rows.Count > 0 Then
            kod = Val(sel_one("select max(id)+1 from " + tbl))
        End If
        Return kod
    End Function
    Private Sub ButtonX2_Click_1(sender As System.Object, e As System.EventArgs) Handles ButtonX2.Click
        MessageBoxEx.EnableGlass = False
        If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف کاربر مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
            upd("delete from users where id=" & T4.Text)
            Beep()
            user.Text = Nothing
            T4.Text = Nothing
            pass.Text = Nothing

            user.BackColor = Color.White
            pass.BackColor = Color.White
            With dastrasi
                .BackColor = Color.White
            End With
            ButtonX2.Enabled = False
            asli.mn.Text = Nothing
            edit_grid(T5.Text)
        End If
    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        If e.RowIndex >= 0 Then

            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    user.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                    pass.Text = .Rows(e.RowIndex).Cells(2).Value.ToString
                    dastrasi.SelectedIndex = Val(sel_one("select id from tips where name='" & .Rows(e.RowIndex).Cells(3).Value.ToString & "'")) - 1
                End If
            End With
        End If
    End Sub

    Private Sub T5_TextChanged(sender As System.Object, e As System.EventArgs) Handles T5.TextChanged
        edit_grid(T5.Text)
    End Sub


End Class