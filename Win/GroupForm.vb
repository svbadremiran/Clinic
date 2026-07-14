Imports DevComponents.DotNetBar

Public Class GroupForm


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
            adp = New SqlClient.SqlDataAdapter("select id,name from Groups where ((id like '%" + s + "%')or(name like '%" + s + "%')) order by id", asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select id,name from Groups order by id", asli.conectall)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد"
        DorosDataGridView.Columns(1).HeaderText = "عنوان گروه "
        With DorosDataGridView
            .Columns(0).Width = 0.2 * .Width
            .Columns(1).Width = 0.6 * .Width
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
            If asli.Sel("select id from Groups where id =" & T4.Text).Rows.Count > 0 Then
                asli.Upd("update Groups set name='" & T1.Text & "' where id=" & T4.Text)
            End If
        Else
            T4.Text = asli.Find_id(300000, "Groups")
            ButtonX2.Enabled = False
            asli.Upd("insert into Groups (name,id) values('" & T1.Text & "'," & T4.Text & ")")
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            If db.RizSettings.Where(Function(p) p.GroupId = Val(T4.Text)).Count = 0 Then
                Dim ff As RizSetting = New RizSetting
                If db.RizSettings.Count = 0 Then
                    ff.Id = 1001
                Else
                    ff.Id = db.RizSettings.Select(Function(p) p.Id).Max + 1
                End If
                ff.Type = 1
                ff.GroupId = Val(T4.Text)
                db.RizSettings.InsertOnSubmit(ff)
                db.SubmitChanges()
            End If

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
            SematGrid.Visible = True
            With SematGrid
                .Rows.Clear()
                Dim i As Integer = 0
                Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
                For Each t As Semat In db.Semats
                    .Rows.Add(1)
                    .Rows(i).Cells(0).Value = t.name
                    .Rows(i).Cells(0).ToolTipText = t.id

                    If db.Semat_Works.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematID = t.id).Count > 0 Then
                        .Rows(i).Cells(1).Value = True
                    Else
                        .Rows(i).Cells(1).Value = False
                    End If
                    i += 1
                Next
            End With
        Else
            ButtonX2.Enabled = False
            SematGrid.Visible = False
        End If
    End Sub

    Private Sub ButtonX2_Click_1(sender As System.Object, e As System.EventArgs) Handles ButtonX2.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If db.Groups.Where(Function(p) p.id = Val(T4.Text)).Count = 0 And db.Semat_Works.Where(Function(p) p.WorkId = Val(T4.Text)).Count = 0 Then
            MessageBoxEx.EnableGlass = False
            If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف گروه مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
                asli.Upd("delete from Groups where id=" & T4.Text)
                Beep()
                T1.Text = Nothing
                T4.Text = Nothing
                T1.BackColor = Color.White
                ButtonX2.Enabled = False
                asli.mn.Text = Nothing
                edit_grid(T5.Text)
            End If
        Else
            asli.mn.Text = "به علت تعریف فعالیت  و یا تعریف سمت در این گروه، امکان حذف وجود ندارد."
        End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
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
    Private Sub SematGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles SematGrid.CellClick

        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            With SematGrid.Rows(e.RowIndex).Cells(1)
                If .Value = True Then
                    .Value = False

                    Dim m As IQueryable(Of Semat_Work) = db.Semat_Works.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
                    If m.Count > 0 Then
                        db.Semat_Works.DeleteOnSubmit(m.ToList(0))
                        db.SubmitChanges()
                    End If

                Else
                    .Value = True
                    Dim mp As IQueryable(Of Semat_Work) = db.Semat_Works.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
                    If mp.Count = 0 Then
                        Dim m As New Semat_Work With {
                            .WorkId = Val(T4.Text),
                            .SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText)
                        }
                        db.Semat_Works.InsertOnSubmit(m)
                        db.SubmitChanges()
                    End If

                End If
            End With
        End If
    End Sub
End Class