Imports DevComponents.DotNetBar

Public Class ShiftForm
    Dim flag As Boolean = False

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
        flag = False
        Dim adp As SqlClient.SqlDataAdapter
        If (s.Trim <> "") Then
            adp = New SqlClient.SqlDataAdapter("select id,name,hours from shifts where ((id like '%" + s + "%')or(name like '%" + s + "%')) order by id", asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select id,name,hours from shifts order by id", asli.conectall)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد شیفت "
        DorosDataGridView.Columns(1).HeaderText = "عنوان شیفت "
        DorosDataGridView.Columns(2).HeaderText = "طول شیفت "
        With DorosDataGridView
            .Columns(0).Width = 0.3 * .Width
            .Columns(1).Width = 0.3 * .Width
            .Columns(2).Width = 0.3 * .Width
        End With
        flag = True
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
            If asli.Sel("select id from shifts where id =" & T4.Text).Rows.Count > 0 Then
                asli.Upd("update shifts set name='" & T1.Text & "',Hours=" & Hours.Value.ToString & " where id=" & T4.Text)
            End If
        Else
            T4.Text = asli.Find_id(300000, "shifts")
            ButtonX2.Enabled = False
            asli.Upd("insert into shifts (name,id,hours) values('" & T1.Text & "'," & T4.Text & "," & Hours.Value.ToString & ")")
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
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            flag = False
            ButtonX2.Enabled = True
            Grid2.Visible = True
            Grid2.Rows.Clear()
            Dim i As Integer = 0
            For Each m As Semat In db.Semats
                Grid2.Rows.Add(1)
                With Grid2.Rows(i)
                    .Cells(0).Value = m.name
                    If db.ShiftSematVals.Where(Function(p) p.ShiftId = Val(T4.Text) And p.SematId = m.id).Count > 0 Then
                        Dim pp As ShiftSematVal = db.ShiftSematVals.Single(Function(p) p.ShiftId = Val(T4.Text) And p.SematId = m.id)
                        .Cells(1).Value = pp.ValSabet
                        '  .Cells(2).Value = pp.DarsadTazrighat
                        .Cells(0).ToolTipText = m.id
                        .Cells(2).Value = pp.IsMashroot
                    Else
                        .Cells(0).ToolTipText = m.id
                        .Cells(1).Value = 0
                        .Cells(2).Value = False
                    End If
                End With
                i += 1
            Next
            flag = True
        Else
            flag = False
            Grid2.Rows.Clear()
            Grid2.Visible = False
            ButtonX2.Enabled = False

        End If
    End Sub

    Private Sub ButtonX2_Click_1(sender As System.Object, e As System.EventArgs) Handles ButtonX2.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If db.Shifts.Where(Function(p) p.id = Val(T4.Text)).Count > 0 Then
            MessageBoxEx.EnableGlass = False
            If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف شیفت مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
                asli.Upd("delete from shifts where id=" & T4.Text)
                Beep()
                T1.Text = Nothing
                T4.Text = Nothing
                T1.BackColor = Color.White
                ButtonX2.Enabled = False
                asli.mn.Text = Nothing
                edit_grid(T5.Text)
            End If
        Else
            asli.mn.Text = "امکان حذف شیفت وجود ندارد."
        End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        If e.RowIndex >= 0 Then
            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    T1.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                    Hours.Value = Val(.Rows(e.RowIndex).Cells(2).Value.ToString)
                End If
            End With
        End If
    End Sub

    Private Sub T5_TextChanged(sender As System.Object, e As System.EventArgs) Handles T5.TextChanged
        edit_grid(T5.Text)
    End Sub

    Private Sub Grid2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellValueChanged

        If T4.Text <> "" And e.RowIndex >= 0 And e.ColumnIndex >= 0 And flag Then

            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim o As Shift = db.Shifts.Single(Function(p) p.id = Val(T4.Text))
            Dim ss As ShiftSematVal = New ShiftSematVal
            Dim zzz As String = Grid2.Rows(e.RowIndex).Cells(0).ToolTipText
            If db.ShiftSematVals.Where(Function(p) p.SematId = Val(zzz) And p.ShiftId = o.id).Count > 0 Then
                ss = db.ShiftSematVals.Single(Function(p) p.SematId = Val(zzz) And p.ShiftId = o.id)
            Else
                ss.ShiftId = Val(T4.Text)
                ss.SematId = Convert.ToInt32(Val(Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText)))
            End If
            ss.ValSabet = Grid2.Rows(e.RowIndex).Cells(1).Value
            ss.IsMashroot = Grid2.Rows(e.RowIndex).Cells(2).Value
            ' ss.DarsadTazrighat = Grid2.Rows(i).Cells(2).Value
            If db.ShiftSematVals.Where(Function(p) p.SematId = Val(zzz) And p.ShiftId = Val(T4.Text)).Count = 0 Then
                db.ShiftSematVals.InsertOnSubmit(ss)
            End If
            db.SubmitChanges()


        End If
    End Sub

    Private Sub Grid2_CellClick666(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 2 Then
            Grid2.Rows(e.RowIndex).Cells(2).Value = Not Convert.ToBoolean(Val(Grid2.Rows(e.RowIndex).Cells(2).Value))
        End If
    End Sub
End Class