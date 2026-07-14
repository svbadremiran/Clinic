Public Class ShowValKadrAlert
    Public shiftDate As String = ""
    Public shiftid As Integer
    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Me.Close()

    End Sub
    Public Sub UpdateValKadr()
        Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
        ValSGr.Rows.Clear()
        Dim Lst As List(Of Integer) = db.Hozors.Where(Function(p) p.Tarikh = shiftDate And p.ShiftId = shiftid).Select(Function(p) p.PrId).Distinct.ToList
        '  Lst.AddRange(db.BarnamehMahanehs.Where(Function(p) p.tarikh = shiftDate And p.shift = shiftid).Select(Function(p) p.KadrId).Distinct.ToList)
        Lst = Lst.Distinct.ToList
        For i As Integer = 0 To Lst.Count - 1
            Dim x As Integer = Lst(i)
            Dim mem As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = x)
            ValSGr.Rows.Add(1)
            Dim s As String = ""
            For Each b As Member_Semat In db.Member_Semats.Where(Function(p) p.MemberID = x)
                s &= "-" & b.Semat.name
            Next
            If s.Trim.Length > 0 Then
                s = s.Remove(0, 1)
            End If

            With ValSGr.Rows(ValSGr.Rows.Count - 1)
                .Cells(0).Value = s
                .Cells(1).Value = mem.name & "-" & mem.family
                .Cells(2).Value = db.Hozors.Where(Function(p) p.PrId = x And p.Tarikh = shiftDate And p.ShiftId = shiftid).Select(Function(p) p.Val).Sum

                If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3 And p.MemberId = x).Count > 0 Then
                    .Cells(3).Value = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3 And p.MemberId = x).Select(Function(p) p.Val).Sum()

                Else
                    .Cells(3).Value = 0

                End If
                If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Count > 0 Then
                    .Cells(4).Value = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type = 3 And p.MemberId = x).Select(Function(p) p.Val).Sum()

                Else
                    .Cells(4).Value = 0

                End If
                .Cells(5).Value = Val(.Cells(2).Value.ToString.Replace(",", "")) + Val(.Cells(3).Value.ToString.Replace(",", "")) + Val(.Cells(4).Value.ToString.Replace(",", ""))

                Dim valBase = 0, all = 0
                For Each ssss As Member_Semat In mem.Member_Semats
                    If db.ShiftSematVals.Where(Function(p) p.SematId = ssss.SematID And p.ShiftId = shiftid And p.IsMashroot = True).Count > 0 Then
                        For Each sg As ShiftSematVal In db.ShiftSematVals.Where(Function(p) p.SematId = ssss.SematID And p.ShiftId = shiftid And p.IsMashroot = True)
                            Dim sssas As Integer = 0
                            If db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Count > 0 Then
                                sssas = db.FactorSahms.Where(Function(p) p.Factor.FactorGroup.Tarikh = shiftDate And p.Factor.FactorGroup.shift = shiftid And p.SematID = ssss.SematID And db.RizSettings.Single(Function(pnp) pnp.GroupId = p.Factor.Work.GroupId).Type <> 3).Select(Function(p) p.Val).Sum()
                            End If
                            If sssas < sg.ValSabet Then
                                all = sg.ValSabet
                                valBase = Convert.ToInt64(sg.ValSabet * db.Hozors.Single(Function(p) p.ShiftId = shiftid And p.Tarikh = shiftDate And p.SematId = ssss.SematID And p.PrId = mem.id).ZamanLenghtPercent / 100)
                            End If
                        Next
                    End If
                Next

                .Cells(6).Value = valBase
                .Cells(6).ToolTipText = all


                If (Val(.Cells(5).Value.ToString.Replace(",", "")) > Val(.Cells(6).ToolTipText.ToString.Replace(",", ""))) Then
                    .Cells(7).Value = Val(.Cells(5).Value.ToString.Replace(",", ""))
                Else
                    .Cells(7).Value = Val(.Cells(6).Value.ToString.Replace(",", ""))
                End If
            End With


        Next


    End Sub
    Private Sub ShowValKadrAlert_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        asli.Mizan(Me)
        UpdateValKadr()
    End Sub
End Class