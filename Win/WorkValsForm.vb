Public Class WorkValsForm
    Public flag As Boolean = False
    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub

    Private Sub WorkValsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        flag = False
        ComboBoxEx1.Items.Clear()
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        For Each m As Group In db.Groups.OrderBy(Function(p) p.name)
            ComboBoxEx1.Items.Add(m.name)
        Next
    End Sub

    Private Sub ComboBoxEx1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEx1.SelectedIndexChanged
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim m As Group = db.Groups.Where(Function(p) p.name = ComboBoxEx1.SelectedItem.ToString).ToList(0)
        flag = False
        grid1.Rows.Clear()
        Dim i As Integer = 0
        For Each p As Work In m.Works.OrderBy(Function(pp) pp.name)
            With grid1
                .Rows.Add(1)
                .Rows(i).Cells(0).Value = p.name
                .Rows(i).Cells(0).ToolTipText = p.id
            End With
            i += 1
        Next
        flag = True
    End Sub

    Private Sub grid1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grid1.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Kod.Text = grid1.Rows(e.RowIndex).Cells(0).ToolTipText.ToString
        End If
    End Sub

    Private Sub Kod_TextChanged(sender As Object, e As EventArgs) Handles Kod.TextChanged
        flag = False
        OnvanTxt.Text = ""
        '  geimat.Value = 0
        grid2.Rows.Clear()
        If Kod.Text <> "" Then
            Button1.Enabled = True
            Dim w As Integer = Val(Kod.Text)
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            OnvanTxt.Text = db.Works.Where(Function(p) p.id = w).ToList(0).name
            ' geimat.Value = db.Works.Where(Function(p) p.id = w).ToList(0).Geimat

            Dim i As Integer = 0
            For Each b As Bimeh In db.Bimehs.OrderBy(Function(p) p.name)
                With grid2
                    Dim val As WorkVal = New WorkVal
                    val = db.WorkVals.Single(Function(p) p.WorkId = w And p.BimehId = b.id)
                    .Rows.Add()
                    .Rows(i).Cells(0).Value = (i + 1).ToString
                    .Rows(i).Cells(0).ToolTipText = val.id
                    .Rows(i).Cells(1).Value = b.name
                    .Rows(i).Cells(2).Value = val.GKol
                    .Rows(i).Cells(3).Value = val.PersentKadr
                    .Rows(i).Cells(4).Value = val.PersentTakhfif
                    .Rows(i).Cells(5).Value = val.Geimat
                    '  .Rows(i).Cells(4).Value = val.PersentPardakht
                    i += 1
                End With
            Next
        Else
            Button1.Enabled = False
        End If
        flag = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Wid As Integer = Val(Kod.Text)
        Kod.Text = ""
        Kod.Text = Wid.ToString
    End Sub

    Private Sub grid2_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles grid2.CellValueChanged
        If flag Then
            If e.RowIndex >= 0 Then
                If e.ColumnIndex = 4 Then
                    grid2.Rows(e.RowIndex).Cells(5).Value = Convert.ToInt64((100 - Val(grid2.Rows(e.RowIndex).Cells(4).Value))) / 100 * Val(grid2.Rows(e.RowIndex).Cells(2).Value)
                End If
                Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
                Dim nn As WorkVal = db.WorkVals.Single(Function(p) p.id = Val(grid2.Rows(e.RowIndex).Cells(0).ToolTipText))
                nn.GKol = Val(grid2.Rows(e.RowIndex).Cells(2).Value)
                nn.PersentKadr = Val(grid2.Rows(e.RowIndex).Cells(3).Value)
                nn.Geimat = Val(grid2.Rows(e.RowIndex).Cells(5).Value)
                nn.PersentTakhfif = Val(grid2.Rows(e.RowIndex).Cells(4).Value)
                db.SubmitChanges()
            End If
        End If


    End Sub

   
    Public Sub UpdateBimehWorks()
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        For Each b As Bimeh In db.Bimehs
            For Each w As Work In db.Works
                If db.WorkVals.Where(Function(p) p.BimehId = b.id And p.WorkId = w.id).Count = 0 Then
                    Dim bb As New WorkVal
                    If db.WorkVals.Count = 0 Then
                        bb.id = 4001
                    Else
                        bb.id = db.WorkVals.Select(Function(p) p.id).Max + 1
                    End If
                    bb.BimehId = b.id
                    bb.WorkId = w.id
                    bb.PersentPardakht = 0
                    bb.PersentTakhfif = 0
                    bb.Geimat = w.Geimat
                    bb.PersentKadr = w.Geimat
                    bb.GKol = w.Geimat

                    db.WorkVals.InsertOnSubmit(bb)
                    db.SubmitChanges()
                Else
                    Dim pp As WorkVal = db.WorkVals.Where(Function(p) p.BimehId = b.id And p.WorkId = w.id).ToList(0)
                    If pp.GKol Is Nothing Then
                        Dim wp As Work = db.Works.Single(Function(p) p.id = pp.WorkId)
                        pp.GKol = wp.Geimat
                        pp.PersentKadr = wp.Geimat
                        db.SubmitChanges()
                    End If
                End If
            Next
        Next
    End Sub
End Class