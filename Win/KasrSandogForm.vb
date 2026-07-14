Imports AmirCalendar
Imports DevComponents.DotNetBar

Public Class KasrSandogForm
    Dim KasrDAte As Atf.UI.DateTimeSelector
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim perDate As String = Asli.FindPersianDAte(KasrDAte.Value)

        If KasrShift.SelectedItem Is Nothing = True Or KasrType.SelectedItem Is Nothing Or KarsVal.Value = 0 Then
            Asli.mn.Text = "اطلاعات کامل وارد نشده است."
            Exit Sub
        End If
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        If KasrId.Text.Trim.Length = 0 And db.Kasrs.Where(Function(p) p.Tarikh = perDate And p.Shift = db.Shifts.Single(Function(pp) pp.name.Trim = KasrShift.SelectedItem.ToString).name And (p.TypeKasr = 1 Or p.TypeKasr = 2)).Count > 0 Then
            Asli.mn.Text = "برای هر شیفت فقط یک مورد می توان کسر یا اضافه صندوق ثبت نمود."
            Exit Sub
        End If
        If KasrId.Text.Trim.Length > 0 And db.Kasrs.Where(Function(p) p.Tarikh = perDate And p.Shift = db.Shifts.Single(Function(pp) pp.name.Trim = KasrShift.SelectedItem.ToString).name And p.id.ToString <> KasrId.Text And (p.TypeKasr = 1 Or p.TypeKasr = 2)).Count > 0 Then
            Asli.mn.Text = "برای هر شیفت فقط یک مورد می توان کسر یا اضافه صندوق ثبت نمود."
            Exit Sub
        End If
        Dim k As Kasr = New Kasr
        If KasrId.Text.Trim.Length > 0 Then
            k = db.Kasrs.Single(Function(p) p.id = Val(KasrId.Text))
        Else
            If db.Kasrs.Count > 0 Then
                k.id = db.Kasrs.Select(Function(p) p.id).Max + 1
            Else
                k.id = 1000
            End If
        End If

        k.Tarikh = perDate
        k.Shift = db.Shifts.Single(Function(p) p.name.Trim = KasrShift.SelectedItem.ToString.Trim).name
        k.Type = KasrType.SelectedIndex

        k.Val = KarsVal.Value
        k.Karbar = Asli.logi.name
        k.Tarikh_Shift = perDate & "_" & db.Shifts.Single(Function(p) p.name.Trim = KasrShift.SelectedItem.ToString.Trim).name
        k.TypeKasr = KasrType.SelectedIndex + 1
        If KasrType.SelectedIndex = 0 Then
            k.Onvan = "کسر از صندوق"
            k.Val = -Math.Abs(k.Val)
        Else
            k.Onvan = "اضافه صندوق"
            k.Val = Math.Abs(k.Val)
        End If
        k.Tozihat = KasrTozih.Text
        If KasrId.Text.Trim.Length = 0 Then
            db.Kasrs.InsertOnSubmit(k)
        End If
        db.SubmitChanges()
        UpdateKasrs("")
        KasrType.SelectedItem = Nothing
        KarsVal.Value = 0
        KasrTozih.Text = ""
        KasrId.Text = ""
    End Sub
    Public Sub UpdateKasrs(ByVal s As String)
        DG.Rows.Clear()
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim kkk As IQueryable(Of Kasr) = db.Kasrs.Where(Function(p) p.TypeKasr = 1 Or p.TypeKasr = 2).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        If KasrDAte.Enabled = True Then
            If s.Trim.Length > 0 Then
                kkk = db.Kasrs.Where(Function(p) p.Tarikh.Contains(s) And (p.TypeKasr = 1 Or p.TypeKasr = 2)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
            End If
        Else
            Dim perDate As String = Asli.FindPersianDAte(KasrDAte.Value)

            kkk = db.Kasrs.Where(Function(p) p.Tarikh = perDate And p.Shift.Trim = KasrShift.SelectedItem.ToString.Trim And (p.TypeKasr = 1 Or p.TypeKasr = 2)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        End If
        For Each k As Kasr In kkk
            With DG
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = (.Index + 1).ToString
                    .Cells(0).ToolTipText = k.id.ToString
                    .Cells(1).Value = k.Tarikh
                    .Cells(6).Value = k.Tozihat
                    .Cells(2).Value = db.Shifts.Single(Function(p) p.name = k.Shift).name
                    .Cells(3).Value = "کسر از صندوق"
                    .Cells(3).Style.BackColor = Color.Red
                    .Cells(3).Style.ForeColor = Color.White
                    If k.Type = 1 Then
                        .Cells(3).Value = "اضافه صندوق"
                        .Cells(3).Style.BackColor = Color.Green
                    End If
                    .Cells(4).Value = Math.Abs(k.Val)
                    .Cells(5).Value = k.Karbar
                End With
            End With
        Next
    End Sub
    Public Sub UpdateBedehis(ByVal s As String)
        BedGrid.Rows.Clear()
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim kkk As IQueryable(Of Kasr) = db.Kasrs.Where(Function(p) p.TypeKasr = 5 And ((p.Val + db.Kasrs.Where(Function(pp) pp.TypeKasr = 6 And pp.BedehiId = p.id).Select(Function(pp) pp.Val).Sum <> 0) Or db.Kasrs.Where(Function(pp) pp.BedehiId = p.id).Count = 0)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        If s.Trim.Length > 0 Then
            kkk = db.Kasrs.Where(Function(p) (p.Tarikh.Contains(s) Or p.Val.ToString.Contains(s) Or p.Tozihat.Contains(s)) And p.TypeKasr = 5 And ((p.Val + db.Kasrs.Where(Function(pp) pp.TypeKasr = 6 And pp.BedehiId = p.id).Select(Function(pp) pp.Val).Sum <> 0) Or db.Kasrs.Where(Function(pp) pp.BedehiId = p.id).Count = 0)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        End If
        For Each k As Kasr In kkk
            With BedGrid
                .Rows.Add(1)

                With .Rows(.Rows.Count - 1)

                    .Cells(0).ToolTipText = k.id.ToString
                    .Cells(0).Value = k.Tarikh
                    .Cells(3).Value = k.Tozihat
                    .Cells(1).Value = db.Shifts.Single(Function(p) p.name = k.Shift).name

                    Dim ppp As Integer = k.Val
                    If db.Kasrs.Where(Function(pp) pp.BedehiId = k.id And pp.TypeKasr = 6).Count > 0 Then
                        ppp += db.Kasrs.Where(Function(pp) pp.TypeKasr = 6 And pp.BedehiId = k.id).Select(Function(pp) pp.Val).Sum
                    End If

                    .Cells(2).Value = Math.Abs(ppp)
                    .Cells(2).Style.ForeColor = Color.White
                    If ppp < 0 Then
                        .Cells(2).Style.BackColor = Color.Green
                        .Cells(2).ToolTipText = "بستانکاری درمانگاه از بیمار"
                    Else
                        .Cells(2).Style.BackColor = Color.Red
                        .Cells(2).ToolTipText = "بدهکاری درمانگاه به بیمار"
                    End If

                End With
            End With
        Next
    End Sub
    Public Sub UpdateTasviey(ByVal s As String)
        TasGrid.Rows.Clear()
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim kkk As IQueryable(Of Kasr) = db.Kasrs.Where(Function(p) p.TypeKasr = 6).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        If s.Trim.Length > 0 Then
            kkk = db.Kasrs.Where(Function(p) (p.Tarikh.Contains(s) Or p.Val.ToString.Contains(s) Or p.Tozihat.Contains(s)) And p.TypeKasr = 6).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        End If
        For Each k As Kasr In kkk
            With TasGrid
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)

                    .Cells(0).ToolTipText = k.id.ToString
                    .Cells(0).Value = (.Index + 1).ToString
                    .Cells(1).Value = k.Tarikh
                    .Cells(2).Value = k.Shift
                    .Cells(3).Value = Math.Abs(k.Val)
                    .Cells(3).Style.ForeColor = Color.White
                    If k.Val > 0 Then
                        .Cells(3).Style.BackColor = Color.Green
                        .Cells(3).ToolTipText = "دریافت شده از بیمار "
                    Else
                        .Cells(3).Style.BackColor = Color.Red
                        .Cells(3).ToolTipText = "پرداخت شده به بیمار"
                    End If
                    .Cells(4).Value = k.Karbar
                    .Cells(5).Value = k.Tozihat
                End With
            End With
        Next
    End Sub
    Public Sub UpdateKasrs2(ByVal s As String)
        HazGrid.Rows.Clear()
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim kkk As IQueryable(Of Kasr) = db.Kasrs.Where(Function(p) p.TypeKasr = 3 Or p.TypeKasr = 4).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        If KasrDAte.Enabled = True Then
            If s.Trim.Length > 0 Then
                kkk = db.Kasrs.Where(Function(p) p.Tarikh.Contains(s) And (p.TypeKasr = 3 Or p.TypeKasr = 4)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
            End If
        Else
            Dim perDate As String = Asli.FindPersianDAte(KasrDAte.Value)

            kkk = db.Kasrs.Where(Function(p) p.Tarikh = perDate And p.Shift.Trim = KasrShift.SelectedItem.ToString.Trim And (p.TypeKasr = 3 Or p.TypeKasr = 4)).OrderByDescending(Function(p) p.Tarikh).ThenByDescending(Function(p) p.Shift).Take(100)
        End If
        For Each k As Kasr In kkk
            With HazGrid
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = (.Index + 1).ToString
                    .Cells(0).ToolTipText = k.id.ToString
                    .Cells(1).Value = k.Tarikh
                    .Cells(6).Value = k.Tozihat
                    .Cells(2).Value = db.Shifts.Single(Function(p) p.name = k.Shift).name
                    .Cells(3).Value = "هزینه"
                    .Cells(3).Style.BackColor = Color.Red
                    .Cells(3).Style.ForeColor = Color.White
                    If k.Type = 1 Then
                        .Cells(3).Value = "دریافت"
                        .Cells(3).Style.BackColor = Color.Green
                    End If
                    .Cells(4).Value = Math.Abs(k.Val)
                    .Cells(5).Value = k.Karbar
                End With
            End With
        Next
    End Sub
    Private Sub KasrSandogForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Asli.MizanM(Me)
        Asli.SetDefaultPersianCalander(KasrDAte, Now, Me, New Point(593, 46), 125)

        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        KasrShift.Items.Clear()
        For Each s As Shift In db.Shifts
            KasrShift.Items.Add(s.name)
        Next


        Dim dtt As DateTime = Asli.FindMiladiDate(Asli.ShiftTarikh)
        Asli.SetDefaultPersianCalander(KasrDAte, dtt, Me, New Point(593, 46), 125)
        KasrShift.SelectedIndex = KasrShift.FindStringExact(db.Shifts.Single(Function(p) p.id = Asli.ShiftID).name.Trim)
        If Asli.logi.dastrasi > 1 Then
            KasrDAte.Enabled = False
            KasrShift.Enabled = False
            ButtonX3_Click(sender, e)
            T5.Enabled = False
        End If
        UpdateKasrs("")
        UpdateKasrs2("")
        UpdateBedehis("")
        UpdateTasviey("")
    End Sub

    Private Sub DG_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            KasrId.Text = DG.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub
    Private Sub BedGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles BedGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            BedId.Text = BedGrid.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub
    Private Sub TasGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TasGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            TasId.Text = TasGrid.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub
    Private Sub HazGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles HazGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex >= 0 Then
            HazId.Text = HazGrid.Rows(e.RowIndex).Cells(0).ToolTipText
        End If
    End Sub
    Private Sub KasrId_TextChanged(sender As Object, e As EventArgs) Handles KasrId.TextChanged
        ButtonX2.Enabled = KasrId.Text.Trim.Length > 0
        KasrType.SelectedItem = Nothing
        KarsVal.Value = 0
        KasrTozih.Text = ""
        If KasrId.Text.Trim.Length > 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
            Dim kk As Kasr = db.Kasrs.Single(Function(p) p.id = Val(KasrId.Text))
            Asli.SetDefaultPersianCalander(KasrDAte, Asli.FindMiladiDate(kk.Tarikh), Me, New Point(593, 46), 125)
            KasrShift.SelectedIndex = KasrShift.FindStringExact(db.Shifts.Single(Function(p) p.name = kk.Shift).name)
            KasrType.SelectedIndex = kk.Type
            KasrTozih.Text = kk.Tozihat
            KarsVal.Value = Math.Abs(kk.Val)
        End If
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim f As Kasr = db.Kasrs.Single(Function(p) p.id = Val(KasrId.Text))
        MessageBoxEx.EnableGlass = False
        MessageBoxEx.TextMarkupEnabled = True
        If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & Asli.ReversString("آیا برای حذف کسر یا اضافی صندوق مورخه  " & f.Tarikh & " شیفت " & KasrShift.SelectedItem.ToString & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then

            db.Kasrs.DeleteOnSubmit(f)
            db.SubmitChanges()
            UpdateKasrs("")
            KasrId.Text = ""
        End If
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        Asli.ribb.Enabled = True
    End Sub

    Private Sub ButtonX3_Click(sender As Object, e As EventArgs) Handles ButtonX3.Click
        If KasrShift.SelectedItem Is Nothing = False Then
            TabControl1.Visible = True
            ButtonX3.Enabled = False
        End If
    End Sub

    Private Sub KasrShift_SelectedIndexChanged(sender As Object, e As EventArgs) Handles KasrShift.SelectedIndexChanged
        If KasrShift.SelectedItem Is Nothing = False Then
            ButtonX3.Enabled = True
        End If
    End Sub

    Private Sub ButtonX4_Click(sender As Object, e As EventArgs) Handles ButtonX4.Click
        Dim perDate As String = Asli.FindPersianDAte(KasrDAte.Value)

        If KasrShift.SelectedItem Is Nothing = True Or HazType.SelectedItem Is Nothing Or HazVal.Value = 0 Then
            Asli.mn.Text = "اطلاعات کامل وارد نشده است."
            Exit Sub
        End If
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)

        Dim k As Kasr = New Kasr
        If HazId.Text.Trim.Length > 0 Then
            k = db.Kasrs.Single(Function(p) p.id = Val(HazId.Text))
        Else
            If db.Kasrs.Count > 0 Then
                k.id = db.Kasrs.Select(Function(p) p.id).Max + 1
            Else
                k.id = 1000
            End If
        End If
        k.Tarikh = perDate
        k.Shift = db.Shifts.Single(Function(p) p.name.Trim = KasrShift.SelectedItem.ToString.Trim).name
        k.Type = HazType.SelectedIndex
        k.Val = HazVal.Value
        k.Karbar = Asli.logi.name
        k.Tarikh_Shift = perDate & "_" & db.Shifts.Single(Function(p) p.name.Trim = KasrShift.SelectedItem.ToString.Trim).name
        k.TypeKasr = HazType.SelectedIndex + 3
        If HazType.SelectedIndex = 0 Then
            k.Onvan = "هزینه"
            k.Val = -Math.Abs(k.Val)
        Else
            k.Onvan = "دریافت"
            k.Val = Math.Abs(k.Val)
        End If
        k.Tozihat = HazTozih.Text
        If HazId.Text.Trim.Length = 0 Then
            db.Kasrs.InsertOnSubmit(k)
        End If
        db.SubmitChanges()
        UpdateKasrs2("")
        HazType.SelectedItem = Nothing
        HazVal.Value = 0
        HazId.Text = ""
        HazTozih.Text = ""
    End Sub

    Private Sub HazId_TextChanged(sender As Object, e As EventArgs) Handles HazId.TextChanged
        ButtonX5.Enabled = HazId.Text.Trim.Length > 0
        HazType.SelectedItem = Nothing
        HazVal.Value = 0
        HazTozih.Text = ""
        If HazId.Text.Trim.Length > 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
            Dim kk As Kasr = db.Kasrs.Single(Function(p) p.id = Val(HazId.Text))
            Asli.SetDefaultPersianCalander(KasrDAte, Asli.FindMiladiDate(kk.Tarikh), Me, New Point(593, 46), 125)
            KasrShift.SelectedIndex = KasrShift.FindStringExact(db.Shifts.Single(Function(p) p.name = kk.Shift).name)
            HazType.SelectedIndex = kk.Type
            HazTozih.Text = kk.Tozihat
            HazVal.Value = Math.Abs(kk.Val)
        End If
    End Sub

    Private Sub ButtonX5_Click(sender As Object, e As EventArgs) Handles ButtonX5.Click
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim f As Kasr = db.Kasrs.Single(Function(p) p.id = Val(HazId.Text))
        MessageBoxEx.EnableGlass = False
        MessageBoxEx.TextMarkupEnabled = True
        If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & Asli.ReversString("آیا برای حذف دریافت و یا هزینه مورخه  " & f.Tarikh & " شیفت " & KasrShift.SelectedItem.ToString & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then

            db.Kasrs.DeleteOnSubmit(f)
            db.SubmitChanges()
            UpdateKasrs2("")
            HazId.Text = ""
        End If
    End Sub


    Private Sub T5_TextChanged(sender As Object, e As EventArgs) Handles T5.TextChanged
        UpdateKasrs(T5.Text.Trim)
    End Sub

    Private Sub HazSearch_TextChanged(sender As Object, e As EventArgs) Handles HazSearch.TextChanged
        UpdateKasrs2(HazSearch.Text.Trim)
    End Sub

    Private Sub BedId_TextChanged(sender As Object, e As EventArgs) Handles BedId.TextChanged
        ButtonX7.Enabled = BedId.Text.Trim.Length > 0
        BedName.Text = ""
        BedVal.Value = 0
        TasTozih.Text = ""
        BedName.BackColor = Color.Transparent
        BedName.ForeColor = Color.Wheat
        If BedId.Text.Trim.Length > 0 Then
            Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
            Dim k As Kasr = db.Kasrs.Single(Function(p) p.id = Val(BedId.Text))
            BedName.Text = k.Tozihat
            Dim ppp As Integer = k.Val
            If db.Kasrs.Where(Function(pp) pp.BedehiId = k.id And pp.TypeKasr = 6).Count > 0 Then
                ppp += db.Kasrs.Where(Function(pp) pp.TypeKasr = 6 And pp.BedehiId = k.id).Select(Function(pp) pp.Val).Sum
            End If
            BedVal.MaxValue = Math.Abs(ppp)
            BedVal.Value = Math.Abs(ppp)
            TasTozih.Text = k.Tozihat
            If ppp < 0 Then
                BedName.BackColor = Color.Green
            Else
                BedName.BackColor = Color.Red
            End If
        End If
    End Sub

    Private Sub TasId_TextChanged(sender As Object, e As EventArgs) Handles TasId.TextChanged
        ButtonX6.Enabled = TasId.Text.Trim.Length > 0
    End Sub

    Private Sub ButtonX7_Click(sender As Object, e As EventArgs) Handles ButtonX7.Click
        If BedId.Text.Trim.Length = 0 Then
            Asli.mn.Text = "برای تسویه شما می بایستی یک بدهی را انتخاب نمایید."
            Exit Sub
        End If
        Dim db As MyDBDataContext = New MyDBDataContext(Asli.st)
        Dim kasr As Kasr = db.Kasrs.Single(Function(p) p.id = Val(BedId.Text))
        Dim Tas As Kasr = New Kasr
        If db.Kasrs.Count > 0 Then
            Tas.id = db.Kasrs.Select(Function(p) p.id).Max + 1
        Else
            Tas.id = 50000
        End If
        Tas.BedehiId = kasr.id
        Tas.FactorId = kasr.FactorId
        Tas.Karbar = Asli.logi.name
        Tas.Onvan = "دریافت بدهی بیمار "
        If BedName.BackColor = Color.Red Then
            Tas.Onvan = "پرداخت بدهی درمانگاه به بیمار"
        End If
        Tas.Shift = KasrShift.SelectedItem.ToString.Trim
        Dim perDate As String = Asli.FindPersianDAte(KasrDAte.Value)

        Tas.Tarikh_Shift = perDate & "_" & KasrShift.SelectedItem.ToString.Trim
        Tas.Tarikh = perDate
        Tas.TypeKasr = 6
        Tas.Type = 6
        Dim x As Integer = BedVal.Value
        If BedName.BackColor = Color.Red Then
            x = -x
        End If
        Tas.Val = x
        Tas.Tozihat = TasTozih.Text
        db.Kasrs.InsertOnSubmit(Tas)
        db.SubmitChanges()
        BedId.Text = ""
        TasId.Text = ""
        UpdateTasviey("")
        UpdateBedehis("")
    End Sub

    Private Sub TasSearch_TextChanged(sender As Object, e As EventArgs) Handles TasSearch.TextChanged
        UpdateTasviey(TasSearch.Text.Trim)
        TasId.Text = ""
        BedId.Text = ""
    End Sub

    Private Sub ButtonX6_Click(sender As Object, e As EventArgs) Handles ButtonX6.Click
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        Dim f As Kasr = db.Kasrs.Single(Function(p) p.id = Val(TasId.Text))
        MessageBoxEx.EnableGlass = False
        MessageBoxEx.TextMarkupEnabled = True
        If MessageBoxEx.Show(Me, "<font face='Tahoma'>" & asli.ReversString("آیا برای حذف تسویه مورخه  " & f.Tarikh & " شیفت " & KasrShift.SelectedItem.ToString & " مطمئن هستید") & "</font>", "<font face='Tahoma'>اطلاعات ذخیره</font>", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, True) = Windows.Forms.DialogResult.Yes Then

            db.Kasrs.DeleteOnSubmit(f)
            db.SubmitChanges()
            BedId.Text = ""
            TasId.Text = ""
            UpdateTasviey("")
            UpdateBedehis("")
        End If
    End Sub

    Private Sub BedSearch_TextChanged(sender As Object, e As EventArgs) Handles BedSearch.TextChanged
        UpdateBedehis(BedSearch.Text.Trim)
    End Sub

    Private Sub TabControl1_Click()

    End Sub
End Class