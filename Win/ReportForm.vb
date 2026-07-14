Imports mCore

Public Class ReportForm
    Dim FarsiCalendar1, FarsiCalendar2 As Atf.UI.DateTimeSelector
    Private Sub ReportForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        Asli.SetDefaultPersianCalander(FarsiCalendar1, Now, GroupPanel1, New Point(541, 7), 118)
        Asli.SetDefaultPersianCalander(FarsiCalendar2, Now, GroupPanel1, New Point(274, 7), 118)
        Me.Size = New Size(Asli.Width - 10 - Asli.ExpandablePanel1.Width, Asli.mn.Location.Y - Asli.ribb.Height - 10)
        MainReportGrid.Location = New Point(Me.Width - MainReportGrid.Width, 5)
        GroupPanel1.Location = New Point((MainReportGrid.Location.X - GroupPanel1.Width) / 2, (PreviewControl1.Location.Y - GroupPanel1.Height) / 2)

        PreviewControl1.Width = Me.Width - 5 - MainReportGrid.Width
        Asli.MizanM(Me)
        PreviewControl1.Height = Me.Height - PreviewControl1.Location.Y
        PreviewControl1.UIStyle = FastReport.Utils.UIStyle.Office2007Blue
        ButtonX3.Location = New Point(MainReportGrid.Location.X, Me.Height - 5 - ButtonX1.Height)
        MainReportGrid.Height = ButtonX3.Location.Y - 5 - MainReportGrid.Location.Y
        With MainReportGrid
            .Rows.Add(9)
            .Rows(0).Cells(0).Value = " برنامه ماهانه به تفکیک روز"
            .Rows(1).Cells(0).Value = " برنامه ماهانه به تفکیک کادر"
            .Rows(2).Cells(0).Value = "فیش حقوقی"
            .Rows(3).Cells(0).Value = "ریز عملیات شیفت"
            .Rows(4).Cells(0).Value = "وضعیت شیفت"
            .Rows(5).Cells(0).Value = "گزارش به تفکیک گروه خدمات"
            .Rows(6).Cells(0).Value = "وضعیت کارکرد شیفت ها"
            .Rows(7).Cells(0).Value = "وضعیت درآمدی شیفت ها"
            .Rows(8).Cells(0).Value = "وضعیت بیمه ای شیفت ها"
        End With


    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub
    Sub FillBrMahaneh()
        Dim db As New MyDBDataContext(Asli.st)
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)

        db.TempBrMahanehs.DeleteAllOnSubmit(db.TempBrMahanehs)
        db.SubmitChanges()
        For Each tarikh As String In db.BarnamehMahanehs.Where(Function(p) p.tarikh >= perDate1 And p.tarikh <= perDate2).Select(Function(p) p.tarikh).Distinct
            For Each k As Semat In db.Semats.OrderBy(Function(p) p.id)
                Dim i As Integer = 1
                Dim mm As New TempBrMahaneh With {
                    .id = db.TempBrMahanehs.Count + 1,
                    .tarikh = tarikh,
                    .semat = k.name
                }

                For Each s As Shift In db.Shifts.OrderBy(Function(p) p.id)
                    If i = 1 Then

                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).Count > 0 Then
                            Dim kk As Integer = db.BarnamehMahanehs.Single(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).KadrId
                            mm.shift1 = db.MemberDarmanghahs.Single(Function(p) p.id = kk).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = kk).name
                        Else
                            mm.shift1 = "---"
                        End If
                    End If
                    If i = 2 Then
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).Count > 0 Then
                            Dim kk As Integer = db.BarnamehMahanehs.Single(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).KadrId
                            mm.shift = db.MemberDarmanghahs.Single(Function(p) p.id = kk).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = kk).name
                        Else
                            mm.shift = "---"
                        End If
                    End If
                    If i = 3 Then
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).Count > 0 Then
                            Dim kk As Integer = db.BarnamehMahanehs.Single(Function(p) p.tarikh = tarikh And p.ShoglId = k.id And p.shift = s.id).KadrId
                            mm.shift3 = db.MemberDarmanghahs.Single(Function(p) p.id = kk).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = kk).name
                        Else
                            mm.shift3 = "---"
                        End If


                    End If
                    i += 1
                Next
                db.TempBrMahanehs.InsertOnSubmit(mm)
                db.SubmitChanges()
            Next
        Next
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        If MainReportGrid.SelectedCells.Count > 0 Then
            If MainReportGrid.SelectedRows(0).Index = 0 Then

                FillBrMahaneh()

            Else
                If MainReportGrid.SelectedRows(0).Index = 1 Then
                    FillBrMahanehKadr()

                Else
                    If MainReportGrid.SelectedRows(0).Index = 2 Then
                        FillFishes()
                    Else
                        If MainReportGrid.SelectedRows(0).Index = 3 Then
                            ShiftVaz()
                        Else
                            If MainReportGrid.SelectedRows(0).Index = 4 Then
                                FindRiz()
                            Else
                                If MainReportGrid.SelectedRows(0).Index = 5 Then
                                    FindTypeRiz()
                                Else
                                    If MainReportGrid.SelectedRows(0).Index = 6 Then
                                        FindPersonRiz()
                                    Else
                                        If MainReportGrid.SelectedRows(0).Index = 7 Then
                                            FindBimeh()
                                        Else
                                            If MainReportGrid.SelectedRows(0).Index = 8 Then
                                                FindBimeh()
                                            Else

                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            ShowREport()
        Else
            Asli.mn.Text = "نوع گزارش انتخاب نشده است"
        End If

    End Sub

    Private Sub FindBimeh()

    End Sub

    Sub FillBrMahanehKadr()
        Dim db As New MyDBDataContext(asli.st)
        db.TempBrKadrs.DeleteAllOnSubmit(db.TempBrKadrs)
        db.SubmitChanges()
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        For Each tarikh As String In db.BarnamehMahanehs.Where(Function(p) p.tarikh >= perDate1 And p.tarikh <= perDate2).Select(Function(p) p.tarikh).Distinct
            For Each k As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) db.BarnamehMahanehs.Where(Function(pp) pp.KadrId = p.id).Count > 0).OrderBy(Function(p) p.id)
                Dim i As Integer = 1
                Dim mm As New TempBrKadr With {
                    .id = db.TempBrKadrs.Count + 1,
                    .tarikh = tarikh,
                    .memberN = k.name & "-" & k.family
                }

                For Each s As Shift In db.Shifts.OrderBy(Function(p) p.id)
                    If i = 1 Then
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Count > 0 Then
                            For Each x As Integer In db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Select(Function(p) p.ShoglId).Distinct.ToList
                                mm.shift1 &= "-" & db.Semats.Single(Function(p) p.id = x).name
                            Next
                            mm.shift1 = mm.shift1.Remove(0, 1)
                        Else
                            mm.shift1 = "---"
                        End If
                    End If
                    If i = 2 Then
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Count > 0 Then
                            For Each x As Integer In db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Select(Function(p) p.ShoglId).Distinct.ToList
                                mm.shift2 &= "-" & db.Semats.Single(Function(p) p.id = x).name
                            Next
                            mm.shift2 = mm.shift2.Remove(0, 1)
                        Else
                            mm.shift2 = "---"
                        End If
                    End If
                    If i = 3 Then
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Count > 0 Then
                            For Each x As Integer In db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.KadrId = k.id And p.shift = s.id).Select(Function(p) p.ShoglId).Distinct.ToList
                                mm.shift3 &= "-" & db.Semats.Single(Function(p) p.id = x).name
                            Next
                            mm.shift3 = mm.shift3.Remove(0, 1)
                        Else
                            mm.shift3 = "---"
                        End If
                    End If
                    i += 1
                Next
                db.TempBrKadrs.InsertOnSubmit(mm)
                db.SubmitChanges()
            Next
        Next
    End Sub
    Sub FillFishes1()
        Dim db As New MyDBDataContext(asli.st)
        db.TempFishes.DeleteAllOnSubmit(db.TempFishes)
        db.SubmitChanges()
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        Dim lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2).Select(Function(p) p.PrId).Distinct.ToList
        lst = lst.Distinct.ToList
        For Each f As Integer In lst
            Dim tt As New TempFish
            If db.TempFishes.Count > 0 Then
                tt.id = db.TempFishes.Select(Function(p) p.id).Max + 1
            Else
                tt.id = 1
            End If
            tt.Kadr = db.MemberDarmanghahs.Single(Function(p) p.id = f).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = f).name
            tt.ValMot = 0
            If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh >= perDate1 And p.Factor.FactorGroup.Tarikh <= perDate2 And p.MemberId = f).Count > 0 Then
                tt.ValMot += db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh >= perDate1 And p.Factor.FactorGroup.Tarikh <= perDate2 And p.MemberId = f).Select(Function(P) P.Val).Sum()
            End If
            tt.ValSabet = 0
            If db.Hozors.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2 And p.PrId = f).Count > 0 Then
                tt.ValSabet = db.Hozors.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2 And p.PrId = f).Select(Function(p) p.Val).Sum
            End If
            db.TempFishes.InsertOnSubmit(tt)
            db.SubmitChanges()
        Next
    End Sub
    Sub FillFishes()
        Dim db As New MyDBDataContext(Asli.st)
        db.TempFishes.DeleteAllOnSubmit(db.TempFishes)
        db.SubmitChanges()
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        Dim lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2).Select(Function(p) p.PrId).Distinct.ToList
        lst = lst.Distinct.ToList
        For Each f As Integer In lst
            Dim current As TempKarkard = FindPersonKarkard(perDate1, perDate2, f)
            Dim tt As New TempFish
            If db.TempFishes.Count > 0 Then
                tt.id = db.TempFishes.Select(Function(p) p.id).Max + 1
            Else
                tt.id = 1
            End If
            tt.Kadr = db.MemberDarmanghahs.Single(Function(p) p.id = f).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = f).name
            tt.ValMot = current.Karkard
            tt.ValSabet = If(current.Base = 0, current.Sabet, current.Base)
            db.TempFishes.InsertOnSubmit(tt)
            db.SubmitChanges()
        Next
    End Sub
    Sub ShowREport()
        Dim rp As New FastReport.Report
        If MainReportGrid.SelectedRows(0).Index = 0 Then
            rp.Load(Asli.add & "\DB\Need\ShBrMonthly.frx")
        Else
            If MainReportGrid.SelectedRows(0).Index = 1 Then
                rp.Load(Asli.add & "\DB\Need\ShBrMember.frx")
            Else
                If MainReportGrid.SelectedRows(0).Index = 2 Then
                    rp.Load(Asli.add & "\DB\Need\ShBrKadrFish.frx")
                Else
                    If MainReportGrid.SelectedRows(0).Index = 3 Then
                        rp.Load(Asli.add & "\DB\Need\ShShiftDtl.frx")
                    Else
                        If MainReportGrid.SelectedRows(0).Index = 4 Then
                            rp.Load(Asli.add & "\DB\Need\ShRiz.frx")
                        Else
                            If MainReportGrid.SelectedRows(0).Index = 5 Then
                                rp.Load(Asli.add & "\DB\Need\ShTypeRiz.frx")
                            Else
                                If MainReportGrid.SelectedRows(0).Index = 6 Then
                                    rp.Load(Asli.add & "\DB\Need\ShPersonRiz.frx")
                                Else
                                    If MainReportGrid.SelectedRows(0).Index = 7 Then
                                        rp.Load(Asli.add & "\DB\Need\ShDaramad.frx")
                                    Else
                                        If MainReportGrid.SelectedRows(0).Index = 8 Then
                                            rp.Load(Asli.add & "\DB\Need\Bimeh.frx")
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        rp.SetParameterValue("Tarikh1", perDate1)
        rp.SetParameterValue("Tarikh2", perDate2)
        rp.SetParameterValue("Zaman", Now.Hour.ToString("D2") & ":" & Now.Minute.ToString("D2"))
        rp.SetParameterValue("Tarikh", Asli.FindPersianDAte(Now))
        rp.SetParameterValue("ConStr", Asli.st)
        rp.SetParameterValue("Name", My.Resources.ResourceManager.GetString($"{Asli.ClinicName}Name"))
        Dim sss As String = Asli.st
        If PreviewControl1.Report Is Nothing = False Then
            PreviewControl1.ZoomPageWidth()
            PreviewControl1.Report.Delete()
        End If
        rp.Preview = PreviewControl1
        rp.Show()
    End Sub
    Public Sub ShiftVaz()
        Dim db As New MyDBDataContext(Asli.st)
        db.TempShiftVazs.DeleteAllOnSubmit(db.TempShiftVazs)
        db.SubmitChanges()
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)

        For Each f As Factor In db.Factors.Where(Function(p) p.FactorGroup.Tarikh >= perDate1 And p.FactorGroup.Tarikh <= perDate2).OrderBy(Function(p) p.id)
            Dim m As New TempShiftVaz
            If db.TempShiftVazs.Count > 0 Then
                m.id = db.TempShiftVazs.Select(Function(p) p.id).Max + 1
            Else
                m.id = 1000
            End If
            m.Tarikh_Shift = f.FactorGroup.Tarikh & "_" & db.Shifts.Single(Function(p) p.id = f.FactorGroup.shift).name
            m.Bimeh = db.Bimehs.Single(Function(p) p.id = f.BimehId).name
            Dim sV As String = "خانم "
            If f.FactorGroup.sex = 1 Then
                sV = "آقای "
            Else
                If f.FactorGroup.sex = 2 Then
                    sV = "کودک "
                End If
            End If

            m.Name = sV & f.FactorGroup.NameFamily
            m.WorkName = db.Works.Single(Function(p) p.id = f.Workid).Group.name & "-" & db.Works.Single(Function(p) p.id = f.Workid).name
            m.WorkVal = f.Pardakhti
            m.WorkVasayel = f.GeimatVasayel
            Dim i As Integer = 0
            For Each s As FactorSahm In f.FactorSahms
                If i = 0 Then
                    m.Semat1 = db.Semats.Single(Function(p) p.id = s.SematID).name
                    m.Sahm1 = s.Val
                Else
                    m.Semat2 = db.Semats.Single(Function(p) p.id = s.SematID).name
                    m.Sahm2 = s.Val
                End If
                i += 1
            Next
            If i = 1 Then
                m.Sahm2 = 0
                m.Semat2 = "---"
            End If
            If m.Semat1 Is Nothing Then
                m.Semat1 = ""
            End If
            If m.Semat2 Is Nothing Then
                m.Semat2 = ""
            End If
            db.TempShiftVazs.InsertOnSubmit(m)
            db.SubmitChanges()

        Next


    End Sub
    Private Sub MainReportGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles MainReportGrid.CellClick
        ButtonX3.Visible = False
        If e.RowIndex = 4 Then
            ButtonX3.Visible = True
        End If
    End Sub
    Private Sub ButtonX3_Click(sender As Object, e As EventArgs)
        Me.Visible = False
        RizShiftSetting.Show()
    End Sub
    Public Sub FindRiz()
        Dim sss As String = Asli.st
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        Dim db As New MyDBDataContext(sss)
        db.TempRizs.DeleteAllOnSubmit(db.TempRizs)
        db.SubmitChanges()
        db.TempValShifts.DeleteAllOnSubmit(db.TempValShifts)
        db.SubmitChanges()
        For Each m As FactorGroup In db.FactorGroups.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2).OrderBy(Function(p) p.id)
            Dim tp As New TempRiz
            If db.TempRizs.Count > 0 Then
                tp.id = db.TempRizs.Select(Function(p) p.id).Max + 1
            Else
                tp.id = 1
            End If
            Dim s As String = "آقای "
            If m.sex = 0 Then
                s = "خانم "
            Else
                If m.sex = 2 Then
                    s = "کودک "
                End If
            End If
            tp.NameBimar = s & m.NameFamily
            tp.Tarikh_Shift = m.Tarikh & "_" & db.Shifts.Single(Function(p) p.id = m.shift).name
            Dim smm As List(Of String) = db.BarnamehMahanehs.Where(Function(p) p.tarikh = m.Tarikh And p.shift = m.shift).OrderBy(Function(p) p.ShoglId).Select(Function(p) p.ShoglId.ToString & "_" & p.KadrId.ToString).Distinct.ToList
            Dim i As Integer = 0
            Dim id1 As Integer = 0
            Dim id2 As Integer = 0
            Dim id3 As Integer = 0
            For Each v As String In smm
                Dim d() As String = v.Split("_")

                If (i = 0) Then
                    tp.Semat1 = db.Semats.Single(Function(p) p.id = Val(d(0))).name
                    tp.Name1 = db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).name
                    id1 = Val(d(1))
                Else
                    If i = 1 Then
                        tp.Semat2 = db.Semats.Single(Function(p) p.id = Val(d(0))).name
                        tp.Name2 = db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).name
                        id2 = Val(d(1))
                    Else
                        If i = 2 Then
                            tp.Semat3 = db.Semats.Single(Function(p) p.id = Val(d(0))).name
                            tp.Name3 = db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = Val(d(1))).name
                            id3 = Val(d(1))
                        End If
                    End If
                End If

                i += 1
                If (i = 3) Then
                    Exit For
                End If

            Next
            tp.Tazrig = 0
            tp.Visit = 0
            tp.sahm1 = 0
            tp.sahm2 = 0
            tp.Vasayel = 0
            tp.Tozihat = ""
            tp.AmaliDr = 0
            tp.AmaliPr = 0
            tp.ValKart = 0
            tp.BimehVal = 0
            For Each f As Factor In m.Factors
                tp.Vasayel += f.GeimatVasayel
                tp.Tozihat &= "-" & f.tozihat
                Dim w As Work = db.Works.Single(Function(p) p.id = f.Workid)
                tp.sahm1 += f.FactorSahms.Where(Function(p) p.MemberId = id1).Select(Function(p) p.Val).Sum
                tp.ValKart += f.ValKarti
                tp.BimehVal += f.GeimatKasrBimeh
                tp.sahm2 += f.FactorSahms.Where(Function(p) p.MemberId = id2).Select(Function(p) p.Val).Sum
                If db.RizSettings.Single(Function(p) p.GroupId = w.GroupId).Type = 1 Then
                    tp.Visit += f.Pardakhti - f.GeimatVasayel
                Else
                    If db.RizSettings.Single(Function(p) p.GroupId = w.GroupId).Type = 2 Then
                        tp.Tazrig += f.Pardakhti - f.GeimatVasayel
                    Else
                        If db.RizSettings.Single(Function(p) p.GroupId = w.GroupId).Type = 3 Then
                            tp.AmaliDr += f.Pardakhti - f.GeimatVasayel
                        Else
                            If db.RizSettings.Single(Function(p) p.GroupId = w.GroupId).Type = 4 Then
                                tp.AmaliPr += f.Pardakhti - f.GeimatVasayel

                            End If
                        End If
                    End If
                End If
            Next
            If tp.Tozihat.Trim.Length > 0 Then
                tp.Tozihat = tp.Tozihat.Trim.Remove(0, 1)
            End If
            db.TempRizs.InsertOnSubmit(tp)
            db.SubmitChanges()

        Next

        If True Then
            For Each pm As String In db.FactorGroups.Where(Function(p) p.Tarikh >= perDate1 And p.Tarikh <= perDate2).OrderBy(Function(p) p.Tarikh).ThenBy(Function(p) p.shift).Select(Function(p) p.Tarikh & "_" & p.shift).Distinct
                Dim dd() As String = pm.Split("_")
                Dim Lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh = dd(0) And p.ShiftId = dd(1)).Select(Function(p) p.PrId).Distinct.ToList
                ' Lst.AddRange(db.BarnamehMahanehs.Where(Function(p) p.tarikh = dd(0) And p.shift = dd(1)).Select(Function(p) p.KadrId).Distinct)
                Lst = Lst.Distinct.ToList
                For i As Integer = 0 To Lst.Count - 1
                    Dim x As Integer = Lst(i)
                    Dim pp As New TempValShift
                    If db.TempValShifts.Count > 0 Then
                        pp.id = db.TempValShifts.Select(Function(p) p.id).Max + 1
                    Else
                        pp.id = 1
                    End If
                    Dim s As String = ""
                    For Each b As Member_Semat In db.Member_Semats.Where(Function(p) p.MemberID = x)
                        s &= "-" & b.Semat.name
                    Next
                    If s.Trim.Length > 0 Then
                        s = s.Remove(0, 1)
                    End If
                    pp.Semat = s
                    pp.Member = db.MemberDarmanghahs.Single(Function(p) p.id = x).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = x).name
                    If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.MemberId = x).Count > 0 Then
                        pp.Val = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.MemberId = x).Select(Function(p) p.Val).Sum.ToString("N0")
                    Else
                        pp.Val = 0
                    End If
                    Dim mm As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = x)
                    For Each ssss As Member_Semat In mm.Member_Semats
                        If db.ShiftSematVals.Where(Function(p) p.SematId = ssss.SematID And p.ShiftId = dd(1) And p.IsMashroot = True).Count > 0 Then
                            For Each sg As ShiftSematVal In db.ShiftSematVals.Where(Function(p) p.SematId = ssss.SematID And p.ShiftId = dd(1) And p.IsMashroot = True)
                                Dim sssas As Integer = 0
                                Dim amalidr As Integer = 0
                                If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Count > 0 Then
                                    sssas = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Select(Function(p) p.Val).Sum()
                                End If
                                If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3).Count > 0 Then
                                    amalidr = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dd(0) And p.Factor.FactorGroup.shift = dd(1) And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3).Select(Function(p) p.Val).Sum()
                                End If
                                If sssas < sg.ValSabet Then
                                    pp.Val = Convert.ToInt64(sg.ValSabet * db.Hozors.Single(Function(p) p.ShiftId = dd(1) And p.Tarikh = dd(0) And p.SematId = ssss.SematID And p.PrId = mm.id).ZamanLenghtPercent / 100)
                                Else
                                    pp.Val = sssas
                                End If
                                pp.Val += amalidr
                            Next
                        End If
                    Next
                    pp.ValSabet = 0
                    For Each bb As Hozor In db.Hozors.Where(Function(p) p.PrId = x And p.ShiftId = dd(1) And p.Tarikh = dd(0))
                        pp.ValSabet += bb.Val
                    Next
                    pp.Tarikh_Shift = dd(0) & "_" & db.Shifts.Single(Function(ppp) ppp.id = Val(dd(1))).name
                    db.TempValShifts.InsertOnSubmit(pp)
                    db.SubmitChanges()
                Next
            Next
        End If




    End Sub
    Public Sub FindTypeRiz()
        Dim sss As String = Asli.st
        Dim db As New MyDBDataContext(sss)
        db.TempGroups.DeleteAllOnSubmit(db.TempGroups)
        db.SubmitChanges()
        Dim dt1 As DateTime = FarsiCalendar1.Value
        Dim timeSpan As New TimeSpan
        Dim dtPer As String = Asli.FindPersianDAte(dt1)

        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)

        While (dtPer <= perDate2)
            For Each shift As Shift In db.Shifts
                For Each kh As Group In db.Groups
                    If db.Factors.Any(Function(p) p.FactorGroup.Tarikh = dtPer And p.FactorGroup.shift = shift.id And p.Work.GroupId = kh.id) Then


                        Dim tp As New TempGroup With {
                        .id = Guid.NewGuid,
                        .shift = shift.name,
                        .tarkh = dtPer,
                        .groupName = kh.name
                    }
                        If (db.Factors.Where(Function(p) p.FactorGroup.Tarikh = dtPer And p.FactorGroup.shift = shift.id And p.Work.GroupId = kh.id).Count() > 0) Then
                            tp.All = db.Factors.Where(Function(p) p.FactorGroup.Tarikh = dtPer And p.FactorGroup.shift = shift.id And p.Work.GroupId = kh.id).Select(Function(p) p.Pardakhti).Sum()
                            tp.Sahm = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shift.id And p.Factor.Work.GroupId = kh.id).Select(Function(p) p.Val).Sum()
                            tp.Baghi = tp.All - tp.Sahm
                        Else
                            tp.All = 0
                            tp.Baghi = 0
                            tp.Sahm = 0
                        End If
                        db.TempGroups.InsertOnSubmit(tp)
                        db.SubmitChanges()
                    End If
                Next
            Next
            dt1 = dt1.AddDays(1)
            dtPer = Asli.FindPersianDAte(dt1)
        End While
    End Sub
    Public Sub FindPersonRiz()
        Dim sss As String = Asli.st
        Dim db As New MyDBDataContext(sss)

        Asli.Upd("delete from TempKarkard")
        Dim dt1 As Date = FarsiCalendar1.Value
        Dim timeSpan As New TimeSpan
        Dim dtPer As String = Asli.FindPersianDAte(dt1)
        Dim perDate1 As String = Asli.FindPersianDAte(FarsiCalendar1.Value)
        Dim perDate2 As String = Asli.FindPersianDAte(FarsiCalendar2.Value)
        While (dtPer <= perDate2)
            For Each shift As Shift In db.Shifts
                Dim Lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh = dtPer And p.ShiftId = shift.id).Select(Function(p) p.PrId).Distinct.ToList
                Lst = Lst.Distinct.ToList
                For i As Integer = 0 To Lst.Count - 1
                    Dim x As Integer = Lst(i)
                    Dim hr As Hozor = db.Hozors.First(Function(p) p.Tarikh = dtPer And p.ShiftId = shift.id And p.PrId = x)
                    Dim mem As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = x)
                    Dim tmp As New TempKarkard With {
                        .id = Guid.NewGuid,
                        .nameFamily = mem.name & " " & mem.family & " (" + hr.ZamanBegin & "-" & hr.ZamanEnd + ")",
                        .Shift = shift.name,
                        .Tarikh = dtPer,
                        .Sabet = db.Hozors.Where(Function(p) p.PrId = x And p.Tarikh = dtPer And p.ShiftId = shift.id).Select(Function(p) p.Val).Sum,
                        .Karkard = 0
                    }
                    Dim kar As TempKarkard = FindPersonKarkard(dtPer, shift.id, x)
                    tmp.Karkard = kar.Karkard
                    tmp.Base = kar.Base
                    tmp.Sabet = kar.Sabet
                    tmp.Pardakh = tmp.Karkard + tmp.Sabet + tmp.Sabet
                    db.TempKarkards.InsertOnSubmit(tmp)
                    db.SubmitChanges()
                Next
            Next
            dt1 = dt1.AddDays(1)
            dtPer = asli.FindPersianDAte(dt1)
        End While
    End Sub
    Public Function FindPersonKarkard(ByVal dtB As String, ByVal dtE As String, ByVal prId As Integer) As TempKarkard
        Dim sss As String = asli.st
        Dim db As New MyDBDataContext(sss)
        Dim Lst As List(Of Hozor) = db.Hozors.Where(Function(p) p.Tarikh >= dtB And p.Tarikh <= dtE And p.PrId = prId).ToList
        Dim data As New List(Of TempKarkard)
        For Each item As Hozor In Lst
            Dim ans As TempKarkard = FindStatus(item.Tarikh, item.ShiftId, item.SematId, prId)
            If ans IsNot Nothing Then
                data.Add(ans)
            End If
        Next
        If (data.Count > 0 And data.Any(Function(p) p.Base > 0)) Then

            For Each item As TempKarkard In data.Where(Function(p) p.Base > 0).ToList()
                item.Karkard = 0
            Next

        End If
        Dim all As New TempKarkard With {
            .Base = If(data.Any, data.Select(Function(p) p.Base).Sum, 0),
            .id = Guid.NewGuid,
            .Karkard = If(data.Any, data.Select(Function(p) p.Karkard).Sum, 0),
            .nameFamily = prId,
            .Pardakh = If(data.Any, data.Select(Function(p) p.Pardakh).Sum, 0),
            .Sabet = If(data.Any, data.Select(Function(p) p.Sabet).Sum, 0),
            .Shift = 0,
            .Tarikh = "111"
            }
        Return all
    End Function
    Public Function FindPersonKarkard(ByVal dtB As String, ByVal shiftId As Integer, ByVal prId As Integer) As TempKarkard
        Dim sss As String = asli.st
        Dim db As New MyDBDataContext(sss)
        Dim Lst As List(Of Hozor) = db.Hozors.Where(Function(p) p.Tarikh = dtB And p.ShiftId = shiftId And p.PrId = prId).ToList
        Dim data As New List(Of TempKarkard)
        For Each item As Hozor In Lst
            Dim ans As TempKarkard = FindStatus(item.Tarikh, item.ShiftId, item.SematId, prId)
            If ans IsNot Nothing Then
                data.Add(ans)
            End If
        Next
        If (data.Count > 0 And data.Any(Function(p) p.Base > 0)) Then

            For Each item As TempKarkard In data
                item.Karkard = 0
            Next

        End If
        Dim all As New TempKarkard With {
            .Base = If(data.Any, data.Select(Function(p) p.Base).Sum, 0),
            .id = Guid.NewGuid,
            .Karkard = If(data.Any, data.Select(Function(p) p.Karkard).Sum, 0),
            .nameFamily = prId,
            .Pardakh = If(data.Any, data.Select(Function(p) p.Pardakh).Sum, 0),
            .Sabet = If(data.Any, data.Select(Function(p) p.Sabet).Sum, 0),
            .Shift = 0,
            .Tarikh = "111"
            }
        Return all
    End Function
    Public Function FindStatus(ByVal dtPer As String, ByVal shiftId As Integer, ByVal sematId As Integer, ByVal personId As Integer) As TempKarkard
        Dim sss As String = asli.st
        Dim db As New MyDBDataContext(sss)

        Dim x As Integer = personId
        Dim hr As Hozor = db.Hozors.First(Function(p) p.Tarikh = dtPer And p.ShiftId = shiftId And p.PrId = x)
        Dim mem As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = x)
        Dim tmp As New TempKarkard With {
                .id = Guid.NewGuid,
                .nameFamily = personId.ToString,
                .Shift = shiftId,
                .Tarikh = dtPer,
                .Sabet = db.Hozors.Where(Function(p) p.PrId = x And p.Tarikh = dtPer And p.ShiftId = shiftId And p.SematId = sematId).Select(Function(p) p.Val).Sum,
                .Karkard = 0
            }
        Dim visit As Integer = 0
        If db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3 And p.MemberId = x).Count > 0 Then
            tmp.Karkard += db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3 And p.MemberId = x).Select(Function(p) p.Val).Sum()
            visit = tmp.Karkard
        Else
            tmp.Karkard += 0

        End If
        If db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Count > 0 Then
            tmp.Karkard += db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Select(Function(p) p.Val).Sum()

        Else
            tmp.Karkard += 0

        End If
        Dim valBase = 0
        If db.ShiftSematVals.Where(Function(p) p.SematId = sematId And p.ShiftId = shiftId And p.IsMashroot = True).Count > 0 Then
            For Each sg As ShiftSematVal In db.ShiftSematVals.Where(Function(p) p.SematId = sematId And p.ShiftId = shiftId And p.IsMashroot = True)
                Dim sssas As Integer = 0
                If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And p.SematID = sematId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Count > 0 Then
                    sssas = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And p.SematID = sematId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Select(Function(p) p.Val).Sum()
                End If
                If db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Count > 0 Then
                    sssas += db.FactorSahms.Where(Function(p) p.SematID = sematId And p.Factor.FactorGroup.Tarikh = dtPer And p.Factor.FactorGroup.shift = shiftId And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Select(Function(p) p.Val).Sum()
                End If
                If sssas < sg.ValSabet Then
                    valBase = Convert.ToInt64(sg.ValSabet * db.Hozors.Single(Function(p) p.ShiftId = shiftId And p.Tarikh = dtPer And p.SematId = sematId And p.PrId = mem.id).ZamanLenghtPercent / 100)
                End If
            Next
        End If

        tmp.Base = valBase
        tmp.Pardakh = tmp.Sabet
        If (tmp.Karkard > valBase) Then
            tmp.Pardakh += tmp.Karkard
        Else
            tmp.Pardakh = valBase
        End If
        Return tmp


        Return Nothing
    End Function
End Class