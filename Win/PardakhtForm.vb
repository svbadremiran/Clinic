Imports DevComponents.DotNetBar

Public Class PardakhtForm

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub

    Private Sub KId_TextChanged(sender As Object, e As EventArgs) Handles KId.TextChanged
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Grid2.Rows.Clear()
        If KId.Text <> "" Then

            Dim mm As AmirCalendar.FarsiDate = New AmirCalendar.FarsiDate
            mm.FarsiSelectedDate = asli.FindPersianDAte(Now)
            mm.Format = AmirCalendar.DateFormat.Short
            mm.Theme = AmirCalendar.CalendarTheme.Blue

            GroupPanel1.Visible = True
            Dim allPardakHT As Int64 = 0
            Dim allKarkard As Int64 = 0
            If db.FactorSahms.Where(Function(pp) pp.MemberId = Val(KId.Text)).Count > 0 Then
                allKarkard = db.FactorSahms.Where(Function(pp) pp.MemberId = Val(KId.Text)).Select(Function(pp) pp.Val).Sum
            End If
            If db.Pardakhts.Where(Function(pp) pp.MemberId = Val(KId.Text)).Count > 0 Then
                allPardakHT = db.Pardakhts.Where(Function(pp) pp.MemberId = Val(KId.Text)).Select(Function(pp) pp.val).Sum
            End If
            DoubleInput4.Value = allKarkard
            DoubleInput3.Value = allPardakHT
            Kname.Text = db.MemberDarmanghahs.Single(Function(p) p.id = Val(KId.Text)).family + " - " + db.MemberDarmanghahs.Single(Function(p) p.id = Val(KId.Text)).name
            Dim i As Integer = 0
            For Each t As Pardakht In db.Pardakhts.Where(Function(p) p.MemberId = Val(KId.Text)).OrderByDescending(Function(p) p.Tarikh).Take(50)
                Grid2.Rows.Add(1)
                With Grid2.Rows(i)
                    .Cells(0).Value = (i + 1).ToString
                    .Cells(1).Value = asli.FindPersianDAte(t.Tarikh)
                    .Cells(2).Value = t.val.ToString("N0")
                    .Cells(3).Value = t.Tozihat
                    .Cells(0).ToolTipText = t.id.ToString
                End With
                i += 1
            Next
        Else
            GroupPanel1.Visible = False
            Kname.Text = ""
            Dim mm As AmirCalendar.FarsiDate = New AmirCalendar.FarsiDate
            mm.FarsiSelectedDate = asli.FindPersianDAte(Now)
            mm.Format = AmirCalendar.DateFormat.Short
            mm.Theme = AmirCalendar.CalendarTheme.Blue
            DoubleInput4.Value = 0
            DoubleInput3.Value = 0
        End If

    End Sub

    Private Sub PardakhtForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        UpdateRight("")
    End Sub

    Private Sub KodPardakht_TextChanged(sender As Object, e As EventArgs) Handles KodPardakht.TextChanged
        If KodPardakht.Text <> "" Then
            ButtonX2.Enabled = True
            Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
            Dim p As Pardakht = db.Pardakhts.Single(Function(pp) pp.id = Val(KodPardakht.Text))
            Dim mm As AmirCalendar.FarsiDate = New AmirCalendar.FarsiDate
            mm.FarsiSelectedDate = asli.FindPersianDAte(p.Tarikh)
            mm.Format = AmirCalendar.DateFormat.Short
            mm.Theme = AmirCalendar.CalendarTheme.Blue
            FarsiCalendar1.Value = mm
            DoubleInput1.Value = p.val
            If p.Tozihat.ToString <> "" Then
                TextBoxX2.Text = p.Tozihat
            Else
                TextBoxX2.Text = "---"
            End If
        Else
            ButtonX2.Enabled = False
            TextBoxX2.Text = "---"
            Dim mm As AmirCalendar.FarsiDate = New AmirCalendar.FarsiDate
            mm.FarsiSelectedDate = asli.FindPersianDAte(Now)
            mm.Format = AmirCalendar.DateFormat.Short
            mm.Theme = AmirCalendar.CalendarTheme.Blue
            FarsiCalendar1.Value = mm
            DoubleInput1.Value = 0
        End If
    End Sub
    Sub UpdateRight(ByVal s As String)
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim mm As IQueryable(Of MemberDarmanghah) = db.MemberDarmanghahs.Where(Function(p) p.ShowIt = True)
        If s.Trim <> "" Then
            mm = mm.Where(Function(p) (p.name & " " & p.family).ToString.Contains(s))
        End If
        mm = mm.OrderBy(Function(p) p.family).ThenBy(Function(p) p.name)
        DataGridViewX1.Rows.Clear()
        Dim i As Integer = 0
        With DataGridViewX1
            For Each n As MemberDarmanghah In mm
                .Rows.Add(1)
                With .Rows(i)
                    .Cells(0).Value = n.family + " " + n.name
                    .Cells(0).ToolTipText = n.id
                    Dim allPardakHT As Int64 = 0
                    Dim allKarkard As Int64 = 0
                    '  If db.Factors.Where(Function(p) p.MemberId = Val(KId.Text)).Count > 0 Then
                    '     allKarkard = db.Factors.Where(Function(p) p.MemberId = Val(KId.Text)).Select(Function(p) p.ValMember).Sum
                    '  End If
                    If db.Pardakhts.Where(Function(p) p.MemberId = Val(KId.Text)).Count > 0 Then
                        allPardakHT = db.Pardakhts.Where(Function(p) p.MemberId = Val(KId.Text)).Select(Function(p) p.val).Sum
                    End If
                    .Cells(1).Value = allKarkard - allPardakHT
                End With
                i += 1
            Next
        End With
    End Sub

    Private Sub DoubleInput2_ValueChanged(sender As Object, e As EventArgs) Handles DoubleInput2.ValueChanged
        LabelX9.Text = asli.Toletter(DoubleInput2.Value)
    End Sub

    Private Sub DoubleInput3_ValueChanged(sender As Object, e As EventArgs) Handles DoubleInput3.ValueChanged, DoubleInput4.ValueChanged
        DoubleInput2.Value = DoubleInput4.Value - DoubleInput3.Value
    End Sub

    Private Sub GroupPanel1_Click(sender As Object, e As EventArgs) Handles GroupPanel1.Click

    End Sub

    Private Sub ButtonX3_Click(sender As Object, e As EventArgs) Handles ButtonX3.Click
        Dim p As Pardakht = New Pardakht
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If KodPardakht.Text.Trim <> "" Then
            p = db.Pardakhts.Single(Function(pp) pp.id = Val(KodPardakht.Text))
        Else
            If db.Pardakhts.Count > 0 Then
                p.id = db.Pardakhts.Select(Function(pp) pp.id).Max + 1
            Else
                p.id = 100001
            End If
        End If
        p.MemberId = Val(KId.Text)
        p.Tarikh = FarsiCalendar1.Value.GregorianSelectedDate
        p.val = DoubleInput1.Value
        p.Tozihat = TextBoxX2.Text
        If KodPardakht.Text.Trim = "" Then
            db.Pardakhts.InsertOnSubmit(p)
        End If
        db.SubmitChanges()
        KId.Text = ""
        KId.Text = p.MemberId.ToString


        Dim allPardakHT As Int64 = 0
        Dim allKarkard As Int64 = 0
        '  If db.Factors.Where(Function(pp) pp.MemberId = Val(KId.Text)).Count > 0 Then
        '   allKarkard = db.Factors.Where(Function(pp) pp.MemberId = Val(KId.Text)).Select(Function(pp) pp.ValMember).Sum
        ' End If
        If db.Pardakhts.Where(Function(pp) pp.MemberId = Val(KId.Text)).Count > 0 Then
            allPardakHT = db.Pardakhts.Where(Function(pp) pp.MemberId = Val(KId.Text)).Select(Function(pp) pp.val).Sum
        End If
        DoubleInput4.Value = allKarkard
        DoubleInput3.Value = allPardakHT
        KodPardakht.Text = ""
    End Sub

    Private Sub GroupPanel1_VisibleChanged(sender As Object, e As EventArgs) Handles GroupPanel1.VisibleChanged
        Grid2.Visible = GroupPanel1.Visible
    End Sub

    Private Sub DataGridViewX1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewX1.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            KId.Text = DataGridViewX1.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub
    Private Sub Grid2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            KodPardakht.Text = Grid2.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub

    Private Sub Kname_TextChanged(sender As Object, e As EventArgs) Handles Kname.TextChanged

    End Sub

    Private Sub DoubleInput1_ValueChanged(sender As Object, e As EventArgs) Handles DoubleInput1.ValueChanged
        If DoubleInput1.Value > 0 Then
            asli.mn.Text = asli.Toletter(DoubleInput1.Value)
        End If

    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        MessageBoxEx.EnableGlass = False
        MessageBoxEx.TextMarkupEnabled = True
        If MessageBoxEx.Show(Me, "<div direction='right'><font face='Tahoma'> " & asli.ReversString(" آیا برای حذف پرداخت مورد نظر مطمئن هستید؟") & "</font></div>", "<font face='Tahoma'>اخطار</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, True) = Windows.Forms.DialogResult.Yes Then
            Dim pa As Pardakht = db.Pardakhts.Single(Function(p) p.id = Val(KodPardakht.Text))
            db.Pardakhts.DeleteOnSubmit(pa)
            db.SubmitChanges()
            KodPardakht.Text = ""
            Dim pn As String = KId.Text
            KId.Text = ""
            KId.Text = pn
        End If
    End Sub

    Private Sub TextBoxX1_TextChanged(sender As Object, e As EventArgs) Handles TextBoxX1.TextChanged
        UpdateRight(TextBoxX1.Text)
    End Sub
End Class