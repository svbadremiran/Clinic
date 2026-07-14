Imports DevComponents.DotNetBar

Public Class SelectBimarName
    Dim CanEdit As Boolean = False
    Private Sub SelectBimarName_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateGrid("")

    End Sub
    Sub UpdateGrid(ByVal s As String)
        asli.Mizan(Me)
        CanEdit = False
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        s = s.Trim
        Dim f As IQueryable(Of ListDaroo) = db.ListDaroos.OrderBy(Function(p) p.Name)
        If s.Trim <> "" Then
            f = db.ListDaroos.Where(Function(p) p.Name.Contains(s)).OrderBy(Function(p) p.Name)
        End If
        With DataGridViewX1
            .Rows.Clear()
            For Each g As ListDaroo In f
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(1).Value = g.Name
                    .Cells(1).ToolTipText = g.id
                    .Cells(2).Value = g.Olaviyyat
                    If ListNames.Text.Contains(g.Name) Then
                        .Cells(0).Style.BackColor = Color.Green
                    Else
                        .Cells(0).Style.BackColor = Color.White
                    End If
                End With
            Next
        End With
        If DataGridViewX1.Rows.Count = 0 Then
            ButtonX2.Enabled = True
        Else
            ButtonX2.Enabled = False
        End If
        CanEdit = True

    End Sub

    Private Sub TextBoxX1_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX1.TextChanged
        UpdateGrid(TextBoxX1.Text)
    End Sub

    Private Sub DataGridViewX1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewX1.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 1 Then

            With DataGridViewX1.Rows(e.RowIndex)
                If .Cells(0).Style.BackColor = Color.Green Then
                    .Cells(0).Style.BackColor = Color.White
                    ListNames.Text = ListNames.Text.Replace("  " & DataGridViewX1.Rows(e.RowIndex).Cells(1).Value, "")
                Else
                    .Cells(0).Style.BackColor = Color.Green
                    ListNames.Text &= "  " & DataGridViewX1.Rows(e.RowIndex).Cells(1).Value
                End If
            End With
        Else
            If e.RowIndex >= 0 And e.ColumnIndex = 3 Then
                MessageBoxEx.EnableGlass = False
                MessageBoxEx.TextMarkupEnabled = True
                If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("آیا برای حذف داروی " & DataGridViewX1.Rows(e.RowIndex).Cells(1).Value & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then
                    Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
                    db.ListDaroos.DeleteOnSubmit(db.ListDaroos.Single(Function(p) p.id = Val(DataGridViewX1.Rows(e.RowIndex).Cells(1).ToolTipText)))
                    db.SubmitChanges()
                    UpdateGrid("")
                End If
            End If
        End If

    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        FactorsForm.tozihat.Text = ListNames.Text
        Me.Close()
        FactorsForm.Visible = True
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        ButtonX2.Enabled = False
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim m As ListDaroo = New ListDaroo
        If db.ListDaroos.Count = 0 Then
            m.id = 1000
        Else
            m.id = db.ListDaroos.Select(Function(p) p.id).Max + 1
        End If
        m.Olaviyyat = 1
        m.Name = TextBoxX1.Text.Trim
        db.ListDaroos.InsertOnSubmit(m)
        db.SubmitChanges()
        ListNames.Text &= "  " & m.Name
        UpdateGrid("")
    End Sub

    Private Sub DataGridViewX1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewX1.CellValueChanged
        If e.RowIndex >= 0 And e.ColumnIndex = 2 And CanEdit Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim l As ListDaroo = db.ListDaroos.Single(Function(p) p.id = Val(DataGridViewX1.Rows(e.RowIndex).Cells(1).ToolTipText))
            l.Olaviyyat = Val(DataGridViewX1.Rows(e.RowIndex).Cells(2).Value)
            db.SubmitChanges()
        End If
    End Sub
End Class