Imports DevComponents.DotNetBar

Public Class WorksFrm
    Dim currentCell As Integer = -1
    Dim isChanged As Boolean = False
    Dim CanEditGrid2 As Boolean = False
    Private Sub Dars_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub Create_dars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Asli.Mizan(Me)
        Edit_grid(T5.Text)
        Dim d As DataTable = Asli.Sel("select name from groups order by id")
        ComboBoxEx1.Items.Clear()
        For i As Integer = 0 To d.Rows.Count - 1
            ComboBoxEx1.Items.Add(d.Rows(i)(0).ToString)
        Next
        Me.ActiveControl = T1
        Ekhtesar.Text = ""
    End Sub
    Sub Edit_grid(ByVal s As String)

        Dim adp As SqlClient.SqlDataAdapter
        If (s.Trim <> "") Then
            adp = New SqlClient.SqlDataAdapter("select a.id,a.name,b.name,convert(nvarchar,a.geimat),convert(nvarchar,a.pardakhtPercent),MKH from works a,groups b where (a.groupid=b.id)and((a.id like '%" + s + "%')or(a.name like '%" + s + "%')or(a.groupid like '%" + s + "%')or(b.name like '%" + s + "%')) order by b.name,a.name", Asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select a.id,a.name,b.name,convert(nvarchar,a.geimat),convert(nvarchar,a.pardakhtPercent),MKH from works a, groups b where (a.groupid=b.id) order by b.name,a.name", Asli.conectall)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد "
        DorosDataGridView.Columns(1).HeaderText = "عنوان فعالیت"
        DorosDataGridView.Columns(2).HeaderText = "گروه"
        DorosDataGridView.Columns(3).HeaderText = "قیمت آزاد"
        DorosDataGridView.Columns(4).HeaderText = "هزینه وسایل؟"
        DorosDataGridView.Columns(5).HeaderText = "اختصار"
        With DorosDataGridView
            .Columns(0).Width = 0.1 * .Width
            .Columns(1).Width = 0.2 * .Width
            .Columns(2).Width = 0.13 * .Width
            .Columns(3).Width = 0.17 * .Width
            .Columns(4).Width = 0.17 * .Width
            .Columns(5).Width = 0.1 * .Width
        End With
        For i As Integer = 0 To DorosDataGridView.Rows.Count - 1
            With DorosDataGridView.Rows(i).Cells(2)
                If (.Value Is Nothing = False) Then
                    .ToolTipText = Asli.Sel_one("select id from groups where name='" & .Value.ToString() & "'")
                End If
            End With
            With DorosDataGridView.Rows(i).Cells(4)
                If (.Value = "1") Then
                    .Value = "دارد"
                Else
                    .Value = "---"
                End If
            End With

            With DorosDataGridView.Rows(i).Cells(3)
                If (.Value Is Nothing = False) Then
                    .Value = Val(.Value).ToString("N0")

                End If
            End With
        Next
    End Sub

    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T1.TextChanged
        If (sender.text <> "") Then
            sender.BackColor = Color.White
            Asli.mn.Text = Nothing
        Else
            sender.BackColor = Color.Red

            Asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If

    End Sub
    Private Sub ComboBoxEx1_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles ComboBoxEx1.SelectedIndexChanged
        If (ComboBoxEx1.SelectedIndex >= 0) Then
            ComboBoxEx1.BackColor = Color.White
            Asli.mn.Text = Nothing
            Me.ActiveControl = T1
        Else
            ComboBoxEx1.BackColor = Color.Red
            Asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        T1_TextChanged(T1, e)
        ComboBoxEx1_SelectedIndexChanged(ComboBoxEx1, e)
        If T1.Text = "" Or ComboBoxEx1.SelectedIndex < 0 Then
            Exit Sub
        End If
        Dim typeid As String = db.Groups.Single(Function(p) p.name.Trim = ComboBoxEx1.SelectedItem.ToString.Trim).id.ToString
        Dim tt As Integer = 0
        If CheckBox1.Checked = True Then
            tt = 1
        End If
        If T4.Text <> "" Then
            If Asli.Sel("select id from works where id =" & T4.Text).Rows.Count > 0 Then
                Asli.Upd("update works set name='" & T1.Text & "' , Groupid=" & typeid & ",geimat=" & Geimat.Value.ToString & ",pardakhtpercent=" & tt.ToString & ",MKH='" & Ekhtesar.Text.Trim & "' where id=" & T4.Text)
            End If
        Else
            T4.Text = Asli.Find_id(400000, "works")
            ButtonX2.Enabled = False
            Asli.Upd("insert into works (name,Groupid,id,geimat,pardakhtPercent,MKH) values('" & T1.Text & "'," & typeid & "," & T4.Text & "," & Geimat.Value.ToString & "," & tt.ToString & ",'" & Ekhtesar.Text.Trim & "')")
        End If
        CanEditGrid2 = False
        ButtonX2.Enabled = True
        Grid2.Visible = True
        Grid2.Rows.Clear()
        Dim i As Integer = 0

        For Each m As Semat In db.Semats
            Grid2.Rows.Add(1)
            With Grid2.Rows(i)
                .Cells(0).Value = m.name
                .Cells(0).ToolTipText = m.id
                If db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = m.id).Count > 0 Then
                    Dim pp As IQueryable(Of WorkSematVal) = db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = m.id)

                    If pp.Select(Function(p) p.Darsad).Distinct.Count = 1 Then
                        .Cells(2).Value = pp.ToList(0).Darsad
                    Else
                        .Cells(2).Style.BackColor = Color.Green
                        .Cells(2).Style.ForeColor = Color.Green
                        .Cells(2).ReadOnly = True
                        .Cells(2).ErrorText = "متغیر"
                    End If

                    If pp.ToList(0).SharteTajviz = 1 Then
                        .Cells(3).Value = True
                    End If
                Else
                    .Cells(0).ToolTipText = m.id
                    For Each dd As Shift In db.Shifts
                        Dim ss As New WorkSematVal
                        If db.WorkSematVals.Where(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id).Count > 0 Then
                            ss = db.WorkSematVals.Single(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id)
                        Else
                            ss.WorkId = Val(T4.Text)
                            ss.SematId = m.id
                        End If
                        ss.Darsad = 0
                        ss.ShiftId = dd.id
                        ss.SharteTajviz = 0
                        ss.ValSabet = 0
                        If db.WorkSematVals.Where(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id).Count = 0 Then
                            db.WorkSematVals.InsertOnSubmit(ss)
                        End If
                        db.SubmitChanges()
                    Next
                    .Cells(2).Value = 0
                End If
                .Cells(4).Value = "تغییر به تفکیک شیفت"
            End With

            i += 1
        Next
        CanEditGrid2 = True
        Asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
        Edit_grid(T5.Text)
        T1.Text = Nothing
        T4.Text = Nothing
        CheckBox1.Checked = False
        ' ComboBoxEx1.SelectedItem = Nothing
        T1.BackColor = Color.White
        Ekhtesar.Text = ""
        ' ComboBoxEx1.Text = "نوع محصول را انتخاب کنید..."
        ' ComboBoxEx1.BackColor = Color.White
        ButtonX2.Enabled = False
        Geimat.Value = 0
        Asli.mn.Text = Nothing
        WorkValsForm.UpdateBimehWorks()
    End Sub

    Private Sub ButtonX1_Click_3(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX1.Click
        Asli.ribb.Enabled = True
        Me.Close()
    End Sub

    Private Sub T4_TextChanged(sender As System.Object, e As System.EventArgs) Handles T4.TextChanged
        Dim db As New MyDBDataContext(Asli.st)
        If T4.Text <> "" And db.Works.Where(Function(p) p.id = Val(T4.Text)).Count > 0 Then
            CanEditGrid2 = False
            ButtonX2.Enabled = True
            Grid2.Visible = True
            Grid2.Rows.Clear()
            Dim i As Integer = 0

            For Each m As Semat In db.Semats
                Grid2.Rows.Add(1)
                With Grid2.Rows(i)
                    .Cells(0).Value = m.name
                    .Cells(0).ToolTipText = m.id
                    If db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = m.id).Count > 0 Then
                        Dim pp As IQueryable(Of WorkSematVal) = db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = m.id)

                        If pp.Select(Function(p) p.ValSabet).Distinct.Count = 1 Then
                            .Cells(1).Value = pp.ToList(0).ValSabet.ToString("n0")
                        Else
                            .Cells(1).Style.BackColor = Color.Green
                            .Cells(1).Style.ForeColor = Color.Green
                            .Cells(1).ReadOnly = True
                            .Cells(1).ErrorText = "متغیر"
                        End If
                        If pp.Select(Function(p) p.Darsad).Distinct.Count = 1 Then
                            .Cells(2).Value = pp.ToList(0).Darsad
                        Else
                            .Cells(2).Style.BackColor = Color.Green
                            .Cells(2).Style.ForeColor = Color.Green
                            .Cells(2).ReadOnly = True
                            .Cells(2).ErrorText = "متغیر"
                        End If
                        If pp.ToList(0).SharteTajviz = 1 Then
                            .Cells(3).Value = True
                        End If

                    Else
                        .Cells(0).ToolTipText = m.id
                        For Each dd As Shift In db.Shifts
                            Dim ss As New WorkSematVal
                            If db.WorkSematVals.Where(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id).Count > 0 Then
                                ss = db.WorkSematVals.Single(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id)
                            Else
                                ss.WorkId = Val(T4.Text)
                                ss.SematId = m.id
                            End If
                            ss.Darsad = 0
                            ss.ShiftId = dd.id
                            ss.SharteTajviz = 0

                            If db.WorkSematVals.Where(Function(p) p.SematId = m.id And p.WorkId = Val(T4.Text) And p.ShiftId = dd.id).Count = 0 Then
                                db.WorkSematVals.InsertOnSubmit(ss)
                            End If
                            db.SubmitChanges()
                        Next
                        .Cells(1).Value = 0
                    End If
                    .Cells(4).Value = "تغییر به تفکیک شیفت"
                End With

                i += 1
            Next
            CanEditGrid2 = True
        Else
            CanEditGrid2 = False
            Grid2.Visible = False
            ButtonX2.Enabled = False
        End If
    End Sub

    Private Sub ButtonX2_Click_1(sender As System.Object, e As System.EventArgs) Handles ButtonX2.Click
        Dim db As New MyDBDataContext(Asli.st)
        Dim w As Work = db.Works.Single(Function(p) p.id = Val(T4.Text))
        If w.WorkVals.Count > 0 Then
            Asli.mn.Text = "به دلیل  ثبت قیمت برای این فعالیت امکان حذف وجود ندارد."
        Else
            MessageBoxEx.EnableGlass = False
            If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & Asli.ReversString(" آیا برای حذف فعالیت مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
                Asli.Upd("delete from works where id=" & T4.Text)
                Beep()
                T1.Text = Nothing
                T4.Text = Nothing
                CheckBox1.Checked = False
                Geimat.Value = 0
                T1.BackColor = Color.White
                Ekhtesar.Text = ""
                With ComboBoxEx1
                    .BackColor = Color.White
                End With
                ButtonX2.Enabled = False
                Asli.mn.Text = Nothing
                Edit_grid(T5.Text)
            End If
        End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        grid3.Visible = False
        If e.RowIndex >= 0 Then

            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    T1.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                    Geimat.Value = Val(.Rows(e.RowIndex).Cells(3).Value.ToString.Replace(",", ""))
                    Ekhtesar.Text = .Rows(e.RowIndex).Cells(5).Value
                    ComboBoxEx1.SelectedItem = .Rows(e.RowIndex).Cells(2).Value.ToString
                    If .Rows(e.RowIndex).Cells(4).Value.ToString <> "---" Then
                        CheckBox1.Checked = True
                    Else
                        CheckBox1.Checked = False
                    End If
                End If
            End With
        End If
    End Sub

    Private Sub T5_TextChanged(sender As System.Object, e As System.EventArgs) Handles T5.TextChanged
        Edit_grid(T5.Text)
    End Sub

    Private Sub Grid2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellClick
        grid3.Visible = False
        currentCell = e.RowIndex
        Dim db As New MyDBDataContext(Asli.st)
        If e.RowIndex >= 0 And e.ColumnIndex = 3 Then
            Grid2.Rows(e.RowIndex).Cells(3).Value = Not Convert.ToBoolean(Grid2.Rows(e.RowIndex).Cells(3).Value)

            For Each pp As WorkSematVal In db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText))
                pp.SharteTajviz = 0
                If Convert.ToBoolean(Grid2.Rows(e.RowIndex).Cells(3).Value) Then
                    pp.SharteTajviz = 1
                End If
                db.SubmitChanges()
            Next
        End If

        If e.RowIndex >= 0 And e.ColumnIndex = 4 Then

            grid3.Visible = True
            grid3.Rows.Clear()
            Dim i As Integer = 0

            For Each m As Shift In db.Shifts


                grid3.Rows.Add(1)
                With grid3.Rows(i)
                    .Cells(0).Value = Grid2.Rows(e.RowIndex).Cells(0).Value
                    .Cells(0).ToolTipText = Grid2.Rows(e.RowIndex).Cells(0).ToolTipText
                    .Cells(1).Value = m.name
                    .Cells(1).ToolTipText = m.id
                    If db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.ShiftId = m.id).Count = 0 Then
                        .Cells(3).Value = Grid2.Rows(e.RowIndex).Cells(1).Value
                    Else
                        Dim data = db.WorkSematVals.Where(Function(p) p.WorkId = Val(T4.Text) And p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.ShiftId = m.id).ToList(0)
                        .Cells(2).Value = data.ValSabet
                        .Cells(3).Value = data.Darsad

                    End If

                End With
                i += 1
            Next
        End If



    End Sub

    Private Sub Grid2_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellValueChanged

        If (isChanged = False) Then
            If e.RowIndex >= 0 And e.ColumnIndex = 2 And CanEditGrid2 Then
                Dim db As New MyDBDataContext(Asli.st)
                For Each DD As Shift In db.Shifts
                    Dim ss As New WorkSematVal
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id).Count > 0 Then
                        ss = db.WorkSematVals.Single(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id)
                    Else
                        ss.WorkId = Val(T4.Text)
                        ss.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText)
                    End If
                    ss.Darsad = Grid2.Rows(e.RowIndex).Cells(2).Value
                    ss.ValSabet = 0
                    Grid2.Rows(e.RowIndex).Cells(1).Value = 0
                    ss.ShiftId = DD.id
                    If Grid2.Rows(e.RowIndex).Cells(2).Value = True Then
                        ss.SharteTajviz = 1
                    Else
                        ss.SharteTajviz = 0
                    End If
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id).Count = 0 Then
                        db.WorkSematVals.InsertOnSubmit(ss)
                    End If
                    db.SubmitChanges()

                Next
            End If
            If e.RowIndex >= 0 And e.ColumnIndex = 1 And CanEditGrid2 Then
                Dim db As New MyDBDataContext(Asli.st)
                For Each DD As Shift In db.Shifts
                    Dim ss As New WorkSematVal
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id).Count > 0 Then
                        ss = db.WorkSematVals.Single(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id)
                    Else
                        ss.WorkId = Val(T4.Text)
                        ss.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText)
                    End If
                    ss.Darsad = 0
                    Grid2.Rows(e.RowIndex).Cells(2).Value = 0
                    ss.ValSabet = Val(Grid2.Rows(e.RowIndex).Cells(1).Value.ToString().Replace(",", ""))
                    isChanged = True
                    Grid2.Rows(e.RowIndex).Cells(1).Value = ss.ValSabet.ToString("n0")
                    ss.ShiftId = DD.id
                    If Grid2.Rows(e.RowIndex).Cells(2).Value = True Then
                        ss.SharteTajviz = 1
                    Else
                        ss.SharteTajviz = 0
                    End If
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = DD.id).Count = 0 Then
                        db.WorkSematVals.InsertOnSubmit(ss)
                    End If
                    db.SubmitChanges()

                Next

            End If
        Else
            isChanged = False
        End If

    End Sub

    Private Sub Grid2_VisibleChanged(sender As Object, e As EventArgs) Handles Grid2.VisibleChanged
        If Grid2.Visible = False Then
            grid3.Visible = False
        End If
    End Sub

    Private Sub grid3_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles grid3.CellValueChanged
        If (isChanged = False) Then
            If T4.Text <> "" And currentCell <> -1 Then
                If e.RowIndex >= 0 And e.ColumnIndex = 2 Then
                    Dim db As New MyDBDataContext(Asli.st)
                    Dim ss As New WorkSematVal
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)).Count > 0 Then
                        ss = db.WorkSematVals.Single(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText))
                    Else
                        ss.WorkId = Val(T4.Text)
                        ss.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText)
                    End If
                    ss.ValSabet = Val(grid3.Rows(e.RowIndex).Cells(2).Value.ToString().Replace(",", "")).ToString("n0")
                    isChanged = True
                    grid3.Rows(e.RowIndex).Cells(2).Value = ss.ValSabet.ToString("n0")
                    ss.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)
                    If Grid2.Rows(currentCell).Cells(2).Value = True Then
                        ss.SharteTajviz = 1
                    Else
                        ss.SharteTajviz = 0
                    End If
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)).Count = 0 Then
                        db.WorkSematVals.InsertOnSubmit(ss)
                    End If
                    db.SubmitChanges()
                End If
                If e.RowIndex >= 0 And e.ColumnIndex = 3 Then
                    Dim db As New MyDBDataContext(Asli.st)
                    Dim ss As New WorkSematVal
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)).Count > 0 Then
                        ss = db.WorkSematVals.Single(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText))
                    Else
                        ss.WorkId = Val(T4.Text)
                        ss.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText)
                    End If
                    ss.Darsad = grid3.Rows(e.RowIndex).Cells(3).Value
                    ss.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)
                    If Grid2.Rows(currentCell).Cells(2).Value = True Then
                        ss.SharteTajviz = 1
                    Else
                        ss.SharteTajviz = 0
                    End If
                    If db.WorkSematVals.Where(Function(p) p.SematId = Val(grid3.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = Val(T4.Text) And p.ShiftId = Val(grid3.Rows(e.RowIndex).Cells(1).ToolTipText)).Count = 0 Then
                        db.WorkSematVals.InsertOnSubmit(ss)
                    End If
                    db.SubmitChanges()
                End If
            End If
        Else
            isChanged = False
        End If
    End Sub

    Private Sub grid3_VisibleChanged(sender As Object, e As EventArgs) Handles grid3.VisibleChanged
        If grid3.Visible = False Then
            currentCell = -1
        End If
    End Sub
End Class