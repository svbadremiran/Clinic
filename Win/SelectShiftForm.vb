Imports DevComponents.DotNetBar

Public Class SelectShiftForm
    Public DayDate, DayShift As String
    Dim FarsiCalendar1 As Atf.UI.DateTimeSelector
    Private Sub SelectShiftForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load




        Asli.SetDefaultPersianCalander(FarsiCalendar1, Asli.FindMiladiDate(Asli.ShiftTarikh), Me, New Point(152, 56), 223)
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Asli.Mizan(Me)
        ShiftGrid.Rows.Clear()
        For Each s As Shift In db.Shifts
            With ShiftGrid
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1).Cells(0)
                    .Value = s.name
                    .ToolTipText = s.id

                End With
            End With
        Next
    End Sub

    Private Sub ShiftGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles ShiftGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
            Dim flag As Boolean = True
            If asli.logi.dastrasi = 3 Then
                If Not (Asli.ShiftTarikh = perDate1 And Asli.ShiftID = Val(ShiftGrid.Rows(e.RowIndex).Cells(0).ToolTipText)) Then
                    Dim d As TimeSpan = Now - Asli.FindMiladiDate(perDate1).AddHours(Val(db.Shifts.Single(Function(p) p.id = Val(ShiftGrid.Rows(e.RowIndex).Cells(0).ToolTipText)).name.Split("-")(0).Split(":")(0)))
                    If d.TotalHours > 1 Then
                        flag = False
                    End If
                End If
            End If

            If flag Then
                HamkaranShift.Visible = True
                ButtonX1.Enabled = True
                DayDate = perDate1
                DayShift = ShiftGrid.Rows(e.RowIndex).Cells(0).ToolTipText
                HamkaranShift.Rows.Clear()
                For Each p As Semat In db.Semats
                    With HamkaranShift
                        .Rows.Add(1)
                        With .Rows(HamkaranShift.Rows.Count - 1)
                            .Cells(0).Value = p.name
                            .Cells(0).ToolTipText = p.id
                            Dim tarikh As String = DayDate
                            Dim shiftid As Integer = Val(DayShift)
                            Dim semat As Integer = p.id
                            Dim br As IQueryable(Of BarnamehMahaneh) = db.BarnamehMahanehs.Where(Function(pp) pp.shift = Val(DayShift) And pp.ShoglId = p.id And pp.tarikh = DayDate)
                            If br.Count > 0 Then
                                .Cells(1).ToolTipText = br.ToList(0).KadrId
                                .Cells(1).Value = db.MemberDarmanghahs.Single(Function(pp) pp.id = br.ToList(0).KadrId).family & " - " & db.MemberDarmanghahs.Single(Function(ppp) ppp.id = br.ToList(0).KadrId).name
                                .Cells(2).Value = "تغییر"
                                .Cells(2).ToolTipText = "2"
                            Else
                                .Cells(1).ToolTipText = "0"
                                .Cells(1).Value = "---"
                                .Cells(2).Value = "انتخاب"
                                .Cells(2).ToolTipText = "1"
                            End If
                        End With
                    End With
                Next
            Else
                MessageBoxEx.EnableGlass = False
                MessageBoxEx.TextMarkupEnabled = True
                If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & Asli.ReversString("شما اجازه تغییر کادر شیفت های گذشته را ندارید .") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.OK Then

                End If
            End If
        End If
    End Sub

    Private Sub HamkaranShift_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles HamkaranShift.CellClick
        TavizGrid.Rows.Clear()
        TavizGrid.Visible = False
        If e.RowIndex >= 0 And e.ColumnIndex = 2 Then
            Dim semat As Integer = Val(HamkaranShift.Rows(e.RowIndex).Cells(0).ToolTipText)
            Dim Member As Integer = Val(HamkaranShift.SelectedCells(1).ToolTipText)
            Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
            MemberReserv.Rows.Clear()
            For Each m As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) p.id <> Member And p.Member_Semats.Where(Function(pp) pp.SematID = semat And p.showit = True).Count > 0)
                With MemberReserv
                    .Rows.Add(1)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).ToolTipText = m.id
                        .Cells(0).Value = m.family + " - " + m.name
                        Dim ss As String = "ثبت"
                        If Val(HamkaranShift.Rows(HamkaranShift.SelectedCells(0).RowIndex).Cells(2).ToolTipText) = 2 Then
                            ss = "تعویض"
                        End If
                        .Cells(1).Value = ss
                    End With

                End With
            Next
            MemTxt.Visible = True
            MemberReserv.Visible = True
        End If
    End Sub
    Sub clear()
        MemberReserv.Rows.Clear()
        MemberReserv.Visible = False
        MemTxt.Visible = False
        TavizGrid.Rows.Clear()
        TavizGrid.Visible = False
        TavizTxt.Visible = False

    End Sub

    Private Sub MemberReserv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles MemberReserv.CellClick
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        If e.RowIndex >= 0 And e.ColumnIndex = 1 Then
            Dim x As Integer = Val(HamkaranShift.Rows(HamkaranShift.SelectedCells(0).RowIndex).Cells(2).ToolTipText)
            If x = 2 Then
                TavizGrid.Visible = True
                TavizTxt.Visible = True

                Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
                With TavizGrid
                    .Rows.Clear()
                    .Rows.Add(1)
                    .Rows(0).Cells(0).Value = "تغییر بدون تعویض شیفت"
                    .Rows(0).Cells(2).Value = "ثبت"
                    Dim sss As String = Asli.FindPersianDAte(Asli.FindMiladiDate(perDate1).AddDays(30))
                    For Each bb As BarnamehMahaneh In db.BarnamehMahanehs.Where(Function(p) ((p.tarikh = perDate1 And p.shift > Asli.ShiftID) Or (p.tarikh <= sss And p.tarikh > perDate1)) And p.KadrId = Val(MemberReserv.Rows(e.RowIndex).Cells(0).ToolTipText))
                        .Rows.Add(1)
                        With .Rows(.Rows.Count - 1)
                            .Cells(0).Value = bb.tarikh
                            .Cells(0).ToolTipText = bb.id
                            .Cells(1).Value = db.Shifts.Single(Function(pp) pp.id = bb.shift).name
                            .Cells(2).Value = "تعویض"
                        End With
                    Next

                End With
            Else
                TavizGrid.Visible = False
                TavizTxt.Visible = False
                Dim brm As BarnamehMahaneh = New BarnamehMahaneh
                Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
                If db.BarnamehMahanehs.Count > 0 Then
                    brm.id = db.BarnamehMahanehs.Select(Function(p) p.id).Max + 1
                Else
                    brm.id = 400000
                End If
                brm.KadrId = Val(MemberReserv.SelectedCells(0).ToolTipText)
                brm.shift = Val(ShiftGrid.SelectedCells(0).ToolTipText)
                brm.ShoglId = Val(HamkaranShift.Rows(HamkaranShift.SelectedCells(0).RowIndex).Cells(0).ToolTipText)
                brm.tarikh = perDate1
                db.BarnamehMahanehs.InsertOnSubmit(brm)
                db.SubmitChanges()
                clear()
                HamkaranShift.Rows.Clear()
                For Each p As Semat In db.Semats
                    With HamkaranShift
                        .Rows.Add(1)
                        With .Rows(HamkaranShift.Rows.Count - 1)
                            .Cells(0).Value = p.name
                            .Cells(0).ToolTipText = p.id
                            Dim tarikh As String = DayDate
                            Dim shiftid As Integer = Val(DayShift)
                            Dim semat As Integer = p.id
                            Dim br As IQueryable(Of BarnamehMahaneh) = db.BarnamehMahanehs.Where(Function(pp) pp.shift = Val(DayShift) And pp.ShoglId = p.id And pp.tarikh = DayDate)
                            If br.Count > 0 Then
                                .Cells(1).ToolTipText = br.ToList(0).KadrId
                                .Cells(1).Value = db.MemberDarmanghahs.Single(Function(pp) pp.id = br.ToList(0).KadrId).family & " - " & db.MemberDarmanghahs.Single(Function(ppp) ppp.id = br.ToList(0).KadrId).name
                                .Cells(2).Value = "تغییر"
                                .Cells(2).ToolTipText = "2"
                            Else
                                .Cells(1).ToolTipText = "0"
                                .Cells(1).Value = "---"
                                .Cells(2).Value = "انتخاب"
                                .Cells(2).ToolTipText = "1"
                            End If
                        End With
                    End With
                Next
            End If
        End If
    End Sub

    Private Sub TavizGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TavizGrid.CellClick
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)

        Dim brAsli As BarnamehMahaneh = db.BarnamehMahanehs.Single(Function(p) p.tarikh = perDate1 And (p.shift = ShiftGrid.SelectedCells(0).ToolTipText) And p.ShoglId = Val(HamkaranShift.Rows(HamkaranShift.SelectedCells(0).RowIndex).Cells(0).ToolTipText))
        If e.ColumnIndex > 0 Then
            If e.RowIndex > 0 Then
                Dim brTaviz As BarnamehMahaneh = db.BarnamehMahanehs.Single(Function(p) p.id = Val(TavizGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
                brTaviz.KadrId = Val(HamkaranShift.Rows(HamkaranShift.SelectedCells(0).RowIndex).Cells(1).ToolTipText)
                brAsli.KadrId = Val(MemberReserv.Rows(MemberReserv.SelectedCells(0).RowIndex).Cells(0).ToolTipText)
                brAsli.AkharinTageerDahandeh = asli.CurentUser
                brTaviz.AkharinTageerDahandeh = asli.CurentUser
                db.SubmitChanges()
            Else
                If e.RowIndex = 0 Then
                    brAsli.KadrId = Val(MemberReserv.Rows(MemberReserv.SelectedCells(0).RowIndex).Cells(0).ToolTipText)
                    brAsli.AkharinTageerDahandeh = asli.CurentUser
                    db.SubmitChanges()
                End If
            End If
            clear()
            HamkaranShift.Rows.Clear()
            For Each p As Semat In db.Semats
                With HamkaranShift
                    .Rows.Add(1)
                    With .Rows(HamkaranShift.Rows.Count - 1)
                        .Cells(0).Value = p.name
                        .Cells(0).ToolTipText = p.id
                        Dim tarikh As String = DayDate
                        Dim shiftid As Integer = Val(DayShift)
                        Dim semat As Integer = p.id
                        Dim br As IQueryable(Of BarnamehMahaneh) = db.BarnamehMahanehs.Where(Function(pp) pp.shift = Val(DayShift) And pp.ShoglId = p.id And pp.tarikh = DayDate)
                        If br.Count > 0 Then
                            .Cells(1).ToolTipText = br.ToList(0).KadrId
                            .Cells(1).Value = db.MemberDarmanghahs.Single(Function(pp) pp.id = br.ToList(0).KadrId).family & " - " & db.MemberDarmanghahs.Single(Function(ppp) ppp.id = br.ToList(0).KadrId).name
                            .Cells(2).Value = "تغییر"
                            .Cells(2).ToolTipText = "2"
                        Else
                            .Cells(1).ToolTipText = "0"
                            .Cells(1).Value = "---"
                            .Cells(2).Value = "انتخاب"
                            .Cells(2).ToolTipText = "1"
                        End If
                    End With
                End With
            Next
        End If
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If asli.logi.dastrasi = 3 Then
            Dim dt As DateTime = asli.FindMiladiDate(DayDate)
            Dim s() As String = db.Shifts.Single(Function(p) p.id = Val(DayShift)).name.Split("-")
            ' Dim ff As DateTime = Now.AddHours(14)
            dt = dt.AddHours(Val(s(0)))
            Dim t As TimeSpan = dt - Now
            If (t.Hours = 0 Or t.Hours = -1) And (Math.Abs(t.TotalDays) >= 0 And Math.Abs(t.TotalDays) < 1) Then
                asli.ShiftTarikh = DayDate
                Asli.ShiftID = Val(DayShift)
                UpdateAndExit()
            Else
                dt = asli.FindMiladiDate(DayDate).AddHours(Val(s(1)))
                t = dt - Now
                If (t.Hours = 0 Or t.Hours = 1) And (Math.Abs(t.TotalDays) >= 0 And Math.Abs(t.TotalDays) < 1) Then
                    asli.ShiftTarikh = DayDate
                    Asli.ShiftID = Val(DayShift)
                    UpdateAndExit()
                Else
                    MessageBoxEx.EnableGlass = False
                    MessageBoxEx.TextMarkupEnabled = True
                    If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString(" شیفت انتخاب شده صحیح نمی باشد و شیفت جاری انتخاب می گردد .") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.OK Then
                        DayDate = asli.ShiftTarikh
                        DayShift = Asli.ShiftID.ToString
                        UpdateAndExit()
                    End If
                    End If
            End If
        Else
           
                asli.ShiftTarikh = DayDate
                Asli.ShiftID = Val(DayShift)
                UpdateAndExit()
        End If
       

    End Sub
    Public Sub UpdateAndExit()
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        With asli.HamkaranShift
            .Rows.Clear()
            .Rows.Add(1)
            With .Rows(.Rows.Count - 1)
                .Cells(0).Value = DayDate & "-" & db.Shifts.Single(Function(p) p.id = Val(DayShift)).name
                .Cells(1).ToolTipText = 0
                .Cells(1).Value = "-"
            End With
            For Each pp As BarnamehMahaneh In db.BarnamehMahanehs.Where(Function(p) p.tarikh = DayDate And p.shift = Val(DayShift)).OrderBy(Function(p) p.ShoglId)
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = db.Semats.Single(Function(p) p.id = pp.ShoglId).name & ": " & db.MemberDarmanghahs.Where(Function(p) p.id = pp.KadrId).Select(Function(p) p.family & "-" & p.name).ToList(0)
                    .Cells(1).ToolTipText = pp.id
                    .Cells(1).Value = "حذف"
                End With
            Next
            asli.HamkaranShift.Visible = True
        End With

        Me.Close()
        asli.ribb.Enabled = True
    End Sub
    Public Function CheckShiftDate() As Boolean
        Dim BeginDate, EndDate As DateTime
        BeginDate = asli.FindMiladiDate(asli.FindPersianDAte(Now))
        EndDate = BeginDate
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim d() As String = db.Shifts.Single(Function(p) p.id = Asli.ShiftID).name.Split("-")
        Dim t1 As DateTime = Convert.ToDateTime(d(0))
        Dim t2 As DateTime = Convert.ToDateTime(d(1))
        If t1 > t2 And Now.Hour < 24 Then
            EndDate = EndDate.AddDays(1)
        Else
            If t1 > t2 And Now.Hour < 10 Then
                BeginDate = BeginDate.AddDays(-1)
            End If
        End If
        EndDate = EndDate + New TimeSpan(t2.Hour + 1, t2.Minute, 0)
        BeginDate = BeginDate + New TimeSpan(t1.Hour - 1, t1.Minute, 0)
        If Not (Now >= BeginDate And Now <= EndDate) Then
            MessageBoxEx.EnableGlass = False
            MessageBoxEx.TextMarkupEnabled = True
            If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("شیفت انتخاب شده صحیح نمی باشد.") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.OK Then
                Return False
            End If
            Return False
        Else
            Return True
        End If
    End Function
End Class