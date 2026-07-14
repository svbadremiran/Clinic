Imports DevComponents.DotNetBar

Public Class MembersForm


    Private Sub dars_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub create_dars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        TypeView.SelectedIndex = 1
        edit_grid(T5.Text)
        Me.ActiveControl = NameT
        ' Me.TopMost = False
    End Sub
    Sub edit_grid(ByVal s As String)

        Dim adp As SqlClient.SqlDataAdapter
        If (s.Trim <> "") Then
            adp = New SqlClient.SqlDataAdapter("select id,name,family,onvan,nezamNo,showit from MemberDarmanghahs where showit=" & TypeView.SelectedIndex & " and ((family like '%" + s + "%')or(id like '%" + s + "%')or(name like '%" + s + "%')) order by id", asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select id,name,family,onvan,nezamNo,showit from MemberDarmanghahs where showit=" & TypeView.SelectedIndex & " order by id", asli.conectall)
        End If

        Dim set1 As DataSet = New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد  "
        DorosDataGridView.Columns(1).HeaderText = "نام "
        DorosDataGridView.Columns(2).HeaderText = "نام خانوادگی "
        DorosDataGridView.Columns(3).HeaderText = "عنوان "
        DorosDataGridView.Columns(4).HeaderText = "نظام پزشکی "
        DorosDataGridView.Columns(5).HeaderText = "نمایش "
        With DorosDataGridView
            .Columns(0).Width = 0.1 * .Width
            .Columns(1).Width = 0.15 * .Width
            .Columns(2).Width = 0.2 * .Width
            .Columns(3).Width = 0.15 * .Width
            .Columns(4).Width = 0.2 * .Width
            .Columns(5).Width = 0.1 * .Width
        End With
    End Sub

    Private Sub T1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NameT.TextChanged, FamilyT.TextChanged, onvanT.TextChanged
        If (sender.text <> "") Then
            sender.BackColor = Color.White
            asli.mn.Text = Nothing
        Else
            sender.BackColor = Color.Red
            asli.mn.Text = "اطلاعات ناقص وارد شده است"
        End If

    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        T1_TextChanged(NameT, e)
        asli.mn.Text = ""
        If NameT.Text = "" Then
            Exit Sub
        End If
        T1_TextChanged(FamilyT, e)

        If FamilyT.Text = "" Then
            Exit Sub
        End If
        T1_TextChanged(onvanT, e)

        If onvanT.Text = "" Then
            Exit Sub
        End If
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)

        If T4.Text <> "" Then
            Dim id As Integer = Convert.ToInt32(T4.Text)
            If db.MemberDarmanghahs.Any(Function(p) p.name = NameT.Text.Trim And p.family = FamilyT.Text.Trim And p.id <> id) = False Then
                If asli.Sel("select id from MemberDarmanghahs where id =" & T4.Text).Rows.Count > 0 Then
                    asli.Upd("update MemberDarmanghahs set name='" & NameT.Text.Trim & "' , family='" & FamilyT.Text.Trim & "',onvan='" & onvanT.Text.Trim & "',showit= " & Convert.ToInt16(ShowIt.Checked) & ",nezamNo= " & NezamNo.Value.ToString() & " where id=" & T4.Text)
                    asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
                    edit_grid(T5.Text)
                    NameT.Text = Nothing
                    T4.Text = Nothing
                    FamilyT.Text = ""
                    FamilyT.BackColor = Color.White
                    onvanT.Text = ""
                    onvanT.BackColor = Color.White
                    NezamNo.Value = 0
                    NameT.BackColor = Color.White
                    ButtonX2.Enabled = False
                    asli.mn.Text = Nothing
                End If
            Else
                asli.mn.Text = "به علت تعریف کادری با این نام و نام خانوادگی امکان ثبت مجدد وجود ندارد."

            End If
        Else
            If db.MemberDarmanghahs.Any(Function(p) p.name.Trim = NameT.Text.Trim And p.family.Trim = FamilyT.Text.Trim) = False Then
                T4.Text = asli.Find_id(900000, "MemberDarmanghahs")
                ButtonX2.Enabled = False
                asli.Upd("insert into MemberDarmanghahs (name,id,family,onvan,showit,nezamNo) values('" & NameT.Text.Trim & "'," & T4.Text & ",'" & FamilyT.Text.Trim & "','" & onvanT.Text.Trim & "'," & Convert.ToInt16(ShowIt.Checked) & ",'" & NezamNo.Value.ToString & "')")
                asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
                edit_grid(T5.Text)
                NameT.Text = Nothing
                T4.Text = Nothing
                FamilyT.Text = ""
                FamilyT.BackColor = Color.White
                onvanT.Text = ""
                onvanT.BackColor = Color.White
                NameT.BackColor = Color.White
                ButtonX2.Enabled = False
                asli.mn.Text = Nothing
            Else
                asli.mn.Text = "به علت تعریف کادری با این نام و نام خانوادگی امکان ثبت مجدد وجود ندارد."
            End If
        End If

    End Sub

    Private Sub ButtonX1_Click_3(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX1.Click
        asli.ribb.Enabled = True
        Me.Close()
    End Sub

    Private Sub T4_TextChanged(sender As System.Object, e As System.EventArgs) Handles T4.TextChanged
        If T4.Text <> "" Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            ButtonX2.Enabled = True
            SematGrid.Visible = True
            With SematGrid
                .Rows.Clear()
                Dim i As Integer = 0
                For Each t As Semat In db.Semats
                    .Rows.Add(1)
                    .Rows(i).Cells(0).Value = t.name
                    .Rows(i).Cells(0).ToolTipText = t.id

                    If db.Member_Semats.Where(Function(p) p.MemberID = Val(T4.Text) And p.SematID = t.id).Count > 0 Then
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
        '  If db.Pardakhts.Where(Function(p) p.id = Val(T4.Text)).Count = 0 And db.Factors.Where(Function(p) p.MemberId = Val(T4.Text)).Count = 0 And db.Member_Semats.Where(Function(p) p.MemberID = Val(T4.Text)).Count = 0 Then
        MessageBoxEx.EnableGlass = False
        If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف کادر مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
            asli.Upd("delete from MemberDarmanghahs where id=" & T4.Text)
            Beep()
            NameT.Text = Nothing
            T4.Text = Nothing
            NameT.BackColor = Color.White
            ButtonX2.Enabled = False
            FamilyT.Text = ""
            FamilyT.BackColor = Color.White
            onvanT.Text = ""
            onvanT.BackColor = Color.White
            NameT.BackColor = Color.White
            asli.mn.Text = Nothing
            edit_grid(T5.Text)
        End If
        ' Else
        asli.mn.Text = "به علت تعریف پرداخت یا فاکتور و یا سمت برای این عضو، امکان حذف وجود ندارد."
        '   End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        If e.RowIndex >= 0 Then

            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    NameT.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                    FamilyT.Text = .Rows(e.RowIndex).Cells(2).Value.ToString
                    onvanT.Text = .Rows(e.RowIndex).Cells(3).Value.ToString
                    NezamNo.Value = .Rows(e.RowIndex).Cells(4).Value
                    ShowIt.Checked = .Rows(e.RowIndex).Cells(5).Value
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
                    Dim m As IQueryable(Of Member_Semat) = db.Member_Semats.Where(Function(p) p.MemberID = Val(T4.Text) And p.SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
                    If m.Count > 0 Then
                        db.Member_Semats.DeleteOnSubmit(m.ToList(0))
                        db.SubmitChanges()
                    End If

                Else
                    .Value = True
                    Dim mp As IQueryable(Of Member_Semat) = db.Member_Semats.Where(Function(p) p.MemberID = Val(T4.Text) And p.SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
                    If mp.Count = 0 Then
                        Dim m As Member_Semat = New Member_Semat
                        m.MemberID = Val(T4.Text)
                        m.SematID = Val(SematGrid.Rows(e.RowIndex).Cells(0).ToolTipText)
                        db.Member_Semats.InsertOnSubmit(m)
                        db.SubmitChanges()
                    End If

                End If
            End With
        End If
    End Sub

    Private Sub TypeView_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TypeView.SelectedIndexChanged
        edit_grid(T5.Text)

    End Sub
End Class