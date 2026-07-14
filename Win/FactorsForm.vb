Imports AmirCalendar.FarsiCalendar
Imports AmirCalendar
Imports DevComponents.DotNetBar
Imports DevComponents.Editors
Imports Newtonsoft.Json

Public Class FactorsForm
    Dim flag As Boolean = False
    Public BimehId As Integer = 0
    Public shiftid As Integer = 0
    Public shiftDate As String = ""
    Public GroupId As Integer = 0
    Public Faliyyatid As Integer = 0
    Public NezamId As String = ""
    Public IsOnSave As Boolean = False
    Dim FactorCalander As Atf.UI.DateTimeSelector
    Private Sub FactorsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.MizanM(Me)
        Dim i As Integer = 1
        BimehGrid.Rows.Add(1)
        Dim db As New MyDBDataContext(asli.st)
        For Each p As Shift In db.Shifts
            Shifts.Items.Add(p.name.Trim)
        Next
        shiftid = Asli.ShiftID
        shiftDate = asli.ShiftTarikh
        Dim dtt As DateTime = asli.FindMiladiDate(shiftDate)
        CheckAndInsertHozorTbl(0, shiftDate, shiftid, 0)
        Asli.SetDefaultPersianCalander(FactorCalander, dtt, Me, New Point(1027,48),117)
        Shifts.SelectedIndex = Shifts.FindStringExact(db.Shifts.Single(Function(p) p.id = shiftid).name.Trim)
        For Each p As Bimeh In db.Bimehs
            With BimehGrid
                .Rows.Add(1)
                With .Rows(i)
                    .Cells(0).Value = p.name
                    .Cells(0).ToolTipText = p.id
                End With
                i += 1
            End With
        Next
        i = 1
        GroupGrid.Rows.Add(1)

        For Each p As Group In db.Groups
            With GroupGrid
                .Rows.Add(1)
                With .Rows(i)
                    .Cells(0).Value = p.name
                    .Cells(0).ToolTipText = p.id
                End With
                i += 1
            End With
        Next
        flag = True
        CleargridSelection()

        If asli.logi.dastrasi <> 1 Then
            Shifts.Enabled = False
            FactorCalander.Enabled = False
            ButtonX7.Enabled = False
        End If
        PrimaryBimeh.Items.Add("بدون انتخاب")
        For Each bim In db.Bimehs.Where(Function(p) p.isPrimary).OrderBy(Function(p) p.id).ToList()
            PrimaryBimeh.Items.Add(bim.name)
        Next


        NameFamily.Text = ""
        tozihat.Text = ""
        NationalCode.Text = ""
        PrimaryBimeh.SelectedIndex = Nothing
        PrimaryBimeh.Text = "انتخاب..."
        ExpandablePanel1.Expanded = False
        Dim v As New DataGridViewCellEventArgs(0, 1)
        BimehGrid_CellClick(BimehGrid, v)
        DataGridViewX4.Height = ExpandablePanel1.Height - TextBoxX1.Location.Y - 5 - TextBoxX1.Height
        ButtonX4_Click(sender, e)
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        TokenBtn.Enabled = asli.Label2.ForeColor = Color.Green

    End Sub
    Public Sub SetFarsiCalander(ByRef f As FarsiCalendar, d As Date)
        Dim tt As New FarsiDate With {
            .Theme = CalendarTheme.Blue,
            .Mode = ControlType.DatePicker,
            .Format = DateFormat.Short,
            .FarsiSelectedDate = asli.FindPersianDAte(d)
        }
        f.Value = tt
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ExpandablePanel2.Visible = False
        asli.ribb.Enabled = True
    End Sub

    Private Sub GroupGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles GroupGrid.CellClick
        If e.RowIndex > 0 And e.ColumnIndex >= 0 Then
            GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.Green
            Dim x As Integer = Val(GroupGrid.Rows(e.RowIndex).Cells(0).ToolTipText.ToString)
            GroupId = x
            FaliyyatGrid.Rows.Clear()
            Dim i As Integer = 1
            FaliyyatGrid.Rows.Add(1)
            Dim db As New MyDBDataContext(Asli.st)
            For Each p As Work In db.Works.Where(Function(pp) pp.GroupId = x)
                With FaliyyatGrid
                    .Rows.Add(1)
                    With .Rows(i)
                        .Cells(0).Value = p.name
                        .Cells(0).ToolTipText = p.id
                    End With
                    i += 1
                End With
            Next
        End If
    End Sub

    Private Sub FaliyyatGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles FaliyyatGrid.CellClick
        If e.RowIndex > 0 And e.ColumnIndex >= 0 And BimehId > 0 Then
            asli.SelectedDarooGrid.Rows.Clear()
            FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.Green
            Dim db As New MyDBDataContext(asli.st)
            Dim work As Work = db.Works.Single(Function(p) p.id = Val(FaliyyatGrid.Rows(e.RowIndex).Cells(0).ToolTipText))
            Faliyyatid = work.id
            VTxt.Visible = True
            Vval.Visible = True
            If work.PardakhtPercent = 1 Then
                Vval.Value = 0
            Else
                Vval.Value = 1
            End If
            GroupFaliyyatTxt.Text = ""
            GroupFaliyyatTxt.Text = db.Groups.Single(Function(p) p.id = GroupId).name + " - " + db.Works.Single(Function(p) p.id = Faliyyatid).name
            If db.WorkDaroos.Where(Function(p) p.WorkId = Faliyyatid).Count = 0 Or FactorID.Text.Trim <> "" Then
                asli.ExpandablePanel2.Expanded = False
                asli.ExpandablePanel2.Visible = False
                TajvizGrid.Rows.Clear()
                Dim flag As Boolean = False
                If GroupIdFactor.Text.Trim.Length > 0 Then
                    Dim group As FactorGroup = db.FactorGroups.Single(Function(p) p.id = Val(GroupIdFactor.Text.Trim))
                    For Each f As Factor In group.Factors
                        If db.RizSettings.Where(Function(p) p.Type = 1 And p.GroupId = db.Works.Single(Function(pp) pp.id = f.Workid).GroupId).Count > 0 Then
                            flag = True
                            Exit For
                        End If
                    Next
                End If


                For Each dd As Integer In db.WorkSematVals.Where(Function(p) (p.ValSabet > 0 Or p.Darsad > 0) And p.WorkId = Faliyyatid And p.ShiftId = shiftid).Select(Function(p) p.SematId).Distinct
                    With TajvizGrid
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = shiftDate And p.shift = shiftid And p.ShoglId = dd And p.KadrId > 0).Count > 0 Then
                            .Rows.Add(1)
                            With .Rows(.Rows.Count - 1)
                                Dim pp As Semat = db.Semats.Single(Function(p) p.id = dd)
                                .Cells(0).Value = pp.name
                                .Cells(0).ToolTipText = pp.id
                                Dim ds As WorkSematVal = db.WorkSematVals.Single(Function(mp) mp.WorkId = Faliyyatid And mp.ShiftId = shiftid And mp.SematId = dd)
                                If (ds.Darsad > 0 Or ds.ValSabet > 0) And ds.SharteTajviz = 0 Then
                                    .Cells(1).Value = True
                                Else
                                    .Cells(1).Value = flag
                                End If

                            End With
                        End If
                    End With
                Next
                TabControl1.SelectedTab = TabItem2
            Else
                SetGB()
                asli.ExpandablePanel2.Expanded = True
                asli.ExpandablePanel2.Visible = True
                asli.UpdateGridDaroo(Faliyyatid, "")
            End If
        End If
    End Sub
    Sub SetGB()
        Asli.GBB = New GeneralBimar With {
            .FactorId = FactorID.Text,
            .GroupId = GroupIdFactor.Text,
            .nameFamily = NameFamily.Text,
            .nationalCode = NationalCode.Text,
            .ShiftDate = shiftDate,
            .ShiftId = shiftid,
            .BimehId = BimehId.ToString,
            .sex = SexSel.SelectedIndex,
            .Tel = Tel.Text,
            .tozihat = tozihat.Text
        }
        If PrimaryBimeh.SelectedItem <> Nothing Then
            Asli.GBB.primaryBimeh = PrimaryBimeh.SelectedItem.ToString

        End If
    End Sub
    Public Sub BimehGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles BimehGrid.CellClick
        If e.RowIndex > 0 And e.ColumnIndex >= 0 And BimehGrid.Rows.Count > 0 Then

            BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.Green
            BimehTxt.Text = BimehGrid.Rows(e.RowIndex).Cells(0).Value
            BimehId = Val(BimehGrid.Rows(e.RowIndex).Cells(0).ToolTipText)
        End If
    End Sub

    Private Sub TabControl1_SelectedTabChanged(sender As Object, e As DevComponents.DotNetBar.TabStripTabChangedEventArgs) Handles TabControl1.SelectedTabChanged
        If flag And e.NewTab.Name = TabItem2.Name Then
            If BimehTxt.Text = "" Or GroupFaliyyatTxt.Text = "" Or NameFamily.Text.Trim = "" Or asli.ExpandablePanel2.Visible = True Then
                Beep()
                TabControl1.SelectedTab = TabItem1
            Else
                Me.ActiveControl = NameFamily
                UpdateGeimat()
            End If
        End If
    End Sub

    Private Sub TajvizGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TajvizGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            TajvizGrid.Rows(e.RowIndex).Cells(1).Value = Not Convert.ToBoolean(TajvizGrid.Rows(e.RowIndex).Cells(1).Value)
            UpdateVals()
        End If
    End Sub
    Sub UpdateGeimat()
        If BimehId > 0 And Faliyyatid > 0 Then
            With ValGrids
                .Rows.Clear()
                .Rows.Add(4)
                Dim db As New MyDBDataContext(asli.st)
                .Rows(0).Cells(0).Value = "قیمت:"
                Dim vv As WorkVal = db.WorkVals.Single(Function(p) p.WorkId = Faliyyatid And p.BimehId = BimehId)
                .Rows(0).Cells(1).Value = vv.GKol
                .Rows(0).Cells(2).Value = Count.Value * vv.GKol
                .Rows(1).Cells(0).Value = "تخفیف بیمه ای:"
                .Rows(1).Cells(1).Value = vv.GKol - vv.Geimat
                .Rows(1).Cells(2).Value = Count.Value * (vv.GKol - vv.Geimat)
                .Rows(2).Cells(0).Value = "هزینه وسایل:"
                .Rows(2).Cells(1).Value = 0
                If Vval.Value = 1 Then
                    .Rows(2).Cells(2).Value = 0
                Else
                    .Rows(2).Cells(2).Value = Vval.Value
                End If

                .Rows(3).Cells(0).Value = "قابل پرداخت:"
                .Rows(3).Cells(1).Value = vv.Geimat
                .Rows(3).Cells(2).Value = Count.Value * vv.Geimat + Val(.Rows(2).Cells(2).Value)
                Dim cc As Integer = DarsadTakhfif.Value
                DarsadTakhfif.Value = 1
                DarsadTakhfif.Value = cc
                UpdateVals()
            End With
        End If

    End Sub

    Private Sub Count_ValueChanged(sender As Object, e As EventArgs) Handles Count.ValueChanged
        UpdateGeimat()
    End Sub

    Private Sub Vval_ValueChanged(sender As Object, e As EventArgs) Handles Vval.ValueChanged
        If Faliyyatid > 0 Then
            Dim db As New MyDBDataContext(Asli.st)
            Dim w As Work = db.Works.Single(Function(p) p.id = Faliyyatid)
            If w.PardakhtPercent = 0 Then
                If Vval.Value = 0 Then
                    Vval.Value = 1
                End If
            End If
        End If
        If Vval.Value > 0 Then
            Vval.BackColor = Color.White
        Else
            Vval.BackColor = Color.Red
        End If
        UpdateGeimat()
    End Sub

    Private Sub TabControl1_SelectedTabChanging(sender As Object, e As TabStripTabChangingEventArgs) Handles TabControl1.SelectedTabChanging
        Dim db As New MyDBDataContext(Asli.st)
        If Faliyyatid > 0 Then

            Dim work As Work = db.Works.Single(Function(p) p.id = Faliyyatid)
            VTxt.Visible = True
            Vval.Visible = True
            If work.PardakhtPercent = 1 Then
                Vval.Value = 0
            Else
                Vval.Value = 1
            End If
        End If

    End Sub
    Public Sub clearFactor()
        BimehGrid.ClearSelection()
        FaliyyatGrid.ClearSelection()
        GroupGrid.ClearSelection()
        If BimehGrid.SelectedCells.Count > 0 Then
            BimehGrid.Rows(BimehGrid.CurrentRow.Index).Selected = False
            BimehGrid.Rows(0).Selected = True
            BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.Transparent

        End If
        If GroupGrid.SelectedCells.Count > 0 Then
            GroupGrid.Rows(BimehGrid.CurrentRow.Index).Selected = False
            GroupGrid.Rows(0).Selected = True
            GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.Transparent
        End If
        Dim v As New DataGridViewCellEventArgs(0, 1)
        BimehGrid_CellClick(BimehGrid, v)
        TabControl1.SelectedTab = TabItem1
        If GroupIdFactor.Text.Trim = "" Then
            NameFamily.Text = ""
            NationalCode.Text = ""
            PrimaryBimeh.SelectedIndex = Nothing
            PrimaryBimeh.Text = "انتخاب..."
            Tel.Text = ""
            tozihat.Text = ""
            SexSel.SelectedIndex = 0
        End If
        DarsadTakhfif.Value = 0
        Bedeh.Value = 0
        Bestan.Value = 0
        Bestan.Enabled = True
        Bedeh.Enabled = True
        tozihat.Text = ""
        Count.Value = 1
        Vval.Value = Nothing
        TajvizGrid.Rows.Clear()
        ValGrids.Rows.Clear()
        BimehId = 0
        GroupId = 0
        Faliyyatid = 0
    End Sub

    Private Sub DoubleInput1_ValueChanged(sender As Object, e As EventArgs) Handles Bedeh.ValueChanged
        If Bedeh.Value > 0 Then
            Bestan.Enabled = False
        Else
            If Bedeh.Value = 0 Then
                Bestan.Enabled = True
                Bestan.Value = 0
            Else
                Bedeh.Value = 0
            End If

        End If
    End Sub

    Private Sub GroupFaliyyatTxt_TextChanged(sender As Object, e As EventArgs) Handles GroupFaliyyatTxt.TextChanged
        Dim db As New MyDBDataContext(Asli.st)
        If GroupFaliyyatTxt.Text.Trim <> "" Then
            Dim work As Work = db.Works.Single(Function(p) p.id = Faliyyatid)
            SelectErjaBe.Items.Clear()
            Dim perDate As String = Asli.FindPersianDAte(FactorCalander.Value)
            For Each m As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) db.BarnamehMahanehs.Where(Function(pp) pp.tarikh = perDate And pp.shift = shiftid And pp.KadrId = p.id).Count > 0)
                Dim f As Boolean = False

                db.WorkSematVals.Where(Function(p) (p.ValSabet > 0 Or p.Darsad > 0) And p.WorkId = Faliyyatid And p.ShiftId = shiftid).Select(Function(p) p.SematId).Distinct

                For Each tt As Semat In db.WorkSematVals.Where(Function(p) (p.ValSabet > 0 Or p.Darsad > 0) And p.WorkId = Faliyyatid And p.ShiftId = shiftid And p.Work.Group.Semat_Works.Any(Function(pp) pp.SematID = p.SematId)).Select(Function(p) p.Semat).Distinct
                    If m.Member_Semats.Where(Function(p) p.SematID = tt.id).Count > 0 Then
                        If db.BarnamehMahanehs.Where(Function(pp) pp.tarikh = perDate And pp.shift = shiftid And pp.KadrId = m.id And pp.ShoglId = tt.id).Count > 0 Then
                            If SelectErjaBe.Items.Contains(tt.name & ":" & m.family & "-" & m.name) = False Then
                                SelectErjaBe.Items.Add(tt.name & ":" & m.family & "-" & m.name)
                            End If
                        End If
                    End If
                Next
            Next
            SelectErjaBe.Text = ""
            If SelectErjaBe.Items.Count = 1 Then
                SelectErjaBe.SelectedIndex = 0
            End If
        End If

    End Sub

    Private Sub SelectErjaBe_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SelectErjaBe.SelectedIndexChanged
        If SelectErjaBe.SelectedItem Is Nothing = False Then
            SelectErjaBe.BackColor = Color.White
            UpdateGeimat()
        Else
            SelectErjaBe.BackColor = Color.Red
        End If

    End Sub
    Sub UpdateVals()
        If SelectErjaBe.SelectedItem Is Nothing = False And ValGrids.Rows.Count > 0 Then
            Dim db As New MyDBDataContext(Asli.st)
            Dim mm As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.showit And p.name = SelectErjaBe.SelectedItem.ToString.Split("-")(1) And p.family = SelectErjaBe.SelectedItem.ToString.Split("-")(0).Split(":")(1))
            KadrVals.Rows.Clear()
            Dim v1Semat As Semat = db.Semats.Single(Function(p) p.name = SelectErjaBe.SelectedItem.ToString.Split(":")(0).Trim)
            Dim work As Work = db.Works.Single(Function(p) p.id = Faliyyatid)

            For i As Integer = 0 To TajvizGrid.Rows.Count - 1
                If Convert.ToBoolean(TajvizGrid.Rows(i).Cells(1).Value) = True Then
                    With KadrVals
                        Dim www As Integer = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                        .Rows.Add(1)
                        Dim perDate As String = Asli.FindPersianDAte(FactorCalander.Value)

                        With .Rows(.Rows.Count - 1)
                            Dim mmmm As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = db.BarnamehMahanehs.Single(Function(pkp) pkp.tarikh = perDate And pkp.shift = shiftid And pkp.ShoglId = www).KadrId)
                            .Cells(0).Value = mmmm.family & "-" & mmmm.name
                            .Cells(0).ToolTipText = mmmm.id
                            Dim pk As WorkSematVal = db.WorkSematVals.Single(Function(p) p.ShiftId = shiftid And p.SematId = www And p.WorkId = work.id)
                            Dim PersentKadr As Decimal = db.WorkVals.Single(Function(p) p.BimehId = BimehId And p.WorkId = Faliyyatid).PersentKadr
                            If pk.ValSabet = 0 Then
                                .Cells(1).Value = Convert.ToInt64((PersentKadr * pk.Darsad / 100) * Count.Value * (100 - DarsadTakhfif.Value) / 100)
                            Else
                                .Cells(1).Value = Convert.ToInt64((pk.ValSabet) * Count.Value * (100 - DarsadTakhfif.Value) / 100)

                            End If
                            .Cells(1).ToolTipText = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                        End With
                    End With
                End If
            Next

        End If
    End Sub
    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        SabtAndChap(True, 0)
    End Sub
    Sub UpdateRight()
        RightDG.Rows.Clear()
        Dim i As Integer = 1
        Dim db As New MyDBDataContext(Asli.st)
        Dim visitGroups = db.RizSettings.Where(Function(p) p.Type = 1).Select(Function(p) p.GroupId).ToList()
        For Each p As FactorGroup In db.FactorGroups.Where(Function(pp) pp.shift = shiftid And pp.Tarikh = shiftDate).OrderByDescending(Function(pp) pp.id)
            With RightDG
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = i.ToString
                    i += 1
                    .Cells(0).ToolTipText = p.id
                    Dim grps = p.Factors.Select(Function(pp) pp.Work.GroupId).Distinct()
                    Dim hasVisit = False
                    For Each grp In grps
                        If visitGroups.Any(Function(pp) pp = grp) Then
                            hasVisit = True
                            Exit For
                        End If
                    Next
                    If hasVisit Then
                        Dim currentVisit = db.Factors.Where(Function(pp) pp.FactorGroup.shift = Asli.ShiftID And pp.FactorGroup.Tarikh = Asli.ShiftTarikh).ToList().Where(Function(pp) visitGroups.Any(Function(ppp) ppp = pp.Work.GroupId) And pp.FactorGroup.id <= p.id).Count
                        .Cells(1).Value = currentVisit
                        .Cells(1).Style.BackColor = Color.LightGreen
                        .Cells(1).Style.ForeColor = Color.Navy

                    End If


                    Dim ss As String = "خانم "
                    If p.sex = 1 Then
                        ss = "آقای "
                    Else
                        If p.sex = 2 Then
                            ss = "کودک "
                        End If
                    End If
                    .Cells(2).Value = ss & p.NameFamily
                End With
            End With
        Next
        clearFactor()
    End Sub


    Private Sub FactorID_TextChanged(sender As Object, e As EventArgs) Handles FactorID.TextChanged
        clearFactor()
        Dim db As New MyDBDataContext(Asli.st)
        If FactorID.Text <> "" Then
            Dim f As Factor = db.Factors.Single(Function(p) p.id = Val(FactorID.Text))
            NameFamily.Text = f.FactorGroup.NameFamily
            NationalCode.Text = f.FactorGroup.Nation
            PrimaryBimeh.SelectedItem = f.FactorGroup.PrimaryBimeh
            Tel.Text = f.FactorGroup.Tel
            tozihat.Text = f.FactorGroup.Tozihat
            Poz.Value = f.ValKarti
            For i As Integer = 0 To BimehGrid.Rows.Count - 1
                If Val(BimehGrid.Rows(i).Cells(0).ToolTipText) = f.BimehId Then
                    BimehId = f.BimehId

                    BimehGrid.CurrentCell = BimehGrid(0, i)
                    Dim ee As New DataGridViewCellEventArgs(0, i)
                    BimehGrid_CellClick(sender, ee)
                    Exit For
                End If
            Next
            Dim vv As Work = db.Works.Single(Function(p) p.id = f.Workid)
            For i As Integer = 0 To GroupGrid.Rows.Count - 1
                If Val(GroupGrid.Rows(i).Cells(0).ToolTipText) = vv.GroupId Then
                    GroupId = vv.GroupId
                    GroupGrid.CurrentCell = GroupGrid(0, i)
                    Dim ee As New DataGridViewCellEventArgs(0, i)
                    GroupGrid_CellClick(sender, ee)
                    Exit For
                End If
            Next
            For i As Integer = 0 To FaliyyatGrid.Rows.Count - 1
                If Val(FaliyyatGrid.Rows(i).Cells(0).ToolTipText) = vv.id Then
                    Dim ee As New DataGridViewCellEventArgs(0, i)
                    Faliyyatid = vv.id
                    FaliyyatGrid.CurrentCell = FaliyyatGrid(0, i)
                    FaliyyatGrid_CellClick(sender, ee)
                    Exit For
                End If
            Next

            For i As Integer = 0 To TajvizGrid.Rows.Count - 1
                Dim sss As Integer = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                If db.MosharekatInfactors.Where(Function(p) p.Factorid = Val(FactorID.Text) And p.SematId = sss And p.IsMosharekat = 1).Count = 0 Then
                    TajvizGrid.Rows(i).Cells(1).Value = False
                End If
            Next
            If vv.PardakhtPercent = 1 And f.GeimatVasayel = 0 Then
                Vval.Value = 1
            Else
                Vval.Value = f.GeimatVasayel
            End If
            Vval.Value = f.GeimatVasayel
            Count.Value = f.Ted
            Dim m As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = f.erjaBe)
            For i As Integer = 0 To SelectErjaBe.Items.Count - 1
                If SelectErjaBe.Items(i).ToString.Trim = db.Semats.Single(Function(p) p.id = f.SematId).name & ":" & m.family & "-" & m.name Then
                    SelectErjaBe.SelectedIndex = i
                    Exit For
                End If
            Next

            UpdateGeimat()
            DarsadTakhfif.Value = f.Takhfif
            If db.Kasrs.Where(Function(p) p.FactorId = f.id).Count > 0 Then
                Dim k As Kasr = db.Kasrs.Where(Function(p) p.FactorId = f.id).ToList(0)
                If k.Val > 0 Then
                    Bestan.Value = k.Val
                Else
                    Bedeh.Value = -k.Val
                End If
            End If
        End If

    End Sub

    Private Sub RightDG_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles RightDG.CellClick
        GroupIdFactor.Text = ""
        If e.RowIndex >= 0 And e.ColumnIndex = 3 Then
            clearFactor()
            GroupIdFactor.Text = RightDG.Rows(e.RowIndex).Cells(0).ToolTipText
            ButtonX12.Enabled = True
        Else
            If e.RowIndex >= 0 And e.ColumnIndex = 4 Then
                Dim db As New MyDBDataContext(Asli.st)
                If db.FactorGroups.Single(Function(p) p.id = Val(RightDG.Rows(e.RowIndex).Cells(0).ToolTipText)).Factors.Count = 0 Then
                    MessageBoxEx.EnableGlass = False
                    MessageBoxEx.TextMarkupEnabled = True
                    If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & Asli.ReversString("آیا برای حذف فاکتور  " & RightDG.Rows(e.RowIndex).Cells(1).Value & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then

                        db.FactorGroups.DeleteOnSubmit(db.FactorGroups.Single(Function(p) p.id = Val(RightDG.Rows(e.RowIndex).Cells(0).ToolTipText)))
                        db.SubmitChanges()
                        UpdateRight()
                    End If
                Else
                    Asli.mn.Text = "به دلیل تعریف جزئیات برای فاکتور مورد نظر امکان حذف وجود ندارد."
                End If
            End If
        End If
    End Sub
    Private Sub Friz_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles RizFactor.CellClick
        If (asli.logi.dastrasi = 1) Then
            If e.RowIndex >= 0 And e.ColumnIndex = 0 Then
                FactorID.Text = RizFactor.Rows(e.RowIndex).Cells(1).ToolTipText
            Else
                If e.RowIndex >= 0 And e.ColumnIndex = 1 Then
                    MessageBoxEx.EnableGlass = False
                    MessageBoxEx.TextMarkupEnabled = True
                    If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("آیا برای حذف  " & RizFactor.Rows(e.RowIndex).Cells(0).Value & " از " & NameSelected.Text.Replace(":", "") & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then
                        Dim db As New MyDBDataContext(Asli.st)
                        Dim f As Factor = db.Factors.Single(Function(p) p.id = Val(RizFactor.Rows(e.RowIndex).Cells(1).ToolTipText))
                        db.FactorSahms.DeleteAllOnSubmit(f.FactorSahms)
                        db.SubmitChanges()
                        db.MosharekatInfactors.DeleteAllOnSubmit(f.MosharekatInfactors)
                        db.SubmitChanges()
                        db.Factors.DeleteOnSubmit(f)
                        db.SubmitChanges()
                        Dim xs As String = GroupIdFactor.Text
                        FactorID.Text = ""
                        GroupIdFactor.Text = ""
                        GroupFaliyyatTxt.Text = ""
                        Faliyyatid = 0
                        GroupIdFactor.Text = xs
                        CleargridSelection()
                        FindSandog()
                    End If
                End If
            End If
        Else
            MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("شما مجوز حذف اطلاعات را ندارید") & ".</font>", "عدم دسترسی", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True)
        End If
    End Sub
    Private Sub GroupIdFactor_TextChanged(sender As Object, e As EventArgs) Handles GroupIdFactor.TextChanged
        NameFamily.Text = ""
        If GroupIdFactor.Text = "" Then
            asli.ExpandablePanel2.Expanded = False
            asli.ExpandablePanel2.Visible = False
            asli.SelectedDarooGrid.Rows.Clear()
            asli.SabadGrid.Rows.Clear()
        End If
        NationalCode.Text = ""
        PrimaryBimeh.SelectedIndex = Nothing
        PrimaryBimeh.Text = "انتخاب..."
        RizFactor.Rows.Clear()
        AmpoolGrid.Rows.Clear()
        NameSelected.Text = "فاکتور جدید"
        Tel.Text = ""
        tozihat.Text = ""
        If GroupIdFactor.Text.Trim <> "" Then
            Dim db As New MyDBDataContext(Asli.st)
            Dim f As FactorGroup = db.FactorGroups.Single(Function(p) p.id = Val(GroupIdFactor.Text))
            Dim s As String = " خانم "
            If f.sex = 1 Then
                s = " آقای "
            Else
                If f.sex = 2 Then
                    s = "کودک "
                End If
            End If
            NameSelected.Text = "فاکتور: " & s & f.NameFamily
            NameFamily.Text = f.NameFamily
            tozihat.Text = f.Tozihat
            NationalCode.Text = f.Nation
            PrimaryBimeh.SelectedItem = f.PrimaryBimeh
            SexSel.SelectedIndex = f.sex
            Tel.Text = f.Tel

        End If
        UpdateRiz()
        SumFactor.Text = 0
        If GroupIdFactor.Text.Trim <> "" Then
            Dim db As New MyDBDataContext(Asli.st)
            If db.FactorGroups.Single(Function(p) p.id = Val(GroupIdFactor.Text)).Factors.Count > 0 Then
                SumFactor.Text = db.Factors.Where(Function(p) p.FGroupID = Val(GroupIdFactor.Text)).Select(Function(p) p.Pardakhti).Sum.ToString("N0")
            End If
        End If
    End Sub

    Private Sub ButtonX3_Click_1(sender As Object, e As EventArgs) Handles ButtonX3.Click
        SabtAndChap(False, 0)
    End Sub
    Function FindTozihat(ByVal BimehId As Integer, ByVal WorkId As Integer, ByVal Ted As Integer)
        Dim s As String = ""
        Dim db As New MyDBDataContext(asli.st)
        Dim w As Work = db.Works.Single(Function(p) p.id = WorkId)
        s &= w.Group.name & "/" & w.name & "/" & db.Bimehs.Single(Function(p) p.id = BimehId).name
        If Ted > 1 Then
            s &= "(" & Ted & ")"
        End If
        Return s
    End Function
    Public Sub ButtonX4_Click(sender As Object, e As EventArgs) Handles ButtonX4.Click
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        ButtonX12.Enabled = False
        UpdateRight()
        FindSandog()
        BimehGrid.ClearSelection()
        FaliyyatGrid.ClearSelection()
        asli.ExpandablePanel2.Visible = False
        BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        Dim v As New DataGridViewCellEventArgs(0, 1)
        BimehGrid_CellClick(BimehGrid, v)
        If FaliyyatGrid.Rows.Count > 0 Then
            FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        End If
        TokenBtn.Enabled = asli.Label2.ForeColor = Color.Green
        Dim db As New MyDBDataContext(asli.st)
        Dim perDate As String = Asli.FindPersianDAte(FactorCalander.Value)

        Dim doctor As MemberDarmanghah = db.MemberDarmanghahs.Where(Function(p) db.BarnamehMahanehs.Where(Function(pp) pp.tarikh = perDate And pp.shift = shiftid And pp.KadrId = p.id).Any() And p.nezamNo > 0).FirstOrDefault()
        If Not (doctor Is Nothing) Then
            NezamId = doctor.nezamNo
        Else
            NezamId = 0
        End If
        GroupGrid.ClearSelection()
        GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.White
    End Sub
    Sub Cls()
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        UpdateRight()
        FindSandog()
        BimehGrid.ClearSelection()
        FaliyyatGrid.ClearSelection()

        BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        If FaliyyatGrid.Rows.Count > 0 Then
            FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        End If

        GroupGrid.ClearSelection()
        GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.White
    End Sub
    Public Sub FindSandog()
        Dim sum As Int64 = 0
        Dim db As New MyDBDataContext(asli.st)
        ' For Each g As FactorGroup In db.FactorGroups.Where(Function(p) p.shift = shiftid And p.Tarikh = shiftDate)
        'sum += g.Factors.Select(Function(p) p.Pardakhti).Sum
        ' Next
        '  sum = db.FactorGroups.Where(Function(p) p.shift = shiftid And p.Tarikh = shiftDate).Select(Function(p) p.Factors.Select(Function(pp) pp.Pardakhti).Sum()).Sum()
        Try
            sum = db.Factors.Where(Function(p) p.FactorGroup.Tarikh = shiftDate And p.FactorGroup.shift = shiftid).Select(Function(p) p.Pardakhti).Sum()
        Catch ex As Exception
        End Try
        Sandog.Text = sum.ToString("N0")
    End Sub
    Public Sub UpdateRiz()
        RizFactor.Rows.Clear()
        AmpoolGrid.Rows.Clear()
        Dim i As Integer = 0
        If GroupIdFactor.Text.Trim <> "" Then
            Dim db As New MyDBDataContext(Asli.st)
            For Each fn As Factor In db.Factors.Where(Function(p) p.FGroupID = Val(GroupIdFactor.Text))
                RizFactor.Rows.Add(1)
                RizFactor.Rows(i).Cells(0).Value = db.Works.Single(Function(p) p.id = fn.Workid).Group.name & "-" & db.Works.Single(Function(p) p.id = fn.Workid).name
                RizFactor.Rows(i).Cells(0).ToolTipText = (fn.Pardakhti).ToString("N0")
                RizFactor.Rows(i).Cells(1).ToolTipText = fn.id
                If (fn.tozihat <> "") Then
                    AmpoolGrid.Rows.Add(1)
                    With AmpoolGrid.Rows(AmpoolGrid.Rows.Count - 1)
                        .Cells(0).Value = fn.tozihat
                    End With
                End If
                i += 1
            Next
        End If
    End Sub

    Private Sub TabControlPanel2_Click(sender As Object, e As EventArgs) Handles TabControlPanel2.Click

    End Sub
    Public Sub SabtAndChap(ByVal IsPrint As Boolean, ByVal Type As Integer)

        If IsOnSave = False Then
            IsOnSave = True
            ButtonX12.Enabled = False
            Try
                Dim flag As Boolean = True
                If SelectErjaBe.SelectedItem Is Nothing Then
                    SelectErjaBe.BackColor = Color.Red
                    flag = False
                Else
                    SelectErjaBe.BackColor = Color.White
                End If
                If Vval.Visible = True Then
                    If Vval.Value = 0 Then
                        Vval.BackColor = Color.Red
                        flag = False
                    Else
                        Vval.BackColor = Color.White
                    End If
                End If
                If flag = False Then
                    Asli.mn.Text = "اطلاعات وارد شده ناقص می باشند."
                    IsOnSave = False
                    Exit Sub
                End If
                Dim Gf As New FactorGroup
                Dim db As New MyDBDataContext(Asli.st)
                If GroupIdFactor.Text.Trim <> "" Then
                    Gf = db.FactorGroups.Single(Function(p) p.id = Val(GroupIdFactor.Text))
                Else
                    If db.FactorGroups.Count > 0 Then
                        Gf.id = db.FactorGroups.Select(Function(p) p.id).Max + 1

                    Else
                        Gf.id = 8000001
                    End If
                End If
                Gf.sex = SexSel.SelectedIndex
                Gf.NameFamily = NameFamily.Text
                Gf.Tel = Tel.Text
                Gf.Tozihat = tozihat.Text
                Gf.shift = shiftid
                Gf.Tarikh = shiftDate
                Gf.Nation = NationalCode.Text
                If PrimaryBimeh.SelectedItem <> Nothing Then
                    Gf.PrimaryBimeh = PrimaryBimeh.SelectedItem.ToString()

                End If
                If GroupIdFactor.Text.Trim = "" Then
                    db.FactorGroups.InsertOnSubmit(Gf)
                End If
                db.SubmitChanges()
                If ValGrids.Rows.Count > 0 Then
                    Dim f As New Factor With {
                        .idDay = (db.Works.Single(Function(p) p.id = Faliyyatid).GroupId - 300000) * 1000 + 1
                    }
                    If FactorID.Text.Trim <> "" Then
                        f = db.Factors.Single(Function(p) p.id = Val(FactorID.Text))
                    Else
                        f.FGroupID = Gf.id
                        If db.Factors.Count > 0 Then
                            f.id = db.Factors.Select(Function(p) p.id).Max + 1
                            If db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = shiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Count > 0 Then
                                f.idDay = db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = shiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Select(Function(p) p.idDay).Max + 1
                            End If
                        Else
                            f.id = 1000001
                            If db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = shiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Count > 0 Then
                                f.idDay = db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = shiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Select(Function(p) p.idDay).Max + 1
                            End If
                        End If
                    End If
                    f.BimehId = BimehId
                    f.erjaBe = db.MemberDarmanghahs.Single(Function(p) p.showit And p.name = SelectErjaBe.SelectedItem.ToString.Split("-")(1) And p.family = SelectErjaBe.SelectedItem.ToString.Split("-")(0).Split(":")(1)).id
                    f.SematId = db.Semats.Single(Function(p) p.name = SelectErjaBe.SelectedItem.ToString.Split(":")(0)).id
                    If Val(ValGrids.Rows(2).Cells(2).Value) = 1 Then
                        f.GeimatVasayel = 0
                    Else
                        f.GeimatVasayel = Val(ValGrids.Rows(2).Cells(2).Value)
                    End If

                    f.IsPrinted = 0
                    f.Ted = Count.Value
                    f.Takhfif = DarsadTakhfif.Value
                    f.UserLogined = Asli.CurentUser
                    f.Workid = Faliyyatid
                    f.GeimatKasrBimeh = Val(ValGrids.Rows(1).Cells(1).Value)
                    f.GeimatKol = Val(ValGrids.Rows(0).Cells(1).Value) + Vval.Value
                    f.Pardakhti = GabelPardakht.Value

                    f.ValKarti = Poz.Value
                    '  f.idDay = (db.Works.Single(Function(p) p.id = Faliyyatid).GroupId - 300000) * 1000 + 1
                    ' If tozihat.Text.Trim.Length > 0 Then
                    'f.Tozihat = tozihat.Text
                    'Else
                    f.tozihat = FindTozihat(BimehId, f.Workid, f.Ted)
                    ' End If

                    If FactorID.Text = "" Then
                        f.ZakhirehTime = Now
                        db.Factors.InsertOnSubmit(f)
                    End If
                    db.SubmitChanges()
                    db.Kasrs.DeleteAllOnSubmit(db.Kasrs.Where(Function(p) p.FactorId = f.id And p.TypeKasr = 5))
                    db.SubmitChanges()
                    If Bedeh.Value > 0 Or Bestan.Value > 0 Then
                        Dim k As New Kasr
                        If db.Kasrs.Count > 0 Then
                            k.id = db.Kasrs.Select(Function(p) p.id).Max + 1
                        Else
                            k.id = 50000
                        End If
                        k.FactorId = f.id
                        k.Karbar = Asli.logi.name
                        k.Type = 5
                        k.TypeKasr = 5
                        If Bedeh.Value > 0 Then
                            k.Val = -Bedeh.Value
                        Else
                            k.Val = +Bestan.Value
                        End If
                        k.Tarikh = shiftDate
                        k.Shift = db.Shifts.Single(Function(p) p.id = shiftid).name
                        k.Tarikh_Shift = shiftDate & "_" & db.Shifts.Single(Function(p) p.id = shiftid).name
                        k.Tozihat = "نام بیمار: " & SexSel.SelectedItem.ToString & " " & Gf.NameFamily & " مورخه: " & shiftDate & " - شیفت: " & k.Shift
                        k.Onvan = "بستانکاری درمانگاه از بیمار"
                        If Bestan.Value > 0 Then
                            k.Tozihat = "نام بیمار: " & SexSel.SelectedItem.ToString & " " & Gf.NameFamily & " مورخه: " & shiftDate & " - شیفت: " & k.Shift
                            k.Onvan = "بدهکاری درمانگاه به بیمار"
                        End If
                        db.Kasrs.InsertOnSubmit(k)
                        db.SubmitChanges()
                        For Each mm As Kasr In db.Kasrs.Where(Function(p) p.TypeKasr = 6 And p.FactorId = f.id)
                            mm.BedehiId = k.id
                            db.SubmitChanges()
                        Next
                    End If
                    For i As Integer = 0 To TajvizGrid.Rows.Count - 1
                        Dim mm As New MosharekatInfactor
                        Dim www As Integer = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                        If db.MosharekatInfactors.Where(Function(p) p.Factorid = f.id And p.SematId = www).Count > 0 Then
                            mm = db.MosharekatInfactors.Single(Function(p) p.Factorid = f.id And p.SematId = www)
                        Else
                            If db.MosharekatInfactors.Count > 0 Then
                                mm.id = db.MosharekatInfactors.Select(Function(p) p.id).Max + 1
                            Else
                                mm.id = 20000001
                            End If
                            mm.SematId = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                            mm.Factorid = f.id
                        End If
                        mm.IsMosharekat = 0
                        If TajvizGrid.Rows(i).Cells(1).Value = True Then
                            mm.IsMosharekat = 1
                        End If

                        If db.MosharekatInfactors.Where(Function(p) p.Factorid = f.id And p.SematId = www).Count = 0 Then
                            db.MosharekatInfactors.InsertOnSubmit(mm)
                        End If
                        db.SubmitChanges()
                    Next
                    Dim a() As String = db.FactorSahms.Where(Function(p) p.FactorId = f.id).Select(Function(p) p.SematID & "_" & p.MemberId).Distinct.ToArray
                    db.FactorSahms.DeleteAllOnSubmit(db.FactorSahms.Where(Function(p) p.FactorId = f.id))
                    db.SubmitChanges()

                    For i As Integer = 0 To KadrVals.Rows.Count - 1
                        Dim mm As New FactorSahm
                        Dim www As Integer = Val(KadrVals.Rows(i).Cells(1).ToolTipText)
                        Dim qqq As Integer = Val(KadrVals.Rows(i).Cells(0).ToolTipText)
                        For Each s As String In a
                            If s.Contains(www.ToString) Then
                                qqq = Val(s.Split("_")(1))
                            End If
                        Next

                        If db.FactorSahms.Where(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq).Count > 0 Then
                            mm = db.FactorSahms.Single(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq)
                        Else
                            If db.FactorSahms.Count > 0 Then
                                mm.id = db.FactorSahms.Select(Function(p) p.id).Max + 1
                            Else
                                mm.id = 30000001
                            End If
                            mm.SematID = Val(KadrVals.Rows(i).Cells(1).ToolTipText)
                            mm.MemberId = qqq
                            mm.FactorId = f.id
                        End If
                        mm.Val = Val(KadrVals.Rows(i).Cells(1).Value)
                        If db.FactorSahms.Where(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq).Count = 0 Then
                            db.FactorSahms.InsertOnSubmit(mm)
                        End If
                        db.SubmitChanges()
                        CheckAndInsertHozorTbl(mm.MemberId, mm.Factor.FactorGroup.Tarikh, mm.Factor.FactorGroup.shift, mm.SematID)

                    Next
                    If IsPrint Then
                        db.TempFishBimars.DeleteAllOnSubmit(db.TempFishBimars)
                        db.SubmitChanges()
                        Dim pnn As IQueryable(Of Factor) = db.Factors.Where(Function(p) p.FGroupID = Val(Gf.id))
                        If (Type = 0) Then
                            pnn = pnn.Where(Function(p) p.IsPrinted = 0)
                        End If
                        Dim bm As String = ""
                        For Each fk As Factor In pnn
                            Dim ff As New TempFishBimar With {
                                .id = 1
                            }
                            If db.TempFishBimars.Count > 0 Then
                                ff.id = db.TempFishBimars.Select(Function(p) p.id).Max + 1
                            End If
                            Dim sm As String = " خانم"
                            If Gf.sex = 1 Then
                                sm = "آقای "
                            Else
                                If Gf.sex = 2 Then
                                    sm = " کودک "
                                End If
                            End If
                            ff.name = sm & " " & NameFamily.Text
                            ff.Shomareh = fk.idDay
                            If db.RizSettings.Where(Function(p) p.GroupId = db.Works.Single(Function(pp) pp.id = fk.Workid).GroupId And p.Type = 2).Count > 0 Then
                                ff.Tozihat = fk.tozihat
                            Else
                                ff.Tozihat = ""
                            End If

                            ff.Val = fk.Pardakhti
                            ff.Vasayal = fk.GeimatVasayel
                            ff.Faliyyat = db.Works.Single(Function(p) p.id = fk.Workid).Group.name & "-" & db.Works.Single(Function(p) p.id = fk.Workid).name
                            ff.Bimeh = db.Bimehs.Single(Function(p) p.id = fk.BimehId).name
                            ff.PrimaryBimeh = PrimaryBimeh.SelectedItem.ToString
                            bm &= ff.Bimeh + " "
                            ff.Erja = db.MemberDarmanghahs.Single(Function(p) p.id = fk.erjaBe).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = fk.erjaBe).name
                            ff.Ted = fk.Ted
                            fk.IsPrinted = 1
                            db.TempFishBimars.InsertOnSubmit(ff)
                            db.SubmitChanges()

                        Next
                        Dim visitGroups = db.RizSettings.Where(Function(p) p.Type = 1).Select(Function(p) p.GroupId).ToList()
                        Dim currentVisit = db.Factors.Where(Function(p) p.FactorGroup.shift = Asli.ShiftID And p.FactorGroup.Tarikh = Asli.ShiftTarikh).ToList().Where(Function(p) visitGroups.Any(Function(pp) pp = p.Work.GroupId)).Count
                        Dim str As String = ""
                        If (currentVisit > 0) Then
                            str = currentVisit.ToString()
                        End If
                        Dim Rp As New FastReport.Report
                        Rp.Load(Asli.add & "\DB\Need\ShFish.frx")
                        Rp.PrintSettings.ShowDialog = False
                        Rp.SetParameterValue("Tarikh", Asli.FindPersianDAte(Now))
                        Rp.SetParameterValue("Bimeh", bm)
                        Rp.SetParameterValue("CountVizit", str)
                        Rp.SetParameterValue("ShowData", visitGroups.Any(Function(p) p = f.Work.Group.id))
                        Rp.SetParameterValue("Name", My.Resources.ResourceManager.GetString($"{Asli.ClinicName}Name"))
                        Rp.SetParameterValue("Zaman", Now.Hour.ToString("D2") & ":" & Now.Minute.ToString("D2"))
                        Rp.SetParameterValue("ConStr", Asli.st)
                        Rp.Print()
                        FactorID.Text = ""
                        GroupIdFactor.Text = ""
                    Else
                        FactorID.Text = ""
                    End If
                End If
                UpdateRight()
                FindSandog()
                BimehGrid.ClearSelection()
                FaliyyatGrid.ClearSelection()
                GroupGrid.ClearSelection()
                BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.White
                If FaliyyatGrid.Rows.Count > 0 Then
                    FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.White
                End If
                GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.White
                db.SubmitChanges()
                If Type > 0 Then
                    Cls()
                End If

                If IsPrint = False Then
                    UpdateRiz()
                End If
                Poz.Value = 0
                CleargridSelection()
            Catch ex As Exception
                Logger.LogException(ex)
            End Try
            IsOnSave = False
        End If


    End Sub

    Private Sub ButtonX5_Click(sender As Object, e As EventArgs) Handles ButtonX5.Click
        SabtAndChap(True, 1)
    End Sub

    Private Sub DarsadTakhfif_ValueChanged(sender As Object, e As EventArgs) Handles DarsadTakhfif.ValueChanged
        If ValGrids.Rows.Count > 0 Then
            GabelPardakht.Value = Convert.ToInt64((1 - DarsadTakhfif.Value / 100) * Val(ValGrids.Rows(3).Cells(1).Value) * Count.Value) + Val(ValGrids.Rows(2).Cells(2).Value)
            UpdateVals()
        End If
    End Sub
    Public Sub CleargridSelection()
        BimehGrid.ClearSelection()
        BimehGrid.ClearSelection()
        FaliyyatGrid.Rows.Clear()
        GroupGrid.ClearSelection()
        GroupGrid.ClearSelection()
    End Sub
    Private Sub ButtonX7_Click(sender As Object, e As EventArgs) Handles ButtonX7.Click
        ButtonX7.Enabled = False
        Dim perDate As String = Asli.FindPersianDAte(FactorCalander.Value)

        Dim db As New MyDBDataContext(asli.st)
        shiftid = db.Shifts.Single(Function(p) p.name.Trim = Shifts.SelectedItem.ToString).id
        shiftDate = perDate
        flag = True
        '   For Each m As BarnamehMahaneh In db.BarnamehMahanehs.Where(Function(p) p.shift = shiftid And p.tarikh = shiftDate)
        CheckAndInsertHozorTbl(0, shiftDate, shiftid, 0)
        '   Next
        FindSandog()
        CleargridSelection()
        ButtonX7.Enabled = True
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        FactorID.Text = ""
        GroupIdFactor.Text = ""
        UpdateRight()
        FindSandog()
        BimehGrid.ClearSelection()
        FaliyyatGrid.ClearSelection()

        BimehGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        If FaliyyatGrid.Rows.Count > 0 Then
            FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        End If

        GroupGrid.ClearSelection()
        GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.White

        Asli.UpdateShiftASliGRid(perDate, Shifts.SelectedItem.ToString.Trim)
    End Sub


    Private Sub ButtonX8_Click(sender As Object, e As EventArgs) Handles ButtonX8.Click
        Dim db As New MyDBDataContext(Asli.st)
        Dim perDate As String = Asli.FindPersianDAte(FactorCalander.Value)

        Asli.GetBackUp(perDate, db.Shifts.Single(Function(p) p.name.Trim = Shifts.SelectedItem.ToString.Trim).id)

        db.TempRizs.DeleteAllOnSubmit(db.TempRizs)
        db.SubmitChanges()
        For Each m As FactorGroup In db.FactorGroups.Where(Function(p) p.Tarikh = perDate And p.shift = shiftid).OrderBy(Function(p) p.id)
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
            If (m.Tel <> "") Then
                tp.NameBimar = tp.NameBimar & " (" & m.Tel & ")"
            End If
            If (m.Tozihat <> "") Then
                tp.NameBimar = tp.NameBimar & vbCrLf & m.Tozihat
            End If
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
            tp.ValAll = m.Factors.Select(Function(p) p.Work.Geimat * p.Ted).Sum()
            tp.Tazrig = 0
            tp.Visit = 0
            tp.sahm1 = 0
            tp.sahm2 = 0
            tp.Vasayel = 0
            tp.AmaliDr = 0
            tp.AmaliPr = 0
            tp.Tozihat = "-"
            If (m.Tozihat <> "") Then
                tp.Tozihat &= m.Tozihat
            End If
            tp.BimehVal = 0
            tp.ValKart = 0
            For Each f As Factor In m.Factors
                tp.Vasayel += f.GeimatVasayel

                Dim w As Work = db.Works.Single(Function(p) p.id = f.Workid)
                tp.sahm1 += f.FactorSahms.Where(Function(p) p.MemberId = id1).Select(Function(p) p.Val).Sum
                tp.sahm2 += f.FactorSahms.Where(Function(p) p.MemberId = id2).Select(Function(p) p.Val).Sum
                tp.ValKart += f.ValKarti
                tp.Tozihat &= "-" & f.tozihat
                Dim bim As Bimeh = db.Bimehs.First(Function(p) p.id = f.BimehId)
                'If bim.isPrimary = False Then
                tp.BimehVal += f.GeimatKasrBimeh
                '  End If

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
            db.TempValShifts.DeleteAllOnSubmit(db.TempValShifts)
            db.SubmitChanges()
            Dim Lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh = shiftDate And p.ShiftId = shiftid).Select(Function(p) p.PrId).Distinct.ToList
            '  Lst.AddRange(db.BarnamehMahanehs.Where(Function(p) p.tarikh = shiftDate And p.shift = shiftid).Select(Function(p) p.KadrId).Distinct)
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
                pp.Tarikh_Shift = shiftDate & "_" & db.Shifts.Single(Function(p) p.id = Val(shiftid)).name

                Dim karkard = ReportForm.FindPersonKarkard(perDate, shiftid, x)
                pp.Val = karkard.Karkard
                pp.ValSabet = If(karkard.Base = 0, karkard.Sabet, karkard.Base)
                db.TempValShifts.InsertOnSubmit(pp)
                db.SubmitChanges()
            Next
        End If

        Dim rp As New FastReport.Report
        rp.Load(asli.add & "\DB\Need\ShRiz.frx")
        rp.SetParameterValue("Tarikh1", perDate)
        rp.SetParameterValue("Tarikh2", perDate)
        rp.SetParameterValue("Zaman", Now.Hour.ToString("D2") & ":" & Now.Minute.ToString("D2"))
        rp.SetParameterValue("Tarikh", asli.FindPersianDAte(Now))
        rp.SetParameterValue("ConStr", asli.st)

        rp.PrintSettings.ShowDialog = True
        rp.Print()
    End Sub

    Private Sub ButtonX9_Click(sender As Object, e As EventArgs) Handles ButtonX9.Click
        Me.Visible = False
        DarooWorkSelectForm.Show()
    End Sub
    Private Sub NameFamily_TextChanged(sender As Object, e As EventArgs) Handles NameFamily.TextChanged

        GroupGrid.Visible = NameFamily.Text <> ""
        FaliyyatGrid.Visible = NameFamily.Text <> ""
        '   AutoFill(NameFamily.Text)
    End Sub
    Private Sub Search_LostFocus(sender As Object, e As EventArgs) Handles NameFamily.GotFocus
        InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("fa-IR"))
    End Sub
    Public Sub AutoFill(ByVal s As String)
        If s.Length = 2 Then
            Dim db As New MyDBDataContext(asli.st)
            Dim Names As New List(Of String)
            For Each sm As String In db.FactorGroups.Where(Function(p) p.NameFamily.Contains(s)).OrderByDescending(Function(p) db.FactorGroups.Where(Function(pp) pp.NameFamily = p.NameFamily).Count).Select(Function(p) p.NameFamily).Distinct
                If Names.Contains(sm) = False Then
                    Names.Add(sm)
                End If
            Next
            Dim NameSourcse As New AutoCompleteStringCollection
            NameSourcse.AddRange(Names.ToArray)
            NameFamily.AutoCompleteCustomSource = NameSourcse
            NameFamily.AutoCompleteMode = AutoCompleteMode.Suggest
            NameFamily.AutoCompleteSource = AutoCompleteSource.CustomSource
        Else
            If s.Length <= 3 Then
                NameFamily.AutoCompleteCustomSource = Nothing
                NameFamily.AutoCompleteMode = AutoCompleteMode.None
                NameFamily.AutoCompleteSource = AutoCompleteSource.None
            End If
        End If


    End Sub
    Private Sub ButtonX6_Click_1(sender As Object, e As EventArgs) Handles ButtonX6.Click
        Me.Visible = False
        SelectBimarName.ListNames.Text = tozihat.Text
        SelectBimarName.Show()
    End Sub
    Private Sub Sandog_Click(sender As Object, e As EventArgs) Handles Sandog.TextChanged
        LabelX19.Text = asli.Toletter(Val(Sandog.Text.Replace(",", "")))

    End Sub

    Private Sub ButtonX10_Click(sender As Object, e As EventArgs) Handles ButtonX10.Click
        ExpandablePanel1.Expanded = True
    End Sub

    Private Sub ExpandablePanel1_ExpandedChanged(sender As Object, e As ExpandedChangeEventArgs) Handles ExpandablePanel1.ExpandedChanged
        ExpandablePanel1.Visible = ExpandablePanel1.Expanded
        TextBoxX1.Text = ""
    End Sub

    Private Sub TextBoxX1_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX1.TextChanged
        If TextBoxX1.Text.Trim.Length > 2 Then
            Dim db As New MyDBDataContext(asli.st)
            DataGridViewX4.Rows.Clear()
            For Each x As FactorGroup In db.FactorGroups.Where(Function(p) p.NameFamily.Contains(TextBoxX1.Text)).OrderByDescending(Function(p) p.Tarikh)
                With DataGridViewX4
                    .Rows.Add(1)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).Value = x.Tarikh
                        Dim pm As String = "خانم "
                        If x.sex = 1 Then
                            pm = "آقای "
                        Else
                            If x.sex = 2 Then
                                pm = "کودک "
                            End If
                        End If
                        .Cells(1).Value = pm & x.NameFamily
                        Dim s As String = ""
                        For Each p As Factor In x.Factors
                            s &= "-" & p.tozihat
                        Next
                        If s.Trim.Length > 0 Then
                            s = s.Remove(0, 1)
                        End If
                        .Cells(2).Value = s
                    End With
                End With
            Next
        Else
            DataGridViewX4.Rows.Clear()
        End If
    End Sub

    Private Sub Bestan_ValueChanged(sender As Object, e As EventArgs) Handles Bestan.ValueChanged
        If Bestan.Value > 0 Then
            Bedeh.Enabled = False
        Else
            If Bestan.Value = 0 Then
                Bedeh.Enabled = True
                Bedeh.Value = 0
            Else
                Bestan.Value = 0
            End If

        End If
    End Sub

    Private Sub GabelPardakht_ValueChanged(sender As Object, e As EventArgs) Handles GabelPardakht.ValueChanged
        Dim db As New MyDBDataContext(asli.st)
    End Sub
    Public Sub CheckAndInsertHozorTbl(ByVal MemId As Integer, ByVal Tarikh As String, ByVal ShiftId As Integer, ByVal Sematid As Integer, Optional ByVal CheckOthers As Boolean = True)
        Dim db As New MyDBDataContext(asli.st)
        If MemId <> 0 Then

            If db.Hozors.Where(Function(p) p.SematId = Sematid And p.PrId = MemId And p.ShiftId = ShiftId And p.Tarikh = Tarikh).Count = 0 Then
                Dim s As New Hozor
                If db.Hozors.Count = 0 Then
                    s.id = 600001
                Else
                    s.id = db.Hozors.Select(Function(p) p.id).Max + 1
                End If
                s.Tarikh = Tarikh
                s.ShiftId = ShiftId
                s.PrId = MemId
                s.SematId = Sematid
                If db.Hozors.Where(Function(p) p.SematId = Sematid And p.ShiftId = ShiftId And p.Tarikh = Tarikh).Count = 0 Then
                    Dim dd() As String = db.Shifts.Single(Function(p) p.id = ShiftId).name.Split("-")
                    s.ZamanBegin = dd(0).Trim
                    s.ZamanEnd = dd(1).Trim
                    If db.ShiftSematVals.Where(Function(p) p.IsMashroot = False And p.ShiftId = ShiftId And p.SematId = Sematid).Count > 0 Then
                        s.Val = db.ShiftSematVals.Single(Function(p) p.IsMashroot = False And p.ShiftId = ShiftId And p.SematId = Sematid).ValSabet
                    Else
                        s.Val = 0
                    End If
                    s.ZamanLenghtPercent = 100
                Else
                    s.Val = 0
                    s.ZamanBegin = "00:00"
                    s.ZamanEnd = "00:00"
                    s.ZamanLenghtPercent = 0
                End If
                db.Hozors.InsertOnSubmit(s)
                db.SubmitChanges()
            End If
        End If
        If CheckOthers Then
            For Each m As BarnamehMahaneh In db.BarnamehMahanehs.Where(Function(p) p.tarikh = Tarikh And p.shift = ShiftId)
                If db.Hozors.Where(Function(p) p.PrId = m.KadrId And p.ShiftId = ShiftId And p.Tarikh = Tarikh And p.SematId = m.ShoglId And p.PrId = m.KadrId).Count = 0 Then
                    Dim s As New Hozor
                    If db.Hozors.Count = 0 Then
                        s.id = 600001
                    Else
                        s.id = db.Hozors.Select(Function(p) p.id).Max + 1
                    End If
                    s.Tarikh = Tarikh
                    s.ShiftId = ShiftId
                    s.PrId = m.KadrId
                    s.SematId = m.ShoglId
                    If db.Hozors.Where(Function(p) p.SematId = m.ShoglId And p.ShiftId = ShiftId And p.Tarikh = Tarikh).Count = 0 Then
                        Dim dd() As String = db.Shifts.Single(Function(p) p.id = ShiftId).name.Split("-")
                        s.ZamanBegin = dd(0).Trim
                        s.ZamanEnd = dd(1).Trim
                        If db.ShiftSematVals.Where(Function(p) p.IsMashroot = False And p.ShiftId = ShiftId And p.SematId = m.ShoglId).Count > 0 Then
                            s.Val = db.ShiftSematVals.Single(Function(p) p.IsMashroot = False And p.ShiftId = ShiftId And p.SematId = m.ShoglId).ValSabet
                        Else
                            s.Val = 0
                        End If
                        s.ZamanLenghtPercent = 100
                    Else
                        s.Val = 0
                        s.ZamanBegin = "00:00"
                        s.ZamanEnd = "00:00"
                        s.ZamanLenghtPercent = 0
                    End If
                    db.Hozors.InsertOnSubmit(s)
                    db.SubmitChanges()
                End If
            Next
        End If
    End Sub

    Private Sub ButtonX11_Click(sender As Object, e As EventArgs) Handles ButtonX11.Click
        ShowValKadrAlert.shiftid = shiftid
        ShowValKadrAlert.shiftDate = shiftDate
        ShowValKadrAlert.Show()
    End Sub

    Private Sub GabelPardakht_DoubleClick(sender As Object, e As EventArgs) Handles GabelPardakht.DoubleClick
    End Sub

    Private Sub Poz_DoubleClick(sender As Object, e As EventArgs) Handles Poz.DoubleClick
        Poz.Text = GabelPardakht.Text

    End Sub

    Private Sub TokenBtn_Click(sender As Object, e As EventArgs) Handles TokenBtn.Click
        TokenForm.factor = Me
        TokenForm.NezamId = NezamId
        TokenForm.Show()
    End Sub
    Public Function GetTwoInputs(ByRef value1 As String) As Boolean

        Dim title As String = "ورود مقادیر"
        Dim inputDialog As New Form With {
            .Text = title,
            .Size = New Size(400, 200),
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterScreen,
            .MinimizeBox = False,
            .MaximizeBox = False,
            .RightToLeft = RightToLeft.Yes,
            .RightToLeftLayout = True,
            .Font = New Font("Tahoma", 10),
            .BackgroundImage = My.Resources.abc
        }

        ' برچسب‌ها
        Dim label1 As New Label With {
            .Text = "کدملی:",
            .Location = New Point(20, 20),
            .Font = New Font("Tahoma", 10),
            .AutoSize = True
        }

        ' فیلدهای ورودی
        Dim textBox1 As New DoubleInput With {
            .Location = New Point(100, 20),
            .Width = 250,
            .Font = New Font("Tahoma", 10),
            .MaxValue = Double.MaxValue,
            .DisplayFormat = "0.############"
        }


        ' دکمه‌ها
        Dim buttonOk As New Button With {
            .Text = "تأیید",
            .Location = New Point(100, 110),
            .DialogResult = DialogResult.OK,
            .Font = New Font("Tahoma", 9)
        }
        Dim buttonCancel As New Button With {
            .Text = "لغو",
            .Location = New Point(200, 110),
            .DialogResult = DialogResult.Cancel,
            .Font = New Font("Tahoma", 9)
        }
        inputDialog.Controls.Add(label1)
        inputDialog.Controls.Add(textBox1)
        inputDialog.Controls.Add(buttonOk)
        inputDialog.Controls.Add(buttonCancel)
        inputDialog.AcceptButton = buttonOk
        inputDialog.CancelButton = buttonCancel

        If inputDialog.ShowDialog() = DialogResult.OK Then
            value1 = textBox1.Text
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub ButtonX12_Click(sender As Object, e As EventArgs) Handles ButtonX12.Click
        Dim Gf As New FactorGroup
        Dim db As New MyDBDataContext(Asli.st)
        If GroupIdFactor.Text.Trim <> "" Then
            Gf = db.FactorGroups.Single(Function(p) p.id = Val(GroupIdFactor.Text))
            Gf.sex = SexSel.SelectedIndex
            Gf.NameFamily = NameFamily.Text
            Gf.Tel = Tel.Text
            Gf.Tozihat = tozihat.Text
            Gf.shift = shiftid
            Gf.Tarikh = shiftDate
            Gf.Nation = NationalCode.Text
            Gf.PrimaryBimeh = PrimaryBimeh.SelectedItem.ToString
            db.SubmitChanges()
            ButtonX4_Click(sender, e)
        End If

    End Sub

End Class