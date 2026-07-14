Public Class RizShiftSetting

    Private Sub RizShiftSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        For Each m As Group In db.Groups
            grid1.Rows.Add(1)
            With grid1.Rows(grid1.Rows.Count - 1)
                .Cells(0).Value = m.name
                .Cells(0).ToolTipText = m.id
                .Cells(5).Value = "ثبت"
                If db.RizSettings.Where(Function(p) p.GroupId = m.id).Count > 0 Then
                    Dim rz As RizSetting = db.RizSettings.Single(Function(p) p.GroupId = m.id)
                    .Cells(rz.Type).Value = True
                Else
                    Dim rz As RizSetting = New RizSetting
                    If db.RizSettings.Count > 0 Then
                        rz.Id = db.RizSettings.Select(Function(p) p.Id).Max + 1
                    Else
                        rz.Id = 1001
                    End If
                    rz.GroupId = m.id
                    rz.Type = 1
                    db.RizSettings.InsertOnSubmit(rz)
                    db.SubmitChanges()
                    .Cells(1).Value = True
                End If
            End With
        Next
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        ReportForm.Visible = True
    End Sub

    Private Sub grid1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grid1.CellClick
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If e.RowIndex >= 0 And e.ColumnIndex = 5 Then
            Dim rz As RizSetting = db.RizSettings.Single(Function(p) p.GroupId = Val(grid1.Rows(e.RowIndex).Cells(0).ToolTipText))
            If grid1.Rows(e.RowIndex).Cells(1).Value = True Then
                rz.Type = 1
            Else
                If grid1.Rows(e.RowIndex).Cells(2).Value = True Then
                    rz.Type = 2
                Else
                    If grid1.Rows(e.RowIndex).Cells(3).Value = True Then
                        rz.Type = 3
                    Else
                        If grid1.Rows(e.RowIndex).Cells(4).Value = True Then
                            rz.Type = 4
                        End If
                    End If
                End If
            End If
            db.SubmitChanges()
        End If
        If e.RowIndex >= 0 And e.ColumnIndex = 1 Then
            grid1.Rows(e.RowIndex).Cells(1).Value = True
            grid1.Rows(e.RowIndex).Cells(2).Value = False
            grid1.Rows(e.RowIndex).Cells(3).Value = False
            grid1.Rows(e.RowIndex).Cells(4).Value = False
        End If
        If e.RowIndex >= 0 And e.ColumnIndex = 2 Then
            grid1.Rows(e.RowIndex).Cells(2).Value = True
            grid1.Rows(e.RowIndex).Cells(1).Value = False
            grid1.Rows(e.RowIndex).Cells(3).Value = False
            grid1.Rows(e.RowIndex).Cells(4).Value = False
        End If
        If e.RowIndex >= 0 And e.ColumnIndex = 3 Then
            grid1.Rows(e.RowIndex).Cells(2).Value = False
            grid1.Rows(e.RowIndex).Cells(1).Value = False
            grid1.Rows(e.RowIndex).Cells(3).Value = True
            grid1.Rows(e.RowIndex).Cells(4).Value = False
        End If
        If e.RowIndex >= 0 And e.ColumnIndex = 4 Then
            grid1.Rows(e.RowIndex).Cells(2).Value = False
            grid1.Rows(e.RowIndex).Cells(1).Value = False
            grid1.Rows(e.RowIndex).Cells(3).Value = False
            grid1.Rows(e.RowIndex).Cells(4).Value = True
        End If
    End Sub
End Class