

Imports AmirCalendar

Public Class SabetForm
    Dim dtt As Atf.UI.DateTimeSelector
    Public edited As Boolean = False
    Private Sub SabetForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim db As New MyDBDataContext(Asli.st)
        Asli.SetDefaultPersianCalander(dtt, Now, Me, New Point(520, 48), 125)
        Asli.Mizan(Me)
        Shifts.DisplayMember = "Text"
        Shifts.ValueMember = "Value"
        For Each p As Shift In db.Shifts
            Shifts.Items.Add(New With {.Text = p.name, .Value = p.id})
        Next
        SematHa.DisplayMember = "Text"
        SematHa.ValueMember = "Value"
        For Each p As Semat In db.Semats
            SematHa.Items.Add(New With {.Text = p.name, .Value = p.id})
        Next

    End Sub

    Private Sub ButtonX7_Click(sender As Object, e As EventArgs) Handles ButtonX7.Click
        DataGridViewX1.Rows.Clear()
        Dim perDate As String = Asli.FindPersianDAte(dtt.Value)

        Dim SematId As Integer = Val(SematHa.SelectedItem.Value.ToString)
        Dim ShiftId As Integer = Val(Shifts.SelectedItem.Value.ToString)
        Dim Tarikh As String = perDate
        FactorsForm.CheckAndInsertHozorTbl(0, Tarikh, ShiftId, 0)
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        For Each sabet As Hozor In db.Hozors.Where(Function(p) p.ShiftId = ShiftId And p.Tarikh = Tarikh And p.SematId = SematId)
            With DataGridViewX1
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = sabet.MemberDarmanghah.name & "-" & sabet.MemberDarmanghah.family
                    .Cells(0).ToolTipText = sabet.id.ToString
                    .Cells(1).Value = sabet.Tarikh
                    .Cells(2).Value = sabet.ZamanBegin
                    .Cells(3).Value = sabet.Tarikh
                    If (sabet.ZamanBegin > sabet.ZamanEnd) Then
                        .Cells(3).Value = Asli.FindPersianDAte(Asli.FindMiladiDate(sabet.Tarikh).AddDays(1))
                    End If
                    .Cells(4).Value = sabet.ZamanEnd
                End With
            End With
        Next
        edited = True
    End Sub

    Private Sub Shifts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Shifts.SelectedIndexChanged, SematHa.SelectedIndexChanged
        If Shifts.SelectedItem Is Nothing = False And SematHa.SelectedItem Is Nothing = False Then
            ButtonX7.Enabled = True
        Else
            ButtonX7.Enabled = False
        End If
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        Asli.ribb.Enabled = True
    End Sub

    Private Sub DataGridViewX1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewX1.CellClick
        If (e.RowIndex = 2 Or e.RowIndex = 4) And e.ColumnIndex >= 0 Then
            DataGridViewX1.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.White
        Else
            If e.ColumnIndex = 5 And e.RowIndex >= 0 Then
                DataGridViewX1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = Not (Convert.ToBoolean(DataGridViewX1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value))
            End If
        End If
    End Sub

    Private Sub DataGridViewX1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewX1.CellValueChanged
        If edited And (e.ColumnIndex = 2 Or e.ColumnIndex = 4) Then
            Dim s() As String = DataGridViewX1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString.Split(":")
            Dim sb As Integer = Val(s(0)), se As Integer = Val(s(1))
            If (sb < 0 Or sb > 23) Or (se < 0 Or se > 59) Then
                Asli.mn.Text = "مقدار وارد شده برای زمان صحیح نمی باشد"
                DataGridViewX1.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.Red
            End If
        End If

    End Sub

    Private Sub ButtonX7_EnabledChanged(sender As Object, e As EventArgs) Handles ButtonX7.EnabledChanged
        ButtonX2.Enabled = ButtonX7.Enabled
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Dim flag As Boolean = True
        Dim Shiftname As String = Shifts.SelectedItem.Text
        Dim perDate As String = Asli.FindPersianDAte(dtt.Value)

        For i As Integer = 0 To DataGridViewX1.Rows.Count - 1
            For j As Integer = 2 To 4 Step 2
                If DataGridViewX1.Rows(i).Cells(j).Style.BackColor = Color.Red Then
                    flag = False
                    Exit For
                End If
            Next
        Next
        If flag = False Then
            Asli.mn.Text = "لطفا خطاهای مشخص شده در فرمت زمانهای ورودی را اصلاح فرمایید"
        End If
        If flag Then
            For i As Integer = 0 To DataGridViewX1.Rows.Count - 1
                Dim d1b As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(1).Value.ToString, DataGridViewX1.Rows(i).Cells(2).Value.ToString)
                Dim d1e As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(3).Value.ToString, DataGridViewX1.Rows(i).Cells(4).Value.ToString)
                If (d1b > d1e) Then
                    flag = False
                    Asli.mn.Text = "تاریخ پایان نمی تواند کوچکتر از تاریخ شروع باشد"
                    Exit For
                End If

                For j As Integer = 0 To DataGridViewX1.Rows.Count - 1
                    If (i <> j And Convert.ToBoolean(DataGridViewX1.Rows(j).Cells(5).Value) = False) Then
                        Dim d2b As DateTime = SetDateTime(DataGridViewX1.Rows(j).Cells(1).Value.ToString, DataGridViewX1.Rows(j).Cells(2).Value.ToString)
                        Dim d2e As DateTime = SetDateTime(DataGridViewX1.Rows(j).Cells(3).Value.ToString, DataGridViewX1.Rows(j).Cells(4).Value.ToString)
                        If (ReturnHamposhani(d1b, d1e, d2b, d2e)) Then
                            flag = False
                            Asli.mn.Text = "زمانهای وارد شده همپوشانی دارند.  زمانهای ثبت شده می بایستی اشتراک نداشته باشند"
                            Exit For
                        End If
                    End If
                Next
            Next

        End If
        If flag Then

            Dim shiftSaat() As String = Shifts.SelectedItem.Text.ToString.ToString.Split("-")
            Dim shiftbegin As DateTime = SetDateTime(perDate, shiftSaat(0))
            Dim shiftEnd As DateTime = SetDateTime(perDate, shiftSaat(1))
            If (shiftSaat(0) > shiftSaat(1)) Then
                shiftEnd = shiftEnd.AddDays(1)
            End If
            For i As Integer = 0 To DataGridViewX1.Rows.Count - 1
                Dim d1b As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(1).Value.ToString, DataGridViewX1.Rows(i).Cells(2).Value.ToString)
                Dim d1e As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(3).Value.ToString, DataGridViewX1.Rows(i).Cells(4).Value.ToString)
                If (Not (d1b >= shiftbegin And d1b <= shiftEnd And d1e >= shiftbegin And d1e <= shiftEnd)) And Convert.ToBoolean(DataGridViewX1.Rows(i).Cells(5).Value) = False Then
                    flag = False
                    Asli.mn.Text = "زمانهای وارد شده میبایستی جزو زمانهای شیفت جاری باشد"
                    Exit For
                End If
            Next
        End If
        If flag Then
            Dim shiftSaat() As String = Shiftname.ToString.Split("-")
            Dim shiftbegin As DateTime = SetDateTime(perDate, shiftSaat(0))
            Dim shiftEnd As DateTime = SetDateTime(perDate, shiftSaat(1))
            If (shiftSaat(0) > shiftSaat(1)) Then
                shiftEnd = shiftEnd.AddDays(1)
            End If
            Dim ts As TimeSpan = New TimeSpan
            ts = shiftEnd - shiftbegin
            Dim LenghtShift = ts.TotalMinutes
            Dim enteredtimes As Integer = 0
            For i As Integer = 0 To DataGridViewX1.Rows.Count - 1
                If Convert.ToBoolean(DataGridViewX1.Rows(i).Cells(5).Value) = False Then
                    Dim d1b As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(1).Value.ToString, DataGridViewX1.Rows(i).Cells(2).Value.ToString)
                    Dim d1e As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(3).Value.ToString, DataGridViewX1.Rows(i).Cells(4).Value.ToString)
                    ts = d1e - d1b
                    enteredtimes += ts.TotalMinutes
                End If
            Next
            If enteredtimes <> LenghtShift Then
                Asli.mn.Text = "بازه های زمانی وارد شده کل شیفت را پوشش نمی دهند"
                flag = False
            End If
        End If
        If flag Then
            For i As Integer = 0 To DataGridViewX1.Rows.Count - 1
                With DataGridViewX1.Rows(i)
                    Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
                    Dim s As Hozor = db.Hozors.Single(Function(p) p.id = Val(.Cells(0).ToolTipText.ToString))
                    If Convert.ToBoolean(DataGridViewX1.Rows(i).Cells(5).Value) = False Then
                        s.ZamanBegin = .Cells(2).Value.ToString
                        s.ZamanEnd = .Cells(4).Value.ToString
                        Dim shiftSaat() As String = Shiftname.Split("-")
                        Dim shiftbegin As DateTime = SetDateTime(perDate, shiftSaat(0))
                        Dim shiftEnd As DateTime = SetDateTime(perDate, shiftSaat(1))
                        If (shiftSaat(0) > shiftSaat(1)) Then
                            shiftEnd = shiftEnd.AddDays(1)
                        End If
                        Dim ts As TimeSpan = New TimeSpan
                        ts = shiftEnd - shiftbegin
                        Dim LenghtShift = ts.TotalMinutes
                        Dim d1b As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(1).Value.ToString, DataGridViewX1.Rows(i).Cells(2).Value.ToString)
                        Dim d1e As DateTime = SetDateTime(DataGridViewX1.Rows(i).Cells(3).Value.ToString, DataGridViewX1.Rows(i).Cells(4).Value.ToString)
                        ts = d1e - d1b

                        s.ZamanLenghtPercent = Math.Round(ts.TotalMinutes / LenghtShift, 2) * 100
                        If db.ShiftSematVals.Where(Function(p) p.IsMashroot = False And p.ShiftId = s.ShiftId And p.SematId = s.SematId).Count > 0 Then
                            s.Val = Convert.ToDecimal(db.ShiftSematVals.Single(Function(p) p.IsMashroot = False And p.ShiftId = s.ShiftId And p.SematId = s.SematId).ValSabet * s.ZamanLenghtPercent / 100)
                        Else
                            s.Val = 0
                        End If
                    Else
                        db.Hozors.DeleteOnSubmit(s)
                    End If
                    db.SubmitChanges()

                End With
            Next
            Shifts.SelectedItem = Nothing
            Shifts.Text = "انتخاب شیفت..."

            SematHa.SelectedItem = Nothing
            SematHa.Text = "انتخاب سمت..."
            DataGridViewX1.Rows.Clear()
        End If
    End Sub
    Public Function SetDateTime(ByVal tarikh As String, ByVal saat As String)
        Dim d As DateTime = Asli.FindMiladiDate(tarikh)
        Dim s() As String = saat.Split(":")
        d = d.AddHours(Val(s(0)))
        d = d.AddMinutes(Val(s(1)))
        Return d
    End Function
    Public Function ReturnHamposhani(ByVal d1b As DateTime, ByVal d1e As DateTime, ByVal d2b As DateTime, ByVal d2e As DateTime) As Boolean
        Return d1b < d2b And d2b < d1e
    End Function
End Class