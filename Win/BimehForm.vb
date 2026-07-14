Imports DevComponents.DotNetBar

Public Class BimehForm


    Private Sub dars_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub create_dars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        asli.Mizan(Me)

        Edit_grid(T5.Text)
        Me.ActiveControl = T1
    End Sub
    Sub Edit_grid(ByVal s As String)

        Dim adp As SqlClient.SqlDataAdapter
        If (s.Trim <> "") Then
            adp = New SqlClient.SqlDataAdapter("select id,name,isPrimary,idToken from bimehs where ((id like '%" + s + "%')or(name like '%" + s + "%')) order by id", Asli.conectall)
        Else
            adp = New SqlClient.SqlDataAdapter("select id,name,isPrimary,idToken from bimehs order by id", Asli.conectall)
        End If

        Dim set1 As New DataSet
        set1.Clear()
        adp.Fill(set1, "doros")
        DorosDataGridView.DataSource = set1.Tables("doros")
        DorosDataGridView.ReadOnly = True
        DorosDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DorosDataGridView.Columns(0).HeaderText = "کد بیمه "
        DorosDataGridView.Columns(1).HeaderText = "عنوان بیمه "
        DorosDataGridView.Columns(2).HeaderText = " بیمه پایه؟"
        DorosDataGridView.Columns(3).HeaderText = "کد کشوری"
        With DorosDataGridView
            .Columns(0).Width = 0.2 * .Width
            .Columns(1).Width = 0.4 * .Width
            .Columns(2).Width = 0.15 * .Width
            .Columns(3).Width = 0.15 * .Width
        End With
        Dim idt As New TokenClass
        If s <> Nothing Then
            Dim dt As List(Of Item) = idt.GetBimehFile().ToList().Where(Function(p) p.Value.Contains(s)).ToList
            DgId.DataSource = dt
        Else
            DgId.DataSource = idt.GetBimehFile()
        End If
        If DgId.Rows.Count > 0 Then
            DgId.ReadOnly = True
            DgId.Columns(0).HeaderText = "کد بیمه "
            DgId.Columns(1).HeaderText = "عنوان بیمه "
            DgId.Columns(0).Width = 80
            DgId.Columns(1).Width = 230
        End If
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
            If asli.Sel("select id from bimehs where id =" & T4.Text).Rows.Count > 0 Then
                Asli.Upd("update bimehs set name='" & T1.Text & "',idToken='" & idToken.Value.ToString() & "',isPrimary=" & Val(IsPrimary.Checked).ToString() & " where id=" & T4.Text)
            End If
        Else
            T4.Text = asli.Find_id(300000, "bimehs")
            ButtonX2.Enabled = False
            Asli.Upd("insert into bimehs (name,id,idToken,isPrimary) values('" & T1.Text & "'," & T4.Text & ",'" & idToken.Value.ToString & "'," & Val(IsPrimary.Checked).ToString() & ")")
        End If
        asli.mn.Text = "اطلاعات با موفقیت ذخیره شدند"
        Edit_grid(T5.Text)
        T1.Text = Nothing
        T4.Text = Nothing
        idToken.Value = 0
        T1.BackColor = Color.White
        ButtonX2.Enabled = False
        IsPrimary.Checked = False
        Asli.mn.Text = Nothing
        WorkValsForm.UpdateBimehWorks()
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
        Dim b As Bimeh = db.Bimehs.Single(Function(p) p.id = Val(T4.Text))
        If b.WorkVals.Count = 0 Then
            MessageBoxEx.EnableGlass = False
            If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف بیمه مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
                asli.Upd("delete from bimehs where id=" & T4.Text)
                Beep()
                T1.Text = Nothing
                T4.Text = Nothing
                idToken.Value = 0
                T1.BackColor = Color.White
                ButtonX2.Enabled = False
                asli.mn.Text = Nothing
                Edit_grid(T5.Text)
            End If
        Else
            asli.mn.Text = "به علت تعریف قیمت  در این بیمه، امکان حذف وجود ندارد."
        End If

    End Sub

    Private Sub DorosDataGridView_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DorosDataGridView.CellClick
        If e.RowIndex >= 0 Then
            With DorosDataGridView
                If .Rows(e.RowIndex).Cells(0).Value.ToString <> "" Then
                    T4.Text = .Rows(e.RowIndex).Cells(0).Value.ToString
                    T1.Text = .Rows(e.RowIndex).Cells(1).Value.ToString
                    IsPrimary.Checked = Boolean.Parse(.Rows(e.RowIndex).Cells(2).Value)
                    idToken.Value = Val(.Rows(e.RowIndex).Cells(3).Value.ToString)
                End If
            End With
        End If
    End Sub

    Private Sub T5_TextChanged(sender As System.Object, e As System.EventArgs) Handles T5.TextChanged
        Edit_grid(T5.Text)
    End Sub

    Private Sub DgId_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgId.CellClick
        If e.RowIndex >= 0 Then
            idToken.Value = Val(DgId.Rows(e.RowIndex).Cells(0).Value)
        End If
    End Sub
End Class