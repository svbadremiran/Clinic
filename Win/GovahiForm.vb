Imports System.Data.Linq.Mapping
Imports System.Runtime.InteropServices
Imports DevComponents.DotNetBar

Public Class GovahiForm

    Public shiftid As Integer = 0
    Public shiftDate As String = ""

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()
        asli.ribb.Enabled = True
    End Sub

    Private Sub GovahiForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.MizanM(Me)
        shiftid = Asli.ShiftID
        shiftDate = asli.ShiftTarikh
        UpdateRight()
    End Sub
    Sub UpdateRight()
        RightDG.Rows.Clear()
        Dim i As Integer = 1
        Dim db As New MyDBDataContext(asli.st)
        For Each p As FactorGroup In db.FactorGroups.Where(Function(pp) pp.shift = shiftid And pp.Tarikh = shiftDate).OrderByDescending(Function(pp) pp.id)
            With RightDG
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = i.ToString
                    i += 1
                    .Cells(0).ToolTipText = p.id
                    Dim ss As String = "خانم "
                    If p.sex = 1 Then
                        ss = "آقای "
                    Else
                        If p.sex = 2 Then
                            ss = "کودک "
                        End If
                    End If
                    .Cells(1).Value = ss & p.NameFamily
                End With
            End With
        Next
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Dim rp As New FastReport.Report
        rp.Load(asli.add & "\DB\Need\Qovahi.frx")
        rp.PrintSettings.ShowDialog = True
        rp.SetParameterValue("Tarikh", shiftDate)
        rp.SetParameterValue("matn", TextBoxX1.Text)
        rp.SetParameterValue("NameBimar", LabelX1.Text)
        rp.SetParameterValue("Panevis", "امضاء و مهر درمانگاه")
        rp.Print()
    End Sub

    Private Sub RightDG_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles RightDG.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 2 Then
            Dim db As New MyDBDataContext(asli.st)
            Dim grFid = Val(RightDG.Rows(e.RowIndex).Cells(0).ToolTipText)
            LabelX1.Text = RightDG.Rows(e.RowIndex).Cells(1).Value.ToString()
            Dim sum As Integer = 0
            Dim fg As FactorGroup = db.FactorGroups.FirstOrDefault(Function(p) p.id = grFid)
            If (fg Is Nothing = False) Then
                Dim matn As String = "بدین وسیله گواهی می شود '" + RightDG.Rows(e.RowIndex).Cells(1).Value.ToString() + "'" + " در مورخه " + shiftDate + " به این مرکز درمانی مراجعه نموده و اقدامات ذیل جهت بهبودی ایشان انجام گردیده است: " + vbCrLf
                For Each p In fg.Factors.GroupBy(Function(pp) pp.Work.Group).Select(Function(g) New With {.GroupName = g.First().Work.Group.name, .TotalAmount = g.Sum(Function(pp) pp.Pardakhti)})
                    matn = matn + vbCrLf + p.GroupName + " مبلغ :  " + p.TotalAmount.ToString("N0") + " ریال"
                    sum += p.TotalAmount
                Next
                matn = matn + vbCrLf + "و جمعا مبلغ " + sum.ToString("n0") + " ریال معادل " + asli.Toletter(sum / 10) + " تومان از ایشان اخذ گردید. این گواهی فقط به درخواست ایشان صادر و هیچ ارزش قانونی دیگری ندارد."
                TextBoxX1.Text = matn
            End If
        End If
    End Sub
End Class