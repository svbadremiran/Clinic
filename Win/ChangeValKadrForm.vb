Imports DevComponents.DotNetBar

Public Class ChangeValKadrForm
    Public ShiftDate As Atf.UI.DateTimeSelector

    Private Sub ChangeValKadrForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Asli.MizanM(Me)




        Asli.SetDefaultPersianCalander(ShiftDate, Now, Me, New Point(569, 45), 265)
        Dim db As New MyDBDataContext(Asli.st)
        Shift.Items.Clear()
        For Each sh As Shift In db.Shifts.OrderBy(Function(p) p.id)
            Shift.Items.Add(sh.name.Trim)
        Next

    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub


    Private Sub Okbtn_Click(sender As Object, e As EventArgs) Handles Okbtn.Click
        RDG.Visible = False
        RizDg.Visible = False
        NewKadrDg.Visible = False
        Dim perDate As String = Asli.FindPersianDAte(ShiftDate.Value)

        If Shift.SelectedItem Is Nothing = False Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            With RDG
                .Rows.Clear()
                For Each pmn As String In db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = perDate And p.Factor.FactorGroup.shift = db.Shifts.Single(Function(pl) pl.name.Trim = Shift.SelectedItem.ToString.Trim).id).Select(Function(p) p.MemberId.ToString & "_" & p.SematID.ToString).Distinct
                    .Rows.Add(1)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).Value = (.Index + 1).ToString
                        .Cells(0).ToolTipText = pmn
                        Dim ppb() As String = pmn.Split("_")
                        .Cells(1).Value = db.MemberDarmanghahs.Single(Function(p) p.id = Val(ppb(0))).family & " - " & db.MemberDarmanghahs.Single(Function(p) p.id = Val(ppb(0))).name
                        .Cells(1).ToolTipText = ppb(0)
                        .Cells(2).Value = db.Semats.Single(Function(P) P.id = Val(ppb(1))).name
                        .Cells(2).ToolTipText = ppb(1)
                        .Cells(3).Value = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = perDate And p.Factor.FactorGroup.shift = db.Shifts.Single(Function(pl) pl.name.Trim = Shift.SelectedItem.ToString.Trim).id And p.MemberId = Val(ppb(0)) And p.SematID = Val(ppb(1))).Select(Function(p) p.Val).Sum
                    End With
                Next
                .Visible = True
            End With
        End If
    End Sub

    Private Sub RDG_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles RDG.CellClick
        NewKadrDg.Visible = False
        RizDg.Visible = False
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim SematId As Integer = Val(RDG.Rows(e.RowIndex).Cells(2).ToolTipText)
            With NewKadrDg
                .Rows.Clear()
                For Each m As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) p.Member_Semats.Where(Function(pp) pp.SematID = SematId).Count > 0 And p.id <> Val(RDG.Rows(e.RowIndex).Cells(1).ToolTipText) And p.ShowIt = True).OrderBy(Function(p) p.family).ThenBy(Function(p) p.name)
                    .Rows.Add(1)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).Value = (.Index + 1).ToString
                        .Cells(0).ToolTipText = m.id.ToString
                        .Cells(1).Value = m.family & " - " & m.name
                        .Cells(1).ToolTipText = RDG.Rows(e.RowIndex).Cells(1).ToolTipText
                        .Cells(2).Value = db.Semats.Single(Function(p) p.id = SematId).name
                        .Cells(2).ToolTipText = SematId.ToString
                    End With
                Next
                .Visible = True
            End With
        End If
    End Sub

    Private Sub NewKadrDg_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles NewKadrDg.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            Dim NewKadr As Integer = Val(NewKadrDg.Rows(e.RowIndex).Cells(0).ToolTipText.ToString)
            Dim CurKadr As Integer = Val(NewKadrDg.Rows(e.RowIndex).Cells(1).ToolTipText.ToString)
            Dim CurSematId As Integer = Val(NewKadrDg.Rows(e.RowIndex).Cells(2).ToolTipText.ToString)
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim mmmm As Integer = 0
            Dim perDate As String = Asli.FindPersianDAte(ShiftDate.Value)

            With RizDg
                .Rows.Clear()
                For Each pm As FactorSahm In db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = perDate And p.Factor.FactorGroup.shift = db.Shifts.Single(Function(pl) pl.name.Trim = Shift.SelectedItem.ToString.Trim).id And p.MemberId = CurKadr And p.SematID = CurSematId).OrderBy(Function(p) p.Factor.FactorGroup.id)
                    .Rows.Add(1)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).ToolTipText = pm.id
                        .Cells(1).ToolTipText = NewKadr.ToString
                        .Cells(0).Value = (.Index + 1).ToString
                        .Cells(1).Value = pm.Factor.FactorGroup.NameFamily
                        .Cells(2).Value = pm.Factor.tozihat
                        .Cells(2).ToolTipText = CurKadr
                        .Cells(3).Value = (pm.Factor.Pardakhti - pm.Factor.GeimatVasayel)
                        .Cells(4).Value = pm.Val
                        mmmm += pm.Val
                        .Cells(5).Value = True
                    End With
                Next
                .Visible = True
                Sum.Text = mmmm.tostring("n0")
            End With
        End If
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        ButtonX2.Enabled = False
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim Cur As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = Val(RizDg.Rows(0).Cells(2).ToolTipText))
        Dim NewK As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = Val(RizDg.Rows(0).Cells(1).ToolTipText))
        MessageBoxEx.EnableGlass = False
        MessageBoxEx.TextMarkupEnabled = True
        If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("آیا برای انتقال مبالغ انتخابی بالا از سهم کارکرد " & Cur.family & " - " & Cur.name & " به " & NewK.family & " - " & NewK.name & " اطمینان دارید؟  ") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then
            For i As Integer = 0 To RizDg.Rows.Count - 1
                If RizDg.Rows(i).Cells(5).Value = True Then
                    Dim bbbb As Integer = Val(RizDg.Rows(i).Cells(0).ToolTipText)
                    Dim f As FactorSahm = db.FactorSahms.Single(Function(p) p.id = bbbb)
                    f.MemberId = Val(RizDg.Rows(i).Cells(1).ToolTipText)
                    FactorsForm.CheckAndInsertHozorTbl(f.MemberId, f.Factor.FactorGroup.Tarikh, f.Factor.FactorGroup.shift, f.SematID, False)
                    db.SubmitChanges()
                    Okbtn_Click(ButtonX2, e)
                End If
            Next
        End If

    End Sub

    Private Sub RizDg_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles RizDg.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            RizDg.Rows(e.RowIndex).Cells(5).Value = Not Convert.ToBoolean(RizDg.Rows(e.RowIndex).Cells(5).Value)
            Dim sign As Integer = 1
            If Convert.ToBoolean(RizDg.Rows(e.RowIndex).Cells(5).Value) = False Then
                sign = -1
            End If
            Sum.Text = (Val(Sum.Text.Replace(",", "")) + sign * Val(RizDg.Rows(e.RowIndex).Cells(4).Value)).ToString("n0")
        Else
            If e.RowIndex = -1 And e.ColumnIndex = 5 Then
                Dim flag As Boolean = Not Convert.ToBoolean(RizDg.Rows(0).Cells(5).Value)
                For i As Integer = 0 To RizDg.Rows.Count - 1
                    RizDg.Rows(i).Cells(5).Value = flag
                    Dim sign As Integer = 1
                    If flag = False Then
                        sign = -1
                    End If
                    Sum.Text = (Val(Sum.Text.Replace(",", "")) + sign * Val(RizDg.Rows(i).Cells(4).Value)).ToString("n0")
                Next
            End If
        End If
    End Sub

    Private Sub RizDg_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles RizDg.RowsAdded
        ButtonX2.Enabled = RizDg.Rows.Count > 0

    End Sub

    Private Sub ButtonX2_EnabledChanged(sender As Object, e As EventArgs) Handles ButtonX2.EnabledChanged
        If ButtonX2.Enabled = False Then
            Sum.Text = "0"
        End If
    End Sub

    Private Sub ButtonX3_Click(sender As Object, e As EventArgs) Handles ButtonX3.Click
        Me.Close()
        SabetForm.Show()
    End Sub
End Class