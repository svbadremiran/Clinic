Public Class DarooWorkSelectForm
    Dim WorkID As Integer = 0
    Private Sub Grid1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid1.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            WorkID = Val(Grid1.Rows(e.RowIndex).Cells(0).ToolTipText)
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Grid2.Rows.Clear()
            For Each d As ListDaroo In db.ListDaroos
                With Grid2
                    .Rows.Add(1)
                    With Grid2.Rows(Grid2.Rows.Count - 1)
                        .Cells(0).Value = d.Name
                        .Cells(0).ToolTipText = d.id
                        If db.WorkDaroos.Where(Function(p) p.DarooId = d.id And p.WorkId = WorkID).Count > 0 Then
                            .Cells(1).Value = True
                        End If
                    End With
                End With
            Next
        End If
    End Sub

    Private Sub DarooWorkSelectForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        For Each s As Group In db.Groups
            ComboBoxEx1.Items.Add(s.name.ToString.Trim)
        Next
        Grid2.Rows.Clear()
    End Sub

    Private Sub ComboBoxEx1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEx1.SelectedIndexChanged
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Grid1.Rows.Clear()

        For Each p As Work In db.Groups.Single(Function(pp) pp.name.Trim = ComboBoxEx1.SelectedItem.ToString.Trim).Works
            With Grid1
                .Rows.Add(1)
                With .Rows(Grid1.Rows.Count - 1)
                    .Cells(0).Value = p.name
                    .Cells(0).ToolTipText = p.id
                End With
            End With
        Next
    End Sub

    Private Sub Grid2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 1 Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            If Grid2.Rows(e.RowIndex).Cells(1).Value = True Then
                Grid2.Rows(e.RowIndex).Cells(1).Value = False
                db.WorkDaroos.DeleteAllOnSubmit(db.WorkDaroos.Where(Function(p) p.DarooId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText) And p.WorkId = WorkID))
                db.SubmitChanges()
            Else
                Grid2.Rows(e.RowIndex).Cells(1).Value = True
                Dim l As WorkDaroo = New WorkDaroo
                l.WorkId = WorkID
                l.DarooId = Val(Grid2.Rows(e.RowIndex).Cells(0).ToolTipText)
                db.WorkDaroos.InsertOnSubmit(l)
                db.SubmitChanges()
            End If
        End If
    End Sub

    Private Sub ButtonX3_Click(sender As Object, e As EventArgs) Handles ButtonX3.Click
        Me.Close()
        FactorsForm.Visible = True
        FactorsForm.TabControl1.SelectedTab = FactorsForm.TabItem1
    End Sub
End Class