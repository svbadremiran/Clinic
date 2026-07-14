Public Class TokenForm
    Public factor As FactorsForm
    Public NezamId As Integer
    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        If NezamId = 0 Then
            asli.mn.Text = "پزشک با کد نظام پزشکی معتبر یافت نشد."
        Else
            If DoubleInput1.Value > 0 Then

                Try




                    Dim value1 As String = Long.Parse(DoubleInput1.Value.ToString("0.##############")).ToString("d10")
                    Dim objSDK As New SDK.Service()
                    Dim objIns() As SDK.DataModel.InsuranceInquiryVO = objSDK.CallupInsurance(New SDK.DataModel.DO_IDENTIFIER With {.ID = value1, .Assigner = "National_Org_Civil_Reg", .Issuer = "National_Org_Civil_Reg", .Type = "National_Code"},
                                                                                             New SDK.DataModel.DO_IDENTIFIER With {.ID = NezamId, .Assigner = "Med_Council", .Issuer = "Med_Council", .Type = "Med_ID"})
                    Dim str As String = Newtonsoft.Json.JsonConvert.SerializeObject(objIns)
                    If objIns IsNot Nothing AndAlso objIns.Length > 0 Then
                        TokenDataGridView.Rows.Clear()
                        Dim i As Integer = 0
                        For Each mn In objIns
                            TokenDataGridView.Rows.Add()
                            With TokenDataGridView.Rows(i)
                                .Cells(0).Value = mn.Nationalcode
                                .Cells(1).Value = mn.FirstName + " " + mn.LastName
                                .Cells(3).Value = mn.Insurer.Value
                                .Cells(3).ToolTipText = mn.Insurer.Coded_string
                                .Cells(2).Value = mn.Gender.Value
                                .Cells(2).ToolTipText = mn.Gender.Coded_string
                                .Cells(4).Value = mn.ExpirationDate.ISOString
                                .Cells(5).Value = Boolean.Parse(mn.ExtraProperties.First(Function(p) p.Element.Value.ToLower().Contains("under")).Value)
                                .Cells(6).Value = "انتخاب"
                            End With
                            i += 1
                        Next
                    Else
                        asli.mn.Text = "موردی یافت نشد."
                    End If
                Catch ex As Exception
                    Dim strError As String = ex.Message
                    If ex.InnerException IsNot Nothing Then
                        strError &= vbNewLine & ex.InnerException.Message
                        If ex.InnerException.InnerException IsNot Nothing Then
                            strError &= vbNewLine & ex.InnerException.InnerException.Message
                            If ex.InnerException.InnerException.InnerException IsNot Nothing Then
                                strError &= vbNewLine & ex.InnerException.InnerException.InnerException.Message
                                If ex.InnerException.InnerException.InnerException.InnerException IsNot Nothing Then
                                    strError &= vbNewLine & ex.InnerException.InnerException.InnerException.InnerException.Message
                                    If ex.InnerException.InnerException.InnerException.InnerException.InnerException IsNot Nothing Then
                                        strError &= vbNewLine & ex.InnerException.InnerException.InnerException.InnerException.InnerException.Message
                                        If ex.InnerException.InnerException.InnerException.InnerException.InnerException.InnerException IsNot Nothing Then
                                            strError &= vbNewLine & ex.InnerException.InnerException.InnerException.InnerException.InnerException.InnerException.Message
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                    asli.mn.Text = strError
                End Try
            End If
        End If
    End Sub

    Private Sub TokenForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Me.Close()
    End Sub

    Private Sub TokenDataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TokenDataGridView.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 6 Then
            With TokenDataGridView.Rows(e.RowIndex)
                If Boolean.Parse(.Cells(5).Value) Then
                    factor.SexSel.SelectedIndex = 2
                Else
                    If Val(.Cells(2).ToolTipText) = 1 Then
                        factor.SexSel.SelectedIndex = 1
                    Else
                        factor.SexSel.SelectedIndex = 0
                    End If

                End If
                Dim db As MyDBDataContext = New MyDBDataContext(asli.st)
                factor.NationalCode.Text = .Cells(0).Value.ToString()
                factor.NameFamily.Text = .Cells(1).Value
                Dim bimehId As Integer = Val(.Cells(3).ToolTipText)
                Dim bm As Bimeh = db.Bimehs.FirstOrDefault(Function(p) p.idToken = bimehId)
                If Not (bm Is Nothing) Then
                    For i = 0 To factor.BimehGrid.Rows.Count - 1
                        If Val(factor.BimehGrid.Rows(i).Cells(0).ToolTipText) = bm.id Then
                            Dim v As New DataGridViewCellEventArgs(0, i)
                            factor.BimehGrid_CellClick(factor.BimehGrid, v)
                            factor.BimehGrid.Rows(i).Selected = True
                            Exit For
                        End If
                    Next
                End If
            End With
            Me.Close()
        End If
    End Sub
End Class