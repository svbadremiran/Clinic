Imports DevComponents.DotNetBar

Public Class SematForms


    Private Sub dars_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub create_dars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        edit_grid(T5.Text)
        Me.ActiveControl = T1
    End Sub
    Sub edit_grid(ByVal s As String)

        Dim adp As SqlClient.SqlDataAdapter
        If (s.Trim <> "") Then
            adp = New SqlClient.SqlDataAdapter("select id,name from Semats where ((id like '%" + s + "%')or(name like '%" + s + "%')) order by id", asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select id,name from Semats order by id", asli.conectall)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد سمت "
        DorosDataGridView.Columns(1).HeaderText = "عنوان سمت "
        With DorosDataGridView
            .Columns(0).Width = 0.1 * .Width
            .Columns(1).Width = 0.8 * .Width
        End With
    End Sub

    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T1.TextChanged
        If (sender.text <> "") Then
            sender.BackColor = Color.White
            asli.mn.Text = Nothing
        Else
            sender.BackColor = Color.Red
            asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If

    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T1_TextChanged(T1, e)

        If T1.Text = "" Then
            Exit Sub
        End If
        If T4.Text <> "" Then
            If asli.Sel("select id from Semats where id =" & T4.Text).Rows.Count > 0 Then
                asli.Upd("update Semats set name='" & T1.Text & "' where id=" & T4.Text)
            End If
        Else
            T4.Text = asli.Find_id(300000, "Semats")
            ButtonX2.Enabled = False
            asli.Upd("insert into Semats (name,id) values('" & T1.Text & "'," & T4.Text & ")")
        End If
        asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
        edit_grid(T5.Text)
        T1.Text = Nothing
        T4.Text = Nothing
        T1.BackColor = Color.White
        ButtonX2.Enabled = False
        asli.mn.Text = Nothing
    End Sub

    Private Sub ButtonX1_Click_3(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX1.Click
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

    Private Sub ButtonX2_Click_1(sender As System.Object, e As System.EventArgs) Handles ButtonX2.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If db.Semat_Works.Where(Function(p) p.SematID = Val(T4.Text)).Count = 0 And db.Member_Semats.Where(Function(p) p.SematID = Val(T4.Text)).Count = 0 Then
            MessageBoxEx.EnableGlass = False
            If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف سمت مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
                asli.Upd("delete from Semats where id=" & T4.Text)
                Beep()
                T1.Text = Nothing
                T4.Text = Nothing
                T1.BackColor = Color.White
                ButtonX2.Enabled = False
                asli.mn.Text = Nothing
                edit_grid(T5.Text)
            End If
        Else
            asli.mn.Text = "به علت تعریف سمت مذکور برای کادر و یا گروه، امکان حذف وجود ندارد."
        End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        If e.RowIndex >= 0 Then
            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    T1.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                End If
            End With
        End If
    End Sub

    Private Sub T5_TextChanged(sender As System.Object, e As System.EventArgs) Handles T5.TextChanged
        edit_grid(T5.Text)
    End Sub
End Class