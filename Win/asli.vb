Imports System.Configuration
Imports System.Data.SqlClient
Imports DevComponents.DotNetBar
Imports MapIdeaHub.MyEnum

Public Class Asli
    Public ClinicName As Cilinics
    Public GBB As New GeneralBimar
    Public ShiftTarikh As String = ""
    Public CurentUser As String = ""
    '   Public ShiftID As Integer = 0
    Public MyRefresh As Boolean = False
    Public Tip(20) As Tips
    Public FalliyatId As Integer = 0
    Public GrId As Integer = 0
    Dim mndate As New Date
    Dim xfont As Single = 1
    Dim co As New Color
    Public zam As DateTime
    Public logi As New begin
    Public add As String = IO.Directory.GetCurrentDirectory
    Public web_con_str As String = ""
    Public st As String = "" ' "Data Source=.\SQLEXPRESS;AttachDbFilename='" & add & "\DB\DB.MDF';Integrated Security=True;Connect Timeout=30" ' "Data Source=(LocalDB)\v11.0;AttachDbFilename='" & add & "\DB\DB.MDF';Integrated Security=True;Connect Timeout=30"
    Public st2 As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & add & "\DB\DB.mdb;Jet OLEDB:Database Password=marhid888~!@#$%^&*()"
    Public conectall As SqlConnection
    Public conectall1 As SqlConnection
    Public db As MyDBDataContext
    Public path As String
    Public myx, myy As Integer
    Dim today As New PersianDate
    Dim tday As Date
    Public bool As Boolean = False
    Dim font_falg As Boolean = True
    Dim mad_word(3) As String
    Dim mad_counter As Integer = 0
    Shared Property ShiftID As Integer
    Public Function GetCilinic() As Cilinics
        Dim cl As String = ConfigurationManager.AppSettings("ClinicName").ToString
        For Each mEnum As Cilinics In System.Enum.GetValues(GetType(Cilinics))
            If mEnum.ToString().ToLower = cl.ToLower Then
                Return mEnum
            End If
        Next
        Return Nothing
    End Function

    Public Sub SetDefaultPersianCalander(ByRef f As Atf.UI.DateTimeSelector, ByVal tarikh As Date, ByRef frm As Control, location As Point, width As Long)
        If f Is Nothing Then
            f = New Atf.UI.DateTimeSelector
        End If
        f.Location = location

        f.UsePersianFormat = True

        f.Value = tarikh
        f.Width = width
        f.Format = Atf.UI.DateTimeSelectorFormat.Custom
        f.RightToLeft = RightToLeft.No
        f.CustomFormat = "yyyy/MM/dd"
        frm.Controls.Add(f)
    End Sub
    Public Sub Token()
        Dim tokenc As New TokenClass
        Dim days As Integer = tokenc.IsConnect
        If days > 0 Then
            Label2.ForeColor = Color.Green
            Label2.Text = "توکن متصل" + " (" & days & "روز) "
        Else
            Label2.ForeColor = Color.Orange
            Label2.Text = "توکن متصل نیست."
        End If
    End Sub
    Sub Connect_to_excell()


        Dim con1 As New OleDb.OleDbConnection(st2)
        con1.Open()
        Dim com2 As New OleDb.OleDbCommand("select val from MyDB where id=104 order by id", con1)
        Dim adp1 As New OleDb.OleDbDataAdapter(com2)
        Dim set2 As New DataSet
        set2.Clear()
        adp1.Fill(set2)
        Dim d1 As DataTable = set2.Tables(0)
        Dim x As Integer = Val(d1.Rows(0)(0).ToString)
        Dim db As New MyDBDataContext(st)
        If x = 0 Then
            Dim com1 As New OleDb.OleDbCommand("select val from MyDB where id=103 order by id", con1)
            Dim adp As New OleDb.OleDbDataAdapter(com1)
            Dim set1 As New DataSet
            set1.Clear()
            adp.Fill(set1)
            Dim d As DataTable = set1.Tables(0)
            Dim v As Integer = Val(d.Rows(0)(0).ToString) + 1
            If (v <= 200) Then
                Dim com As New OleDb.OleDbCommand("update MyDB set val='" & v.ToString & "' where id=103", con1)
                com.ExecuteNonQuery()


                adp = New OleDb.OleDbDataAdapter("select val from mydb where id=106", con1)
                set1 = New DataSet
                set1.Clear()
                adp.Fill(set1)
                st = set1.Tables(0).Rows(0)(0).ToString.Replace("#", add)

                con1.Close()
            Else
                Me.Hide()
                If MessageBox.Show("متاسفانه سیستم نرم فزاری شما قفل شده است. شما می بایستی با مدیر سیستم تماس حاصل فرمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign) = Windows.Forms.DialogResult.OK Then
                    Me.Close()
                End If
            End If
        Else
            Dim adp As New OleDb.OleDbDataAdapter("select val from mydb where id=106", con1)
            Dim set1 As New DataSet
            set1.Clear()
            adp.Fill(set1)
            st = set1.Tables(0).Rows(0)(0).ToString.Replace("#", add)
            db = New MyDBDataContext(st)
            con1.Close()
        End If

        ' st = st.Replace("ShDB", "kkkkk")
        'st = "Data Source=192.168.1.249,1362;Initial Catalog=ShDB;User ID=Marhid8;Password=Marhid8"
        con1.Close()

    End Sub

    Sub EmalDastrasi()
        If logi.dastrasi = 3 Then
            ButtonX04.Enabled = False
            ButtonX4.Enabled = False
            ButtonX5.Enabled = False
            ButtonX05.Enabled = False
            ButtonX1.Enabled = False
            ButtonX01.Enabled = False
            ButtonX3.Enabled = False
            ButtonX4.Enabled = False
            ButtonX7.Enabled = False

        Else
            If logi.dastrasi = 2 Then
                ButtonX04.Enabled = False
                ButtonX4.Enabled = False
            End If
        End If
    End Sub
    Private Sub Asli_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Try
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("En"))
            Me.Close()
        Catch ex As Exception
            Try
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("Us"))
                Me.Close()
            Catch exp As Exception
                Me.Close()
            End Try
        End Try

    End Sub
    Function Sel_one(ByVal s As String) As String
        Dim p As String = Nothing
        Dim d As DataTable = Sel(s)
        If d.Rows.Count > 0 Then
            p = CStr(d.Rows(0)(0))
        End If
        Return p
    End Function
    Public Function Cng(ByVal s As String) As String
        Return s.Replace("ی", "ي").Replace("ک", "ك")
    End Function
    Function Sel(ByVal s As String) As DataTable
        Dim com As New SqlCommand(ConvertCharArabicToPersian(s), conectall)
        Dim adp As New SqlDataAdapter(com)
        Dim set1 As New DataSet("Resaneh")
        set1.Clear()
        adp.Fill(set1, "Moshaver")
        Dim d As System.Data.DataTable = set1.Tables(0)
        Return d
    End Function
    Function Sel_one1(ByVal s As String) As String
        Dim p As String = Nothing
        Dim d As DataTable = Sel1(s)
        If d.Rows.Count > 0 Then
            p = CStr(d.Rows(0)(0))
        End If
        Return p
    End Function
    Function Sel1(ByVal s As String) As DataTable
        Dim com As New SqlCommand(s, conectall1)
        Dim adp As New SqlDataAdapter(com)
        Dim set1 As New DataSet("set2")
        set1.Clear()

        adp.Fill(set1, "ostad")
        Dim d As System.Data.DataTable = set1.Tables(0)
        Return d
    End Function

    Private Sub Asli_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If ExpandablePanel2.Expanded Then
            If e.KeyCode = Keys.Escape Then
                Me.ActiveControl = Search
                Search.Text = ""
            End If
        End If
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ClinicName = GetCilinic()
        st = st.Replace("#", add)
        BeginProgram()

    End Sub

    Public Sub UpdateShiftASliGRid(ByVal tarikh As String, ByVal shiftName As String)
        Dim db As New MyDBDataContext(st)
        With HamkaranShift
            .Rows.Clear()
            .Rows.Add(1)
            With .Rows(.Rows.Count - 1)
                .Cells(0).Value = tarikh & "-" & shiftName
            End With
            For Each m As BarnamehMahaneh In db.BarnamehMahanehs.Where(Function(p) p.tarikh = tarikh And p.shift = db.Shifts.Single(Function(pm) pm.name.Trim = shiftName.Trim).id).OrderBy(Function(p) p.ShoglId)
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = db.Semats.Single(Function(p) p.id = m.ShoglId).name & ":" & db.MemberDarmanghahs.Single(Function(p) p.id = m.KadrId).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = m.KadrId).name
                End With
            Next

        End With
    End Sub
    Public Sub Upd(ByVal s As String)

        Dim com As New SqlCommand(s, conectall)
        com.ExecuteNonQuery()

    End Sub


    Function Find_id(ByVal addad As Integer, ByVal tbl As String) As Integer
        Dim kod As Integer = addad + 1
        Dim d As DataTable = Sel("select id from " & tbl)
        If d.Rows.Count > 0 Then
            kod = Val(Sel_one("select max(id)+1 from " + tbl))
        End If
        Return kod
    End Function
    Sub BeginProgram()
        Me.Hide()
        Connect_to_excell()
        InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("Fa"))
        Timer1.Start()
        program_login.Show()
        path = IO.Directory.GetCurrentDirectory
        Dim x As Integer = 16
        pic.Image = CType(My.Resources.ResourceManager.GetObject($"{ClinicName}Image"), Image)
        TabItem2.Text = "درمانگاه شبانه روزی " & My.Resources.ResourceManager.GetString($"{ClinicName}Name")
        Ribb_miz(ButtonX04, 1, x)
        Tip(0) = New Tips
        With Tip(0)
            .Cnt = ButtonX04
            .Tip = " کاربران"
        End With

        Ribb_miz(ButtonX13, 2, x)
        Tip(14) = New Tips
        With Tip(14)
            .Cnt = ButtonX13
            .Tip = " ویرایش دریافتی کادر"
        End With

        Ribb_miz(ButtonX14, 3, x)
        Tip(15) = New Tips
        With Tip(15)
            .Cnt = ButtonX14
            .Tip = "کسر و اضافه صندوق"
        End With



        Ribb_miz(ButtonX4, 4, x)
        Tip(1) = New Tips
        With Tip(1)
            .Cnt = ButtonX4
            .Tip = "گزارشات"
        End With

        Ribb_miz(ButtonX2, 5, x)
        Tip(2) = New Tips
        With Tip(2)
            .Cnt = ButtonX2
            .Tip = "صدور گواهی"
        End With



        Ribb_miz(ButtonX8, 6, x)
        Tip(3) = New Tips
        With Tip(3)
            .Cnt = ButtonX8
            .Tip = "فاکتور"
        End With

        Ribb_miz(ButtonX3, 7, x)
        Tip(4) = New Tips
        With Tip(4)
            .Cnt = ButtonX3
            .Tip = "پرداخت "
        End With



        Ribb_miz(ButtonX03, 8, x)
        Tip(5) = New Tips
        With Tip(5)
            .Cnt = ButtonX03
            .Tip = "هزینه"
        End With

        Ribb_miz(ButtonX6, 9, x)
        Tip(6) = New Tips
        With Tip(6)
            .Cnt = ButtonX6
            .Tip = "برنامه ماهانه"
        End With

        Ribb_miz(ButtonX9, 10, x)
        Tip(7) = New Tips
        With Tip(7)
            .Cnt = ButtonX9
            .Tip = "برنامه هفتگی"
        End With



        Ribb_miz(ButtonX02, 11, x)
        Tip(8) = New Tips
        With Tip(8)
            .Cnt = ButtonX02
            .Tip = "کادر"
        End With

        Ribb_miz(ButtonX01, 12, x)
        Tip(9) = New Tips
        With Tip(9)
            .Cnt = ButtonX01
            .Tip = "بیمه "
        End With

        Ribb_miz(ButtonX1, 13, x)
        Tip(10) = New Tips
        With Tip(10)
            .Cnt = ButtonX1
            .Tip = "فعالیت"
        End With

        Ribb_miz(ButtonX05, 14, x)
        Tip(11) = New Tips
        With Tip(11)
            .Cnt = ButtonX05
            .Tip = "گروه "
        End With

        Ribb_miz(ButtonX7, 15, x)
        Tip(12) = New Tips
        With Tip(12)
            .Cnt = ButtonX7
            .Tip = "سمت "
        End With


        Ribb_miz(ButtonX5, 16, x)
        Tip(13) = New Tips
        With Tip(13)
            .Cnt = ButtonX5
            .Tip = "شیفت "
        End With


        myx = Screen.PrimaryScreen.Bounds.Width
        myy = Screen.PrimaryScreen.Bounds.Height
        Me.Size = New Size(myx, myy)
        Me.WindowState = FormWindowState.Maximized
        ribb.FixedTabSize = New Size(myx / 2, 35)
        ribb.Width = myx
        If (myx < 1024) Or (myy < 768) Then
            ribb.Visible = False
            If MessageBox.Show("کیفیت صفحه نمایش حداقل باید 764*1024 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign, False) = System.Windows.Forms.DialogResult.OK Then
                End
            End If
        End If


        pic.BackColor = Color.Transparent
        ExpandablePanel1.Size = New Size(ExpandablePanel1.Width, myy - ribb.Height)
        ExpandablePanel1.Location = New Point(myx - ExpandablePanel1.Width, ribb.Height)
        Label4.Location = New Point(300, myy - 40)
        Label4.Size = New Size(myx - 300 - ExpandablePanel1.Width, 35)
        Label4.BringToFront()
        conectall = New SqlConnection(st)
        conectall.Open()
        'conectall1 = New SqlConnection(st1)
        ' conectall1.Open()
        zaban.Location = New Point((ExpandablePanel1.Width - zaban.Width) / 2, ExpandablePanel1.Height - zaban.Height - 5)
        mn.Location = Label4.Location
        mn.Size = Label4.Size
        Labelx1.Visible = True
        labelx2.Visible = True
        zaban.Visible = True
        HamkaranShift.Height = zaban.Location.Y - 5 - HamkaranShift.Location.Y
        ribb.SelectedTab = TabItem2
        ExpandablePanel2.Location = New Point(0, ribb.Height)
        ExpandablePanel2.Height = Label4.Location.Y - ExpandablePanel2.Location.Y
        ribb.Enabled = False
        pic.Visible = True
        ADDButtons()
        ButtonX10.Location = New Point(ButtonX10.Location.X, ExpandablePanel2.Height - ButtonX10.Height - 5)
        ButtonX11.Location = New Point(ButtonX11.Location.X, ExpandablePanel2.Height - ButtonX10.Height - 5)
        ButtonX12.Location = New Point(ButtonX12.Location.X, ExpandablePanel2.Height - ButtonX10.Height - 5)
        DoubleInput1.Location = New Point(DoubleInput1.Location.X, ButtonX12.Location.Y - 5 - LabelX13.Height)
        LabelX13.Location = New Point(LabelX13.Location.X, ButtonX12.Location.Y - 5 - LabelX13.Height)
        SabadGrid.Location = New Point(SabadGrid.Location.X, DoubleInput1.Location.Y - 5 - SabadGrid.Height)
        SelectedDarooGrid.Height = SabadGrid.Location.Y - 5 - SelectedDarooGrid.Location.Y
        Token()
        Timer2.Start()
        AutoShiftSelect()
    End Sub
    Public Sub AutoShiftSelect()
        Try
            Dim db As New MyDBDataContext(st)
            ShiftTarikh = FindPersianDAte(Now)
            Dim ti() As String = db.Shifts.OrderByDescending(Function(p) p.id).ToList(0).name.Split("-")
            Dim t1 As DateTime = Convert.ToDateTime(ti(1))
            If t1.Hour > Now.Hour Then
                ShiftTarikh = FindPersianDAte(Now.AddDays(-1))
            End If
            For Each ss As Shift In db.Shifts
                Dim tn() As String = ss.name.Split("-")
                Dim t11 As DateTime = Convert.ToDateTime(tn(0))
                Dim t12 As DateTime = Convert.ToDateTime(tn(1))
                If t11.Hour * 60 + t11.Minute <= Now.Hour * 60 + Now.Minute And t12.Hour * 60 + t12.Minute >= Now.Hour * 60 + Now.Minute Then
                    ShiftID = ss.id
                    Exit For
                End If
            Next
            If ShiftID = 0 Then
                ShiftID = db.Shifts.Select(Function(p) p.id).Max
            End If
            With HamkaranShift
                .Rows.Clear()
                .Rows.Add(1)
                .Rows(0).Cells(0).Value = ShiftTarikh & "-" & db.Shifts.Single(Function(p) p.id = ShiftID).name
                With .Rows(.Rows.Count - 1)
                    For Each p As Semat In db.Semats
                        With HamkaranShift
                            .Rows.Add(1)
                            With .Rows(HamkaranShift.Rows.Count - 1)


                                Dim semat As Integer = p.id
                                Dim br As IQueryable(Of BarnamehMahaneh) = db.BarnamehMahanehs.Where(Function(pp) pp.shift = ShiftID And pp.ShoglId = p.id And pp.tarikh = ShiftTarikh)
                                If br.Count > 0 Then
                                    .Cells(0).Value = p.name & ": " & db.MemberDarmanghahs.Single(Function(ppp) ppp.id = br.ToList(0).KadrId).family & "-" & db.MemberDarmanghahs.Single(Function(ppp) ppp.id = br.ToList(0).KadrId).name
                                Else
                                    .Cells(0).Value = p.name & ": ---"
                                End If
                            End With
                        End With
                    Next



                End With

            End With
        Catch ex As Exception

        End Try
        HamkaranShift.Visible = True
        ribb.Enabled = True
    End Sub


    Public Sub Mizan_pic()
        pic.Location = New Point((ExpandablePanel1.Location.X - pic.Width - 50) \ 2, (Label4.Location.Y - ribb.Height - pic.Height) \ 2 + ribb.Height)
    End Sub
    Public Sub Mizan(ByRef f As Form)
        ribb.Enabled = False
        For i As Integer = My.Application.OpenForms.Count - 1 To 0 Step -1
            My.Application.OpenForms(i).BringToFront()
        Next i
        f.TopMost = True
        f.BackgroundImageLayout = ImageLayout.Stretch
        f.StartPosition = FormStartPosition.CenterScreen
        f.Location = New Point((ExpandablePanel1.Location.X - f.Width) \ 2, (Me.Height - f.Height - ribb.Height - mn.Height) \ 2 + ribb.Height)
        f.BringToFront()
    End Sub
    Public Sub MizanM(ByRef f As Form)
        ribb.Enabled = False
        For i As Integer = My.Application.OpenForms.Count - 1 To 0 Step -1
            My.Application.OpenForms(i).BringToFront()
        Next i
        Me.IsMdiContainer = True
        f.MdiParent = Me
        f.StartPosition = FormStartPosition.CenterScreen
        f.Location = New Point((ExpandablePanel1.Location.X - f.Width) \ 2, (Me.Height - f.Height - ribb.Height - mn.Height) \ 2)
        f.BringToFront()
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick


        AnalogClockControl1.Value = Now
        If DateDiff(DateInterval.Second, Now, mndate) < 0 Then
            mn.Text = ""
        End If

        If font_falg = True Then
            pic.Font = New Font("B yekan", xfont, FontStyle.Bold)
            xfont += 5
            pic.Text = mad_word(mad_counter)
            Mizan_pic()
            If (((pic.Width + 100) > (myx - ExpandablePanel1.Width)) Or ((pic.Height + 100) > (myy - ribb.Height))) Then
                font_falg = False
            End If
        Else

            xfont -= 5
            pic.Font = New Font("B yekan", xfont, FontStyle.Bold)
            Mizan_pic()
            If xfont <= 5 Then
                font_falg = True
                pic.Text = mad_word(mad_counter)
                Mizan_pic()
                mad_counter += 1
                If mad_counter = 3 Then
                    mad_counter = 0
                End If
            End If
        End If
        If InputLanguage.CurrentInputLanguage.LayoutName.ToUpper = "FA" Or InputLanguage.CurrentInputLanguage.LayoutName.ToUpper = "PERSIAN" Then
            zaban.Text = "زبان صفحه کلید : " & vbCrLf & "فارسی"
        Else
            If InputLanguage.CurrentInputLanguage.LayoutName.ToUpper = "US" Then
                zaban.Text = "زبان صفحه کلید : " & vbCrLf & "انگلیسی"
            Else
                zaban.Text = "زبان صفحه کلید : " & vbCrLf & InputLanguage.CurrentInputLanguage.LayoutName
            End If
        End If
        tday = New Date(Now.Year, Now.Month, Now.Day)
        Dim m, d As String
        If today.Month(tday) < 10 Then
            m = "0" & today.Month(tday)
        Else
            m = today.Month(tday)
        End If
        If today.Day(tday) < 10 Then
            d = "0" & today.Day(tday)
        Else
            d = today.Day(tday)
        End If
        Labelx1.Text = today.Year(tday) & "/" & m & "/" & d
        Label4.Text = "   امروز " & Convert.ToString(Rooz(today.DayOfWeek(tday))) & " ، " & Convert.ToString(roooz(today.Day(tday))) & " " & mah(Convert.ToString(today.Month(tday))) & " ماه ، سال " & Toletter(Convert.ToString(today.Year(tday)))
        Label4.Text &= "             ساعت "
        If TimeOfDay.Hour <> 0 Then
            Label4.Text &= Toletter(TimeOfDay.Hour)
        End If
        If TimeOfDay.Minute <> 0 Then
            If TimeOfDay.Hour <> 0 Then
                Label4.Text &= " و "
            End If
            Label4.Text &= Toletter(TimeOfDay.Minute) & " دقیقه "
        End If
        If TimeOfDay.Second <> 0 Then
            If TimeOfDay.Minute <> 0 Or (TimeOfDay.Hour <> 0 And TimeOfDay.Minute = 0) Then
                Label4.Text &= " و "
            End If
            Label4.Text &= Toletter(TimeOfDay.Second) & " ثانیه"
        End If
        If TimeOfDay.Hour = 0 Then
            Label4.Text &= " بامداد "
        End If
        If TimeOfDay.Second < 10 Then
            labelx2.Text = "0" & TimeOfDay.Second & " : "
        Else
            labelx2.Text = TimeOfDay.Second & " : "
        End If
        If TimeOfDay.Minute < 10 Then
            labelx2.Text &= "0" & TimeOfDay.Minute & " : "
        Else
            labelx2.Text &= TimeOfDay.Minute & " : "
        End If
        If TimeOfDay.Hour < 10 Then
            labelx2.Text &= "0" & TimeOfDay.Hour
        Else
            labelx2.Text &= TimeOfDay.Hour
        End If
        If MyRefresh = True Then
            Me.Refresh()
        End If
    End Sub
    Function Rooz(ByVal x As Integer) As String
        Dim s As String = ""
        If x = 6 Then
            s = "شنبه"
        Else
            If x = 0 Then
                s = "یکشنبه"
            Else
                If x = 1 Then
                    s = "دوشنبه"
                Else
                    If x = 2 Then
                        s = "سه شنبه"
                    Else
                        If x = 3 Then
                            s = "چهارشنبه"
                        Else
                            If x = 4 Then
                                s = "پنجشنبه"
                            Else
                                If x = 5 Then
                                    s = "جمعه"
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If
        Return s
    End Function
    Function mah(ByVal x As Integer) As String
        Dim s As String = ""
        Select Case x
            Case 1 : s = "فروردین"
            Case 2 : s = "اردیبهشت"
            Case 3 : s = "خرداد"
            Case 4 : s = "تیر"
            Case 5 : s = "مرداد"
            Case 6 : s = "شهریور"
            Case 7 : s = "مهر"
            Case 8 : s = "آبان"
            Case 9 : s = "آذر"
            Case 10 : s = "دی"
            Case 11 : s = "بهمن"
            Case 12 : s = "اسفند"
        End Select
        Return s
    End Function
    Function roooz(ByVal x As Integer) As String
        Dim s As String = ""
        Select Case x
            Case 1 : s = "اول"
            Case 2 : s = "دوم"
            Case 3 : s = "سوم"
            Case 4 : s = "چهارم"
            Case 5 : s = "پنجم"
            Case 6 : s = "ششم"
            Case 7 : s = "هفتم"
            Case 8 : s = "هشتم"
            Case 9 : s = "نهم"
            Case 10 : s = "دهم"
            Case 11 : s = "یازدهم"
            Case 12 : s = "دوازده ام"
            Case 13 : s = "سیزدهم"
            Case 14 : s = "چهاردهم"
            Case 15 : s = "پانزدهم"
            Case 16 : s = "شانزدهم"
            Case 17 : s = "هفدهم"
            Case 18 : s = "هیجدهم"
            Case 19 : s = "نوزدهم"
            Case 20 : s = "بیستم"
            Case 21 : s = "بیست و یکم"
            Case 22 : s = "بیست و دوم"
            Case 23 : s = "بیست و سوم"
            Case 24 : s = "بیست و چهارم"
            Case 25 : s = "بیست و پنجم"
            Case 26 : s = "بیست و ششم"
            Case 27 : s = "بیست و هفتم"
            Case 28 : s = "بیست و هشتم"
            Case 29 : s = "بیست و نهم"
            Case 30 : s = "سی ام"
            Case 31 : s = "سی و یکم"
        End Select

        Return s
    End Function
    Function ragamyekan(ByVal x As Integer) As String
        Dim s As String = ""
        Select Case x
            Case 1 : s = "یک"
            Case 2 : s = "دو"
            Case 3 : s = "سه"
            Case 4 : s = "چهار"
            Case 5 : s = "پنج"
            Case 6 : s = "شش"
            Case 7 : s = "هفت"
            Case 8 : s = "هشت"
            Case 9 : s = "نه"
        End Select
        Return s
    End Function
    Function Ragamdahgan(ByVal x As Integer, ByVal y As Integer) As String
        Dim s As String = ""
        Select Case x
            Case 1
                Select Case y
                    Case 0 : s = "ده"
                    Case 1 : s = "یازده"
                    Case 2 : s = "دوازده"
                    Case 3 : s = "سیزده"
                    Case 4 : s = "چهارده"
                    Case 5 : s = "پانزده"
                    Case 6 : s = "شانزده"
                    Case 7 : s = "هفده"
                    Case 8 : s = "هیجده"
                    Case 9 : s = "نوزده"
                End Select
            Case 2 : s = "بیست"
            Case 3 : s = "سی"
            Case 4 : s = "چهل"
            Case 5 : s = "پنجاه"
            Case 6 : s = "شصت"
            Case 7 : s = "هفتاد"
            Case 8 : s = "هشتاد"
            Case 9 : s = "نود"
        End Select
        Return s
    End Function
    Function ragamsadgan(ByVal x As Integer) As String
        Dim s As String = ""
        Select Case x
            Case 1 : s = "یکصد"
            Case 2 : s = "دویست"
            Case 3 : s = "سیصد"
            Case 4 : s = "چهارصد"
            Case 5 : s = "پانصد"
            Case 6 : s = "ششصد"
            Case 7 : s = "هفتصد"
            Case 8 : s = "هشتصد"
            Case 9 : s = "نه صد"
        End Select
        Return s
    End Function

    Function Kod(ByVal i As Integer) As String
        Dim javab As Integer = 0, der As String = ""
        If i Mod 4 = 0 Then
            javab = i * 85 + i Mod 4 + 1000
        Else
            If i Mod 4 = 1 Then
                javab = -(i * i + 963)
            Else
                If i Mod 4 = 2 Then
                    javab = -(676 + i * 8 + 241 - 954)
                Else
                    javab = 2 * i - 4 * (i + 9) * 6 - 7 * i + (241676 \ i)
                End If
            End If
        End If
        der = javab.ToString
        Return der
    End Function
    Function Decode(ByVal s As String) As String
        Dim sum As Integer = 0
        For i As Integer = s.Length - 1 To 0 Step -1
            Dim t As Integer = Convert.ToByte(s(i))
            sum += t
        Next
        Return sum.ToString
    End Function
    Public Sub Endbarnameh()
        ribb.Enabled = False
        Timer1.Stop()
        conectall.Close()
        End
    End Sub
    Function Harfi(ByVal x As Integer) As String
        Dim s As String = ""
        Dim sadgan As String = (x Mod 1000) \ 100
        Dim dahgan As String = (x Mod 100) \ 10
        Dim yekan As String = x Mod 10
        If sadgan <> 0 Then
            s &= ragamsadgan(sadgan)
            If dahgan <> 0 Or yekan <> 0 Then
                s &= " و "
            End If
        End If
        If dahgan <> 0 Then
            s &= Ragamdahgan(dahgan, yekan)
            If yekan <> 0 And dahgan <> 1 Then
                s &= " و "
            End If
        End If

        If dahgan <> 1 And yekan <> 0 Then
            s &= ragamyekan(yekan)
        End If
        Return s
    End Function
    Function Toletter(ByVal x As Long) As String
        Dim s As String = ""
        Dim flag As Boolean = False
        If x < 0 Then
            x = -x
            flag = True
        End If
        If x = 0 Then
            s = "صفر"
        Else
            Dim count As Integer = -1, a(5) As Integer
            While (x > 0)
                count = count + 1
                a(count) = x Mod 1000
                x = x \ 1000
            End While
            If count = 4 Then
                If a(4) <> 0 Then
                    s = s & Harfi(a(4)) & " تیلیارد "
                    If (a(3) <> 0) Or (a(2) <> 0) Or (a(1) <> 0) Or (a(0) <> 0) Then
                        s = s & " و "
                    End If
                End If
                count = count - 1
            End If
            If count = 3 Then
                If a(3) <> 0 Then
                    s = s & Harfi(a(3)) & " میلیارد "
                    If (a(2) <> 0) Or (a(1) <> 0) Or (a(0) <> 0) Then
                        s = s & " و "
                    End If
                End If
                count = count - 1
            End If
            If count = 2 Then
                If a(2) <> 0 Then
                    s = s & Harfi(a(2)) & " میلیون "
                    If (a(1) <> 0) Or (a(0) <> 0) Then
                        s = s & " و "
                    End If
                End If
                count = count - 1
            End If
            If count = 1 Then
                If a(1) <> 0 Then
                    s = s & Harfi(a(1)) & " هزار "
                    If (a(0) <> 0) Then
                        s = s & " و "
                    End If
                End If
                count = count - 1
            End If

            If count = 0 Then
                If a(0) <> 0 Then
                    s = s & Harfi(a(0))
                End If
            End If
        End If
        If flag Then
            s = "منفی " + s
        End If
        Return s
    End Function

    Private Sub Mn_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles mn.TextChanged
        If mn.Text <> Nothing Then
            mn.BackColor = Color.Red
            Beep()
            mn.Visible = True
            Label4.Visible = False
            mndate = DateAdd(DateInterval.Second, 3, Now)
        Else
            mn.Visible = True
            mn.BackColor = Color.LightBlue
            Label4.Visible = True
            mndate = DateAdd(DateInterval.Second, -45, Now)
        End If
        Cursor.Show()
    End Sub
    Sub Ribb_miz(ByRef c As Control, ByVal shom As Integer, ByVal kol As Integer)
        Dim x As Integer = Convert.ToInt32((Me.Width - (kol + 1) * 15) / kol)
        c.Size = New Size(x, TabControlPanel2.Height - 6)
        Dim p As Integer = (ribb.Width - (kol) * (c.Width + 15) - 15) / 2 + (shom - 1) * (c.Width + 15) + 15
        c.Location = New Point(p, (TabControlPanel2.Height - c.Height) / 2)
    End Sub
    Public Shared Function ConvertCharArabicToPersian(ByVal Input As String) As String
        Dim Output As String = Input.Trim().Replace(ChrW(1740), ChrW(1610))
        Return Output.Replace(ChrW(1705), ChrW(1603))
    End Function
    Private Sub Ribb_EnabledChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles ribb.EnabledChanged
        mn.Text = Nothing
        Me.IsMdiContainer = False
        ButtonX26.Enabled = ribb.Enabled
        pic.Visible = ribb.Enabled
        mn.Text = ""
        mn.Visible = False
        Label4.Visible = True
        MyRefresh = False
        If HamkaranShift.Visible Then
            ShiftSelect.Enabled = ribb.Enabled
        End If
        pic.Visible = ribb.Enabled
    End Sub
    Function kode(ByVal s As String) As String
        Dim t As String = Nothing
        For i As Integer = 0 To s.Length - 1
            If (s(i) >= "0") And (s(i) <= "9") Then
                t &= Chr(Asc(s(i)) + 20)
            Else
                If (s(i) >= "A") And (s(i) <= "Z") Then
                    t &= Chr(Asc(s(i)) + 10)
                Else
                    If (s(i) >= "a") And (s(i) <= "z") Then
                        t &= Chr(Asc(s(i)) - 25)
                    Else
                        t &= s(i)
                    End If
                End If
            End If
        Next
        Return t
    End Function
    Private Sub zaban_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles zaban.Click
        If InputLanguage.CurrentInputLanguage.LayoutName.ToUpper = "US" Or InputLanguage.CurrentInputLanguage.LayoutName.ToUpper = "EN" Then
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("fa-IR"))
        Else
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("en"))
        End If
    End Sub
    Private Sub ButtonX23_Click_1(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonX23.Click

        Try
            conectall.Close()
            Me.Close()
        Catch ex As Exception
            Me.Close()
        End Try

    End Sub



    Private Sub ButtonX26_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX26.Click
        '  Me.IsMdiContainer = False
        For i As Integer = My.Application.OpenForms.Count - 1 To 0 Step -1
            My.Application.OpenForms(i).WindowState = FormWindowState.Minimized
        Next i
    End Sub

    Sub pic1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX23.MouseEnter, ButtonX26.MouseEnter, ButtonX04.MouseEnter, ButtonX01.MouseEnter, ButtonX28.MouseEnter, ButtonX03.MouseEnter, ButtonX02.MouseEnter, ButtonX05.MouseEnter, ButtonX1.MouseEnter, ButtonX2.MouseEnter, ButtonX3.MouseEnter, ButtonX4.MouseEnter, ButtonX5.MouseEnter, ButtonX6.MouseEnter, ButtonX7.MouseEnter, ButtonX8.MouseEnter, ButtonX9.MouseEnter, ButtonX13.MouseEnter, ButtonX14.MouseEnter
        Dim p As Integer = 60
        Dim q As Integer = 60
        If sender.name = "ButtonX26" Or sender.name = "ButtonX23" Or sender.name = "ButtonX28" Then
            p = 40
            q = 40
        End If

        sender.imagefixedsize = New Size(p, q)
        For Each v As Tips In Tip
            If v Is Nothing = False Then
                If v.Cnt.Name = sender.name Then
                    Dim superTooltip As New SuperTooltipInfo()
                    '  superTooltip.HeaderText = "Header text"
                    superTooltip.BodyText = v.Tip
                    '   superTooltip.FooterText = "My footer text"
                    With superTooltip
                        .BodyImage = My.Resources.ResourceManager.GetObject("abc.PNG")
                        .Color = eTooltipColor.BlueMist
                        .CustomSize = New Size(0, 0)
                    End With
                    ' Assign tooltip to a control or DotNetBar component
                    SuperTooltip1.SetSuperTooltip(sender, superTooltip)
                End If
            End If
        Next

    End Sub

    Sub pic2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonX26.MouseLeave, ButtonX23.MouseLeave, ButtonX26.MouseLeave, ButtonX04.MouseLeave, ButtonX01.MouseLeave, ButtonX28.MouseLeave, ButtonX03.MouseLeave, ButtonX02.MouseLeave, ButtonX05.MouseLeave, ButtonX1.MouseLeave, ButtonX2.MouseLeave, ButtonX3.MouseLeave, ButtonX4.MouseLeave, ButtonX5.MouseLeave, ButtonX6.MouseLeave, ButtonX7.MouseLeave, ButtonX8.MouseLeave, ButtonX9.MouseLeave, ButtonX13.MouseLeave, ButtonX14.MouseLeave
        Dim p As Integer = 45
        Dim q As Integer = 45
        If sender.name = "ButtonX26" Or sender.name = "ButtonX23" Or sender.name = "ButtonX28" Then
            p = 30
            q = 30
        End If
        sender.imagefixedsize = New Size(p, q)
        SuperTooltip1.SetSuperTooltip(sender, Nothing)
    End Sub




    Private Sub ButtonX24_Click(sender As System.Object, e As System.EventArgs) Handles ButtonX04.Click
        ribb.Enabled = False
        UserEdit.Show()
    End Sub

    Private Sub ButtonX28_Click(sender As System.Object, e As System.EventArgs) Handles ButtonX28.Click
        Me.Hide()
        program_login.Show()
    End Sub




    'Public Function XmlToExcel(ByVal XMLFile As String, ByVal XLSFile As String)

    '    Dim ex As New Excel.Application

    '    Dim f As New System.IO.FileInfo(XLSFile)
    '    If f.Exists Then
    '        SetAttr(XLSFile, vbNormal)
    '        f.Delete()
    '    End If

    '    Dim fxml As New System.IO.FileInfo(XMLFile)
    '    If fxml.Exists Then
    '        ex.Workbooks.Open(XMLFile)
    '        ex.Workbooks.Item(1).CheckCompatibility = True
    '        ex.DisplayAlerts = False
    '        ex.Workbooks.Item(1).SaveAs(XLSFile, Excel.XlFileFormat.xlWorkbookDefault)
    '        ex.DisplayAlerts = False
    '        ex.Workbooks.Close()
    '        SetAttr(XMLFile, vbNormal)
    '        fxml.Delete()

    '    Else
    '        MessageBox.Show("XML File does not exists")
    '    End If

    '    Dim f2 As New System.IO.FileInfo(XLSFile)
    '    If f2.Exists Then
    '        SetAttr(XLSFile, FileAttribute.Normal)
    '    End If

    '    ex.Quit()
    '    ex = Nothing


    '    Return True
    'End Function



    Private Sub ButtonX01_Click(sender As System.Object, e As System.EventArgs) Handles ButtonX01.Click
        BimehForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX02_Click(sender As Object, e As EventArgs) Handles ButtonX02.Click
        MembersForm.Show()
        ribb.Enabled = False

    End Sub

    Private Sub ButtonX03_Click(sender As Object, e As EventArgs) Handles ButtonX03.Click
        WorkValsForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX05_Click(sender As Object, e As EventArgs) Handles ButtonX05.Click
        GroupForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        WorksFrm.Show()
        ribb.Enabled = False
    End Sub
    Public Function ReversString(ByVal str As String) As String
        Dim s() As String = str.ToString.Split(" ")
        s = s.Reverse.ToArray
        Dim t As String = String.Join(" ", s)
        Return t
    End Function

    Private Sub ButtonX3_Click(sender As Object, e As EventArgs) Handles ButtonX3.Click
        PardakhtForm.Show()
        ribb.Enabled = False
    End Sub
    Public Function FindPersianDAte(ByVal d As DateTime) As String

        Dim shamsi As System.Globalization.PersianCalendar = New System.Globalization.PersianCalendar()
        Return String.Format("{0}/{1}/{2}", shamsi.GetYear(d).ToString("D4"), shamsi.GetMonth(d).ToString("D2"), shamsi.GetDayOfMonth(d).ToString("D2"))

    End Function
    Public Function FindMiladiDate(ByVal d As String) As DateTime
        Dim a() As String = d.Split("/")
        Return New DateTime(Val(a(0)), Val(a(1)), Val(a(2)), New System.Globalization.PersianCalendar)
    End Function

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX8.Click
        FactorsForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX5_Click(sender As Object, e As EventArgs) Handles ButtonX5.Click
        ShiftForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX7_Click(sender As Object, e As EventArgs) Handles ButtonX7.Click
        SematForms.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX6_Click(sender As Object, e As EventArgs) Handles ButtonX6.Click
        ProgramForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX8_Click(sender As Object, e As EventArgs) Handles ShiftSelect.Click
        SelectShiftForm.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX8_EnabledChanged(sender As Object, e As EventArgs) Handles ShiftSelect.EnabledChanged
        '  HamkaranShift.Visible = Not ShiftSelect.Enabled
    End Sub

    Private Sub ButtonX4_Click(sender As Object, e As EventArgs) Handles ButtonX4.Click
        ReportForm.Show()
    End Sub

    Private Sub ButtonX2_Click_1(sender As Object, e As EventArgs) Handles ButtonX2.Click
        GovahiForm.Show()
        ribb.Enabled = False
    End Sub
    Public Function FindDayName(ByVal d As DateTime) As String
        Dim s As String = ""
        Select Case d.DayOfWeek
            Case DayOfWeek.Friday : s = "جمعه"
            Case DayOfWeek.Saturday : s = "شنبه"
            Case DayOfWeek.Sunday : s = "یک شنبه"
            Case DayOfWeek.Monday : s = "دوشنبه"
            Case DayOfWeek.Tuesday : s = "سه شنبه"
            Case DayOfWeek.Wednesday : s = "چهار شنبه"
            Case DayOfWeek.Thursday : s = "پنج شنبه"
        End Select
        Return s
    End Function
    Public Function FindDatesByI(ByVal i As Integer, ByVal d1 As DateTime, ByVal d2 As DateTime) As String
        Dim day As DayOfWeek = FindDayOfWeek(i)
        While (d1.DayOfWeek <> day)
            d1 = d1.AddDays(1)
        End While
        Dim s As String = FindDayName(d1) & "@"
        Dim ts As TimeSpan = d2 - d1
        Dim tt As String = ""
        While ts.Days >= 0
            tt &= "_" & FindPersianDAte(d1)
            d1 = d1.AddDays(7)
            ts = d2 - d1
        End While
        If tt.Length > 0 Then
            tt = tt.Remove(0, 1)
        End If
        Return s & tt
    End Function
    Public Function FindDayOfWeek(ByVal i As Integer) As DayOfWeek
        Select Case i
            Case 1 : Return DayOfWeek.Saturday
            Case 2 : Return DayOfWeek.Sunday
            Case 3 : Return DayOfWeek.Monday
            Case 4 : Return DayOfWeek.Tuesday
            Case 5 : Return DayOfWeek.Wednesday
            Case 6 : Return DayOfWeek.Thursday
            Case 7 : Return DayOfWeek.Friday
        End Select
        Return DayOfWeek.Saturday
    End Function



    Private Sub ButtonX9_Click(sender As Object, e As EventArgs) Handles ButtonX9.Click
        WeeklyPrograming.Show()
        ribb.Enabled = False
    End Sub

    Private Sub ButtonX10_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub SelectedDarooGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles SelectedDarooGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex <= 3 Then
            Dim flag As Boolean = True
            For i As Integer = 0 To SabadGrid.Rows.Count - 1
                With SabadGrid.Rows(i)
                    If SelectedDarooGrid.Rows(e.RowIndex).Cells(0).Value = .Cells(0).Value And SelectedDarooGrid.Rows(e.RowIndex).Cells(2).Value = .Cells(2).Value And SelectedDarooGrid.Rows(e.RowIndex).Cells(3).Value = .Cells(3).Value Then
                        flag = False
                        SabadGrid.Rows(i).Cells(1).Value = Val(SabadGrid.Rows(i).Cells(1).Value) + Val(SelectedDarooGrid.Rows(e.RowIndex).Cells(1).Value)
                        Exit For
                    End If
                End With
            Next
            If flag Then
                With SabadGrid
                    .Rows.Add()
                    Dim db As New MyDBDataContext(st)
                    With .Rows(.Rows.Count - 1)
                        .Cells(0).Value = SelectedDarooGrid.Rows(e.RowIndex).Cells(0).Value
                        .Cells(0).ToolTipText = SelectedDarooGrid.Rows(e.RowIndex).Cells(0).ToolTipText
                        .Cells(1).Value = SelectedDarooGrid.Rows(e.RowIndex).Cells(1).Value
                        .Cells(2).Value = SelectedDarooGrid.Rows(e.RowIndex).Cells(2).Value
                        .Cells(2).ToolTipText = SelectedDarooGrid.Rows(e.RowIndex).Cells(2).ToolTipText
                        .Cells(3).Value = SelectedDarooGrid.Rows(e.RowIndex).Cells(3).Value
                        .Cells(4).Value = 0
                        ' If db.Works.Single(Function(p) p.id = Val(.Cells(0).ToolTipText)).PardakhtPercent = 0 Then
                        .Cells(4).ReadOnly = False
                        ' Else
                        '.Cells(4).ReadOnly = False
                        '  End If
                        .Cells(6).Value = 0
                        .Cells(7).Value = "1"
                        FillDataGridSabadComboErjaBe(.Index)
                        .Cells(8).Value = "حذف"
                    End With
                End With
            End If
        End If
    End Sub

    Private Sub SabadGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles SabadGrid.CellClick
        If e.RowIndex >= 0 And e.ColumnIndex = 8 Then
            SabadGrid.Rows.RemoveAt(e.RowIndex)
        End If
    End Sub

    Private Sub ExpandablePanel2_ExpandedChanged(sender As Object, e As ExpandedChangeEventArgs) Handles ExpandablePanel2.ExpandedChanged
        Search.Text = ""
    End Sub
    Public Sub ADDButtons()
        Dim db As MyDBDataContext = New MyDBDataContext(st)
        ' Dim i As Integer = 0
        '  Dim x As Integer = db.Works.Where(Function(p) db.WorkDaroos.Where(Function(pp) pp.WorkId = p.id).Count > 0).Count
        ' Dim width As Integer = (ExpandablePanel2.Width - (x + 1) * 5) / x
        Dim witdh As Integer = Search.Location.X
        For Each f As Work In db.Works.Where(Function(p) db.WorkDaroos.Where(Function(pp) pp.WorkId = p.id).Count > 0).OrderByDescending(Function(p) p.id)
            Dim bb As DevComponents.DotNetBar.ButtonX = New ButtonX
            bb.Width = f.name.Length * 7
            bb.Height = 17
            bb.Text = f.name
            bb.Name = "BT" & f.id.ToString
            bb.Location = New Point(witdh, 46)
            AddHandler bb.Click, AddressOf BBClick
            witdh += bb.Width + 5
            bb.Font = New Font("Tahoma", 8)
            ExpandablePanel2.Controls.Add(bb)
            '   i += 1
        Next
    End Sub
    Public Sub BBClick(sender As Object, e As EventArgs)
        Dim x As Integer = Val(sender.name.ToString.Replace("BT", ""))
        UpdateGridDaroo(x, Search.Text)
    End Sub
    Private Sub ExpandablePanel2_VisibleChanged(sender As Object, e As EventArgs) Handles ExpandablePanel2.VisibleChanged
        If FactorsForm Is Nothing = False And ExpandablePanel2.Expanded Then
            Label1.Text = "ثبت دارو برای فاکتور آقای/خانم: " & GBB.nameFamily
            Label1.Visible = True
        Else
            Label1.Visible = False
        End If
        Search.Text = ""
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        ExpandablePanel2.Expanded = Not ExpandablePanel2.Expanded
    End Sub

    Private Sub ButtonX10_Click_1(sender As Object, e As EventArgs) Handles ButtonX10.Click
        If SabadGrid.Rows.Count = 0 Then
            Exit Sub
        End If

        ChapFish()
        PrintFish(GrId, 0, True)

    End Sub
    Public Sub ChapFish()
          Dim db As MyDBDataContext = New MyDBDataContext(st)
        For iii As Integer = 0 To SabadGrid.Rows.Count - 1
            ValGridsq.Rows.Clear()
            KadrVals.Rows.Clear()
            TajvizGrid.Rows.Clear()
            With SabadGrid
                If .Rows(iii).Cells(9).Value = False Then
                    Dim bimeh As Bimeh = db.Bimehs.First(Function(p) p.id = Val(GBB.BimehId))

                    Dim tozihat As String = ""
                    Dim count As Integer = 0
                    Dim workId As Integer = Val(SabadGrid.Rows(iii).Cells(0).ToolTipText)
                    count += Val(.Rows(iii).Cells(1).Value)
                    Dim sematId As Integer = Val(.Rows(iii).Cells(2).ToolTipText)
                    Dim Mosharekat As Boolean = .Rows(iii).Cells(3).Value
                    Dim GeimatVasayel As Integer = Val(.Rows(iii).Cells(4).Value)
                    Dim ErjaBe As String = .Rows(iii).Cells(5).Value
                    Dim Takhfif As Integer = Val(.Rows(iii).Cells(6).Value)
                    tozihat &= "-" & .Rows(iii).Cells(0).Value & "(" & bimeh.name & ")"
                    If (.Rows(iii).Cells(7).Value) <> "1" Then
                        tozihat &= " (دوز:" & .Rows(iii).Cells(7).Value & ")"
                    End If
                    If Val(.Rows(iii).Cells(1).Value) > 1 Then
                        tozihat &= "*" & .Rows(iii).Cells(1).Value

                    End If

                    .Rows(iii).Cells(9).Value = True
                    For j As Integer = iii + 1 To .Rows.Count - 1
                        If .Rows(j).Cells(9).Value = False Then
                            Dim workId1 As Integer = Val(SabadGrid.Rows(j).Cells(0).ToolTipText)
                            Dim sematId1 As Integer = Val(.Rows(j).Cells(2).ToolTipText)
                            Dim Mosharekat1 As Boolean = .Rows(j).Cells(3).Value
                            Dim ErjaBe1 As String = .Rows(j).Cells(5).Value
                            Dim Takhfif1 As Integer = Val(.Rows(j).Cells(6).Value)
                            If Takhfif = Takhfif1 And ErjaBe = ErjaBe1 And Mosharekat = Mosharekat1 And sematId1 = sematId And workId = workId1 Then
                                GeimatVasayel += Val(.Rows(j).Cells(4).Value)
                                tozihat &= "-" & .Rows(j).Cells(0).Value
                                If (.Rows(j).Cells(7).Value) <> "1" Then
                                    tozihat &= " (دوز:" & .Rows(j).Cells(7).Value & ")"
                                End If
                                If Val(.Rows(j).Cells(1).Value) > 1 Then
                                    tozihat &= "*" & .Rows(j).Cells(1).Value

                                End If
                                count += Val(.Rows(j).Cells(1).Value)
                                .Rows(j).Cells(9).Value = True
                            End If
                        End If
                    Next
                    If tozihat.Trim.Length > 0 Then
                        tozihat = tozihat.Remove(0, 1)
                    End If
                    UpdateGeimat(workId, Val(GBB.BimehId), count, GeimatVasayel, Takhfif, ErjaBe, Mosharekat)
                    SabtAndChap(False, 1, tozihat, ErjaBe, GeimatVasayel, workId, Val(GBB.BimehId), count, Takhfif, DoubleInput1.Value)
                    ValGridsq.Rows.Clear()
                    TajvizGrid.Rows.Clear()
                    KadrVals.Rows.Clear()
                End If
            End With
        Next
        FactorsForm.CleargridSelection()
        ExpandablePanel2.Expanded = False
        FactorsForm.SumFactor.Text = 0
        If GBB.GroupId.Trim <> "" Then
            If db.FactorGroups.Single(Function(p) p.id = Val(GBB.GroupId.Trim)).Factors.Count > 0 Then
                FactorsForm.SumFactor.Text = db.Factors.Where(Function(p) p.FGroupID = Val(GBB.GroupId.Trim)).Select(Function(p) p.Pardakhti).Sum.ToString("N0")
            End If
        End If
        SabadGrid.Rows.Clear()
        Dim e As New EventArgs()
        FactorsForm.ButtonX4_Click(FactorsForm.ButtonX4, e)
    End Sub
    Public Sub FillDataGridSabadComboErjaBe(ByVal row As Integer)
        Dim c As DataGridViewComboBoxCell = New DataGridViewComboBoxCell
        Dim db As MyDBDataContext = New MyDBDataContext(st)
        c = SabadGrid.Rows(row).Cells(5)
        Dim work As Work = db.Works.Single(Function(p) p.id = (SabadGrid.Rows(row).Cells(0).ToolTipText))
        c.Items.Clear()

        For Each m As MemberDarmanghah In db.MemberDarmanghahs.Where(Function(p) db.BarnamehMahanehs.Where(Function(pp) pp.tarikh = GBB.ShiftDate And pp.shift = GBB.ShiftId And pp.KadrId = p.id).Count > 0)
            Dim f As Boolean = False
            For Each tt As Semat_Work In work.Group.Semat_Works
                If m.Member_Semats.Where(Function(p) p.SematID = tt.SematID).Count > 0 Then
                    If db.BarnamehMahanehs.Where(Function(pp) pp.tarikh = GBB.ShiftDate And pp.shift = GBB.ShiftId And pp.KadrId = m.id And pp.ShoglId = tt.SematID).Count > 0 Then
                        If c.Items.Contains(tt.Semat.name & ":" & m.family & "-" & m.name) = False Then
                            c.Items.Add(tt.Semat.name & ":" & m.family & "-" & m.name)
                        End If
                    End If
                End If
            Next
        Next

        If c.Items.Count = 1 Then
            c.Value = c.Items(0).ToString
        End If
    End Sub

    Private Sub WorkID_Click(sender As Object, e As EventArgs)

    End Sub
    Sub UpdateGeimat(ByVal Faliyyatid As Integer, ByVal BimehId As Integer, ByVal Count As Integer, ByVal GeimatVasayel As Integer, ByVal Takhfif As Integer, ByVal SelectErjaBe As String, ByVal Moshrekat As Boolean)
        If BimehId > 0 And Faliyyatid > 0 Then
            With ValGridsq
                .Rows.Clear()
                .Rows.Add(4)
                Dim db As MyDBDataContext = New MyDBDataContext(st)
                .Rows(0).Cells(0).Value = "قیمت:"
                Dim vv As WorkVal = db.WorkVals.Single(Function(p) p.WorkId = Faliyyatid And p.BimehId = BimehId)
                .Rows(0).Cells(1).Value = vv.GKol
                .Rows(0).Cells(2).Value = Count * vv.GKol
                .Rows(1).Cells(0).Value = "تخفیف بیمه ای:"
                .Rows(1).Cells(1).Value = vv.GKol - vv.Geimat
                .Rows(1).Cells(2).Value = Count * (vv.GKol - vv.Geimat)
                .Rows(2).Cells(0).Value = "هزینه وسایل:"
                .Rows(2).Cells(1).Value = 0
                .Rows(2).Cells(2).Value = GeimatVasayel
                .Rows(3).Cells(0).Value = "قابل پرداخت:"
                .Rows(3).Cells(1).Value = vv.Geimat
                .Rows(3).Cells(2).Value = Count * vv.Geimat + GeimatVasayel
                Dim cc As Integer = Takhfif
                TajvizGrid.Rows.Clear()
                Dim i As Integer = 0
                For Each dd As Integer In db.WorkSematVals.Where(Function(p) (p.ValSabet > 0 Or p.Darsad > 0) And p.WorkId = Faliyyatid And p.ShiftId = Asli.ShiftID).Select(Function(p) p.SematId).Distinct
                    With TajvizGrid
                        If db.BarnamehMahanehs.Where(Function(p) p.tarikh = GBB.ShiftDate And GBB.ShiftId And p.ShoglId = dd And p.KadrId > 0).Count > 0 Then
                            .Rows.Add(1)
                            With .Rows(i)
                                Dim pp As Semat = db.Semats.Single(Function(p) p.id = dd)
                                .Cells(0).Value = pp.name
                                .Cells(0).ToolTipText = pp.id
                                Dim ds As WorkSematVal = db.WorkSematVals.Single(Function(mp) mp.WorkId = Faliyyatid And mp.ShiftId = GBB.ShiftId And mp.SematId = dd)
                                If (ds.Darsad > 0 Or ds.ValSabet > 0) And ds.SharteTajviz = 0 Then
                                    .Cells(1).Value = True
                                Else
                                    .Cells(1).Value = Moshrekat
                                End If
                            End With
                        End If
                    End With
                    i += 1
                Next
                UpdateVals(SelectErjaBe, Faliyyatid, BimehId, Count, Takhfif)
            End With
        End If

    End Sub
    Sub UpdateVals(ByVal SelectErjaBe As String, ByVal Faliyyatid As Integer, ByVal bimehId As Integer, ByVal count As Integer, ByVal takhfif As Integer)
        If SelectErjaBe Is Nothing = False And ValGridsq.Rows.Count > 0 Then
            Dim db As New MyDBDataContext(st)
            Dim mm As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.name = SelectErjaBe.ToString.Split("-")(1) And p.family = SelectErjaBe.ToString.Split("-")(0).Split(":")(1))
            KadrVals.Rows.Clear()
            Dim v1Semat As Semat = db.Semats.Single(Function(p) p.name = SelectErjaBe.ToString.Split(":")(0).Trim)
            Dim work As Work = db.Works.Single(Function(p) p.id = Faliyyatid)

            For i As Integer = 0 To TajvizGrid.Rows.Count - 1
                If Convert.ToBoolean(TajvizGrid.Rows(i).Cells(1).Value) = True Then
                    With KadrVals
                        Dim www As Integer = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                        .Rows.Add(1)
                        With .Rows(.Rows.Count - 1)
                            Dim mmmm As MemberDarmanghah = db.MemberDarmanghahs.Single(Function(p) p.id = db.BarnamehMahanehs.Single(Function(pkp) pkp.tarikh = GBB.ShiftDate And pkp.shift = GBB.ShiftId And pkp.ShoglId = www).KadrId)
                            .Cells(0).Value = mmmm.family & "-" & mmmm.name
                            .Cells(0).ToolTipText = mmmm.id
                            Dim pk As WorkSematVal = db.WorkSematVals.Single(Function(p) p.ShiftId = GBB.ShiftId And p.SematId = www And p.WorkId = work.id)
                            If pk.ValSabet = 0 Then
                                .Cells(1).Value = Convert.ToInt64((db.WorkVals.Single(Function(p) p.BimehId = bimehId And p.WorkId = Faliyyatid).PersentKadr * pk.Darsad / 100) * count * (100 - takhfif) / 100)
                            Else
                                .Cells(1).Value = Convert.ToInt64(pk.ValSabet * count * (100 - takhfif) / 100)

                            End If
                            .Cells(1).ToolTipText = Val(TajvizGrid.Rows(i).Cells(0).ToolTipText)
                        End With
                    End With
                End If
            Next
        End If
    End Sub
    Public Sub PrintFish(ByVal GroupId As Integer, ByVal type As Integer, ByVal IsPrint As Boolean)
        If IsPrint Then
            Dim db As New MyDBDataContext(st)
            db.TempFishBimars.DeleteAllOnSubmit(db.TempFishBimars)
            db.SubmitChanges()
            Dim Gf As FactorGroup = db.FactorGroups.Single(Function(p) p.id = GroupId)
            Dim pnn As IQueryable(Of Factor) = db.Factors.Where(Function(p) p.FGroupID = Val(Gf.id))
            If (type = 0) Then
                pnn = pnn.Where(Function(p) p.IsPrinted = 0)
            End If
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
                        sm = "کودک "
                    End If
                End If
                ff.name = sm & " " & Gf.NameFamily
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
                ff.Erja = db.MemberDarmanghahs.Single(Function(p) p.id = fk.erjaBe).family & "-" & db.MemberDarmanghahs.Single(Function(p) p.id = fk.erjaBe).name
                ff.Ted = fk.Ted
                fk.IsPrinted = 1
                db.TempFishBimars.InsertOnSubmit(ff)
                db.SubmitChanges()

            Next
            Dim Rp As New FastReport.Report
            Rp.Load(add & "\DB\Need\ShFish.frx")
            Rp.PrintSettings.ShowDialog = False
            Rp.SetParameterValue("Tarikh", FindPersianDAte(Now))
            Rp.SetParameterValue("Zaman", Now.Hour.ToString("D2") & ":" & Now.Minute.ToString("D2"))
            Rp.SetParameterValue("ConStr", st)
            Rp.SetParameterValue("Bimeh", "")
            Rp.SetParameterValue("CountVizit", "")
            Rp.SetParameterValue("ShowData", False)
            Rp.SetParameterValue("Name", My.Resources.ResourceManager.GetString($"{ClinicName}Name"))
            Rp.SetParameterValue("Zaman", Now.Hour.ToString("D2") & ":" & Now.Minute.ToString("D2"))
            Rp.Print()
        End If
    End Sub


    Public Sub SabtAndChap(ByVal IsPrint As Boolean, ByVal Type As Integer, ByVal tozihat As String, ByVal SelectErjaBe As String, ByVal GeimatVasayel As Integer, ByVal Faliyyatid As Integer, ByVal bimehId As Integer, ByVal count As Integer, ByVal Takhfif As Integer, ByVal valKart As Integer)
        Dim Gf As New FactorGroup
        Dim db As New MyDBDataContext(st)
        If GBB.GroupId.Trim <> "" Then
            Gf = db.FactorGroups.Single(Function(p) p.id = Val(GBB.GroupId))
        Else
            If db.FactorGroups.Count > 0 Then
                Gf.id = db.FactorGroups.Select(Function(p) p.id).Max + 1
            Else
                Gf.id = 8000001
            End If

        End If
        Gf.sex = GBB.sex
        GrId = Gf.id

        Gf.NameFamily = GBB.nameFamily
        Gf.Tel = GBB.Tel
        Gf.shift = GBB.ShiftId
        Gf.Tarikh = GBB.ShiftDate

        If GBB.GroupId.Trim = "" Then
            db.FactorGroups.InsertOnSubmit(Gf)
            GBB.GroupId = Gf.id.ToString
        End If
        db.SubmitChanges()
        If ValGridsq.Rows.Count > 0 Then
            Dim f As New Factor With {
                .idDay = (db.Works.Single(Function(p) p.id = Faliyyatid).GroupId - 300000) * 1000 + 1
            }
            If GBB.FactorId.Trim <> "" Then
                f = db.Factors.Single(Function(p) p.id = Val(GBB.FactorId))
            Else
                f.FGroupID = Gf.id
                If db.Factors.Count > 0 Then
                    f.id = db.Factors.Select(Function(p) p.id).Max + 1
                    If db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = GBB.ShiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Count > 0 Then
                        f.idDay = db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = GBB.ShiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Select(Function(p) p.idDay).Max + 1
                    End If
                Else
                    f.id = 1000001
                    If db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = GBB.ShiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Count > 0 Then
                        f.idDay = db.Factors.Where(Function(p) db.FactorGroups.Single(Function(pp) pp.id = p.FGroupID).Tarikh = GBB.ShiftDate And db.Works.Single(Function(pp) pp.id = Faliyyatid).GroupId = db.Works.Single(Function(pp) pp.id = p.Workid).GroupId).Select(Function(p) p.idDay).Max + 1
                    End If
                End If
            End If

            f.tozihat = tozihat
            f.BimehId = bimehId
            f.erjaBe = db.MemberDarmanghahs.Single(Function(p) p.name = SelectErjaBe.ToString.Split("-")(1) And p.family = SelectErjaBe.ToString.Split("-")(0).Split(":")(1)).id
            f.SematId = db.Semats.Single(Function(p) p.name = SelectErjaBe.ToString.Split(":")(0)).id
            f.GeimatVasayel = Val(ValGridsq.Rows(2).Cells(2).Value)
            f.GeimatKasrBimeh = Val(ValGridsq.Rows(1).Cells(1).Value)
            f.GeimatKol = Val(ValGridsq.Rows(0).Cells(1).Value) + GeimatVasayel
            f.Pardakhti = Convert.ToInt64((1 - Takhfif / 100) * Val(ValGridsq.Rows(3).Cells(1).Value) * count) + Val(ValGridsq.Rows(2).Cells(2).Value)
            '   f.idDay = (db.Works.Single(Function(p) p.id = Faliyyatid).GroupId - 300000) * 1000 + 1
            f.ValKarti = valKart
            f.IsPrinted = 0
            f.Ted = count
            f.Takhfif = Takhfif
            f.UserLogined = CurentUser
            f.Workid = Faliyyatid

            If GBB.FactorId.Trim = "" Then
                f.ZakhirehTime = Now
                db.Factors.InsertOnSubmit(f)
            End If
            db.SubmitChanges()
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
            db.FactorSahms.DeleteAllOnSubmit(db.FactorSahms.Where(Function(p) p.FactorId = f.id))
            db.SubmitChanges()

            For i As Integer = 0 To KadrVals.Rows.Count - 1
                Dim mm As New FactorSahm
                Dim www As Integer = Val(KadrVals.Rows(i).Cells(1).ToolTipText)
                Dim qqq As Integer = Val(KadrVals.Rows(i).Cells(0).ToolTipText)
                If db.FactorSahms.Where(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq).Count > 0 Then
                    mm = db.FactorSahms.Single(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq)
                Else
                    If db.FactorSahms.Count > 0 Then
                        mm.id = db.FactorSahms.Select(Function(p) p.id).Max + 1
                    Else
                        mm.id = 30000001
                    End If
                    mm.SematID = Val(KadrVals.Rows(i).Cells(1).ToolTipText)
                    mm.MemberId = Val(KadrVals.Rows(i).Cells(0).ToolTipText)
                    mm.FactorId = f.id
                End If
                mm.Val = Val(KadrVals.Rows(i).Cells(1).Value)
                If db.FactorSahms.Where(Function(p) p.FactorId = f.id And p.SematID = www And p.MemberId = qqq).Count = 0 Then
                    db.FactorSahms.InsertOnSubmit(mm)
                End If
                db.SubmitChanges()
                FactorsForm.CheckAndInsertHozorTbl(mm.MemberId, mm.Factor.FactorGroup.Tarikh, mm.Factor.FactorGroup.shift, mm.SematID)

            Next

            '   FactorsForm.FactorID.Text = ""
            '   FactorsForm.GroupIdFactor.Text = ""
        Else
            '   FactorsForm.FactorID.Text = ""
        End If

        FactorsForm.UpdateRight()
        FactorsForm.FindSandog()

        If FactorsForm.FaliyyatGrid.Rows.Count > 0 Then
            FactorsForm.FaliyyatGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        End If
        FactorsForm.GroupGrid.Rows(0).Cells(0).Style.BackColor = Color.White
        db.SubmitChanges()
        If IsPrint = False Then
            FactorsForm.UpdateRiz()
        End If

    End Sub


    Private Sub ButtonX11_Click(sender As Object, e As EventArgs) Handles ButtonX11.Click
        If SabadGrid.Rows.Count = 0 Then
            Exit Sub
        End If

        ChapFish()
        PrintFish(GrId, 1, True)

    End Sub

    Private Sub Search_GotFocus(sender As Object, e As EventArgs) Handles Search.GotFocus
        InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("en"))
    End Sub

    Private Sub Search_LostFocus(sender As Object, e As EventArgs) Handles Search.LostFocus
        InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(New System.Globalization.CultureInfo("fa-IR"))
    End Sub
    Public Sub UpdateGridDaroo(ByVal Faliyyatid As Integer, ByVal SearchString As String)
        SelectedDarooGrid.Rows.Clear()
        DoubleInput1.Value = 0
        Dim db As New MyDBDataContext(st)
        Dim ppo As IQueryable(Of WorkDaroo) = db.WorkDaroos.Where(Function(p) p.WorkId = Faliyyatid).OrderBy(Function(p) p.ListDaroo.Olaviyyat)
        If Faliyyatid > 0 Then
            FalliyatId = Faliyyatid
        End If
        If SearchString.Trim.Length > 0 Then
            ppo = db.WorkDaroos.Where(Function(p) p.WorkId = Faliyyatid And p.ListDaroo.Name.ToLower.Contains(SearchString.Trim.ToLower)).OrderBy(Function(p) p.ListDaroo.Olaviyyat)
        End If
        Dim flag As Boolean = False
        Dim list As New List(Of Int32)
        If GBB.GroupId.Trim.Length > 0 Then
            Dim group As FactorGroup = db.FactorGroups.Single(Function(p) p.id = Val(GBB.GroupId.Trim))
            For Each f As Factor In group.Factors
                If db.RizSettings.Where(Function(p) p.Type = 1 And p.GroupId = db.Works.Single(Function(pp) pp.id = f.Workid).GroupId).Count > 0 Then
                    flag = True
                    list.AddRange(f.FactorSahms.Select(Function(p) p.SematID))
                    Exit For
                End If
            Next
        End If
        For Each pp As WorkDaroo In ppo
            With SelectedDarooGrid
                .Rows.Add(1)
                With .Rows(.Rows.Count - 1)
                    .Cells(0).Value = pp.ListDaroo.Name & " (" & If(db.Works.Single(Function(p) p.id = Faliyyatid).name, "-") & ")"
                    .Cells(0).ToolTipText = Faliyyatid
                    .Cells(1).Value = 1
                    .Cells(2).Value = ""
                    .Cells(2).ToolTipText = ""
                    For Each tt As WorkSematVal In db.WorkSematVals.Where(Function(p) p.WorkId = Faliyyatid And p.SharteTajviz = 1 And p.ShiftId = GBB.ShiftId And (p.ValSabet > 0 Or p.Darsad > 0)).ToList().Where(Function(p) list.Any(Function(ppp) ppp = p.SematId)).ToList()
                        .Cells(2).Value &= "-" & db.Semats.Single(Function(p) p.id = tt.SematId).name
                        .Cells(2).ToolTipText &= "_" & tt.SematId
                    Next
                    If .Cells(2).ToolTipText.Trim.Length > 0 Then
                        .Cells(2).ToolTipText = .Cells(2).ToolTipText.Trim.Remove(0, 1)
                    End If
                    If .Cells(2).Value.Trim.Length > 0 Then
                        .Cells(2).Value = .Cells(2).Value.Trim.Remove(0, 1)
                    End If
                    If .Cells(2).ToolTipText.Trim.Length = 0 Then
                        '  .Cells(4).ReadOnly = True
                    End If
                    .Cells(3).Value = flag

                End With
            End With
        Next
    End Sub

    Private Sub Search_MouseClick(sender As Object, e As MouseEventArgs) Handles Search.MouseClick
        Search.SelectAll()
    End Sub

    Private Sub Search_TextChanged(sender As Object, e As EventArgs) Handles Search.TextChanged
        UpdateGridDaroo(FalliyatId, Search.Text.Trim)
    End Sub

    Private Sub ButtonX12_Click(sender As Object, e As EventArgs) Handles ButtonX12.Click

        If SabadGrid.Rows.Count = 0 Then
            Exit Sub
        End If


        ChapFish()
        PrintFish(GrId, 1, False)

    End Sub
    Public Sub GetBackUp(ByVal Tarikh As String, ByVal ShiftId As Integer)
        Dim DataConn As New SqlConnection(st)
        Dim dd As New IO.DirectoryInfo(add & "/BackUps")
        If dd.Exists = False Then
            dd.Create()
        End If
        DataConn.Open()
        If (True) Then
            Dim strSql As String = "SELECT * FROM  factorGroups where tarikh='" & Tarikh & "' and shift=" & ShiftId.ToString
            Dim sqlComm As New SqlCommand(strSql, DataConn)
            Dim da As New SqlDataAdapter(sqlComm)
            Dim ds As New DataSet()
            da.Fill(ds)
            ds.Tables(0).WriteXml(add & "/BackUps/" & Tarikh.Replace("/", "") & "_" & ShiftId.ToString & "_1" & ".Bak")
        End If
        If (True) Then
            Dim strSql As String = "select * from factors where FgroupID in (SELECT id FROM  factorGroups where tarikh='" & Tarikh & "' and shift=" & ShiftId.ToString & ")"
            Dim sqlComm As New SqlCommand(strSql, DataConn)
            Dim da As New SqlDataAdapter(sqlComm)
            Dim ds As New DataSet()
            da.Fill(ds)
            ds.Tables(0).WriteXml(add & "/BackUps/" & Tarikh.Replace("/", "") & "_" & ShiftId.ToString & "_2" & ".Bak")
        End If
        If (True) Then
            Dim strSql As String = "select * from  FactorSahm where factorid in(select id from factors where FgroupID in (SELECT id FROM  factorGroups where tarikh='" & Tarikh & "' and shift=" & ShiftId.ToString & "))"
            Dim sqlComm As New SqlCommand(strSql, DataConn)
            Dim da As New SqlDataAdapter(sqlComm)
            Dim ds As New DataSet()
            da.Fill(ds)
            ds.Tables(0).WriteXml(add & "/BackUps/" & Tarikh.Replace("/", "") & "_" & ShiftId.ToString & "_3" & ".Bak")
        End If
        If (True) Then
            Dim strSql As String = "select * from  MosharekatInfactor where factorid in(select id from factors where FgroupID in (SELECT id FROM  factorGroups where tarikh='" & Tarikh & "' and shift=" & ShiftId.ToString & "))"
            Dim sqlComm As New SqlCommand(strSql, DataConn)
            Dim da As New SqlDataAdapter(sqlComm)
            Dim ds As New DataSet()
            da.Fill(ds)
            ds.Tables(0).WriteXml(add & "/BackUps/" & Tarikh.Replace("/", "") & "_" & ShiftId.ToString & "_4" & ".Bak")
        End If

        DataConn.Close()
    End Sub

    Private Sub ButtonX13_Click(sender As Object, e As EventArgs) Handles ButtonX13.Click
        ChangeValKadrForm.Show()
    End Sub

    Private Sub HamkaranShift_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles HamkaranShift.CellClick
        Dim db As New MyDBDataContext(st)
        If (e.RowIndex >= 1 And e.ColumnIndex = 1) Then
            Dim str As String = HamkaranShift.Rows(e.RowIndex).Cells(1).ToolTipText
            If db.BarnamehMahanehs.Where(Function(p) p.id = Val(str)).Count() > 0 Then
                Dim br As BarnamehMahaneh = db.BarnamehMahanehs.First(Function(p) p.id = Val(str))
                db.BarnamehMahanehs.DeleteOnSubmit(br)
                db.SubmitChanges()
                SelectShiftForm.DayDate = ShiftTarikh
                SelectShiftForm.DayShift = ShiftID
                SelectShiftForm.UpdateAndExit()
            End If
        End If
    End Sub


    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Token()
    End Sub



    Private Sub ButtonX14_Click(sender As Object, e As EventArgs) Handles ButtonX14.Click
        KasrSandogForm.Show()
    End Sub
End Class
