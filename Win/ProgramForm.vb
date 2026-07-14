Imports DevComponents.DotNetBar.Controls
Public Class ProgramForm
    Public FarsiCalendar1 As Atf.UI.DateTimeSelector
    Public FarsiCalendar2 As Atf.UI.DateTimeSelector
    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub

    Private Sub MonthlyProgramForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Size = New Size(Me.Width, asli.mn.Location.Y - asli.ribb.Height - 10)
        asli.Mizan(Me)
        DG.Columns.Add("Tarikh", "مورخه")
        DG.Columns.Add("Semat", "سمت")
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        For Each d As Shift In db.Shifts
            Dim cc As DataGridViewTextBoxColumn = New DataGridViewTextBoxColumn()
            cc.HeaderText = d.name
            cc.Width = 150
            DG.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {cc})
        Next

        Asli.SetDefaultPersianCalander(FarsiCalendar1, Now, Me, New Point(706, 46), 135)
        Asli.SetDefaultPersianCalander(FarsiCalendar2, Now, Me, New Point(416, 46), 135)
        DG.Columns(0).Width = DG.Columns(2).Width
        DG.Columns(1).Width = DG.Columns(2).Width - 70
        DG.Columns(0).ReadOnly = True
        DG.Columns(1).ReadOnly = True
        DG.Height = Me.Height - ButtonX2.Location.Y - ButtonX2.Height - 10
        ButtonX1.Location = New Point(10, DG.Location.Y + DG.Height - ButtonX1.Height)
        DK.Height = ButtonX1.Location.Y - 10 - DK.Location.Y
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click



        Dim tt As TimeSpan = (FarsiCalendar2.Value - FarsiCalendar1.Value)
        If tt.Days >= 0 Then
            ButtonX2.Enabled = False
            DG.Visible = True
            FarsiCalendar1.Enabled = False
            FarsiCalendar2.Enabled = False
            Dim d1 As Date = FarsiCalendar1.Value
            Dim d2 As Date = FarsiCalendar2.Value
            tt = d2 - d1
            Dim i As Integer = 0
            While (tt.Days >= 0)
                With DG
                    Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
                    For Each ss As Semat In db.Semats
                        .Rows.Add(1)
                        With .Rows(i)
                            .Cells(0).Value = asli.FindPersianDAte(d1) & " - " & asli.FindDayName(d1)
                            .Cells(0).ToolTipText = asli.FindPersianDAte(d1)
                            .Cells(1).Value = ss.name
                            .Cells(1).ToolTipText = ss.id
                            .Cells(0).Style.BackColor = Color.LightBlue
                            .Cells(1).Style.BackColor = Color.LightBlue
                            .Cells(0).Style.ForeColor = Color.Navy
                            .Cells(1).Style.ForeColor = Color.Navy
                            .Cells(0).Style.Font = New Font("Tahoma", 8, FontStyle.Bold)
                            .Cells(1).Style.Font = New Font("Tahoma", 8, FontStyle.Bold)
                            For j As Integer = 2 To DG.Columns.Count - 1
                                Dim sss As String = DG.Columns(j).HeaderText
                                If db.BarnamehMahanehs.Where(Function(p) p.tarikh = DG.Rows(i).Cells(0).ToolTipText.ToString And p.shift = db.Shifts.Single(Function(pp) pp.name = sss).id And p.ShoglId = Val(DG.Rows(i).Cells(1).ToolTipText)).Count > 0 Then
                                    Dim bar As BarnamehMahaneh = db.BarnamehMahanehs.Where(Function(p) p.tarikh = DG.Rows(i).Cells(0).ToolTipText.ToString And p.shift = db.Shifts.Single(Function(pp) pp.name = sss).id And p.ShoglId = Val(DG.Rows(i).Cells(1).ToolTipText)).ToList(0)
                                    DG.Rows(i).Cells(j).Value = db.MemberDarmanghahs.Single(Function(p) p.id = bar.KadrId).family & "-" & db.MemberDarmanghahs.Single(Function(pp) pp.id = bar.KadrId).name
                                    '     DG.Rows(i).Cells(j).ToolTipText = bar.AkharinTageerDahandeh
                                    DG.Rows(i).Cells(j).ToolTipText = db.MemberDarmanghahs.Single(Function(p) p.id = bar.KadrId).family & "-" & db.MemberDarmanghahs.Single(Function(pp) pp.id = bar.KadrId).id
                                    DG.Rows(i).Cells(j).Style.BackColor = Color.Pink
                                Else
                                    DG.Rows(i).Cells(j).Value = "---"
                                    DG.Rows(i).Cells(j).ToolTipText = "0"
                                End If
                            Next
                        End With
                        i += 1
                    Next
                End With
                DG.Rows.Add(1)
                For c As Integer = 0 To DG.Columns.Count - 1
                    DG.Rows(i).Cells(c).ReadOnly = True
                    DG.Rows(i).Cells(c).Style.BackColor = Color.Navy
                Next
                DG.Rows(i).Height = 12
                i += 1
                d1 = d1.AddDays(1)
                tt = d2 - d1
            End While


        Else
            DG.Visible = False
        End If
    End Sub

    Private Sub DG_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG.CellClick
        If e.ColumnIndex >= 2 Then
            DK.Rows.Clear()
            Dim i As Integer = 1
            DK.Rows.Add(1)
            With DK.Rows(0)
                .Cells(0).Value = "حذف از یرنامه"
                .Cells(0).ToolTipText = "0"
                .Cells(1).Value = "---"
            End With
            Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
            Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)

            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            For Each mm As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) p.Member_Semats.Where(Function(pp) pp.SematID = Val(DG.Rows(e.RowIndex).Cells(1).ToolTipText)).Count > 0 And p.ShowIt = True).OrderBy(Function(p) p.family).ThenBy(Function(P) P.name)
                With DK
                    .Rows.Add(1)
                    With .Rows(i)
                        .Cells(0).Value = mm.family + "-" + mm.name
                        .Cells(0).ToolTipText = mm.id
                        .Cells(1).Value = db.BarnamehMahanehs.Where(Function(p) p.tarikh >= perDate1 And p.tarikh <= perDate2 And p.KadrId = mm.id And p.ShoglId = Val(DG.Rows(e.RowIndex).Cells(1).ToolTipText)).Count.ToString
                        i += 1
                    End With
                End With
            Next
            LabelX3.Text = "لیست کادر موجود برای: " & DG.Rows(e.RowIndex).Cells(1).Value
            DK.Visible = True
        End If

    End Sub

    Private Sub DK_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DK.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim shiftId As Integer = db.Shifts.Single(Function(p) p.name = DG.Columns(DG.SelectedCells(0).ColumnIndex).HeaderText).id
            Dim Sematid As Integer = Val(DG.Rows(DG.SelectedCells(0).RowIndex).Cells(1).ToolTipText)
            Dim trkh As String = DG.Rows(DG.SelectedCells(0).RowIndex).Cells(0).ToolTipText
            Dim memberId As Integer = DK.Rows(e.RowIndex).Cells(0).ToolTipText
            With DG.SelectedCells(0)

                db.BarnamehMahanehs.DeleteAllOnSubmit(db.BarnamehMahanehs.Where(Function(p) p.tarikh = trkh And p.shift = shiftId And p.ShoglId = Sematid))
                db.SubmitChanges()
                If e.RowIndex > 0 Then
                    Dim bar As BarnamehMahaneh = New BarnamehMahaneh
                    If db.BarnamehMahanehs.Count > 0 Then
                        bar.id = db.BarnamehMahanehs.Select(Function(p) p.id).Max + 1
                    Else
                        bar.id = 800000
                    End If
                    bar.KadrId = memberId
                    bar.shift = shiftId
                    bar.ShoglId = Sematid
                    bar.tarikh = trkh
                    bar.AkharinTageerDahandeh = asli.CurentUser
                    db.BarnamehMahanehs.InsertOnSubmit(bar)
                    db.SubmitChanges()
                    .Value = DK.Rows(e.RowIndex).Cells(0).Value
                    '   .ToolTipText = asli.CurentUser
                    .ToolTipText = DK.Rows(e.RowIndex).Cells(0).ToolTipText
                    .Style.BackColor = Color.Pink
                Else
                    .Value = "---"
                    .ToolTipText = "0"
                    .Style.BackColor = Color.White
                End If

            End With
        End If
    End Sub

    Private Sub DK_VisibleChanged(sender As Object, e As EventArgs) Handles DK.VisibleChanged
        LabelX3.Visible = DK.Visible
    End Sub
End Class