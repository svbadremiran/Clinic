<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SabetForm
    Inherits DevComponents.DotNetBar.Office2007Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim FarsiDate1 As AmirCalendar.FarsiDate = New AmirCalendar.FarsiDate()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SabetForm))
        Me.ButtonX7 = New DevComponents.DotNetBar.ButtonX()
        Me.Shifts = New System.Windows.Forms.ComboBox()
        Me.SematHa = New System.Windows.Forms.ComboBox()
        Me.DataGridViewX1 = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New AmirCalendar.DataGridViewFarsiDatePickerColumn()
        Me.Column2 = New DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn()
        Me.Column5 = New AmirCalendar.DataGridViewFarsiDatePickerColumn()
        Me.Column3 = New DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn()
        Me.Column6 = New DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.ButtonX2 = New DevComponents.DotNetBar.ButtonX()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.DataGridViewX1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtonX7
        '
        Me.ButtonX7.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX7.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX7.Enabled = False
        Me.ButtonX7.Location = New System.Drawing.Point(12, 46)
        Me.ButtonX7.Name = "ButtonX7"
        Me.ButtonX7.Size = New System.Drawing.Size(70, 23)
        Me.ButtonX7.TabIndex = 78
        Me.ButtonX7.TabStop = False
        Me.ButtonX7.Text = "تائید"
        '
        'Shifts
        '
        Me.Shifts.FormattingEnabled = True
        Me.Shifts.Location = New System.Drawing.Point(314, 48)
        Me.Shifts.Name = "Shifts"
        Me.Shifts.Size = New System.Drawing.Size(200, 21)
        Me.Shifts.TabIndex = 77
        Me.Shifts.Text = "انتخاب شیفت..."
        '


        'SematHa
        '
        Me.SematHa.FormattingEnabled = True
        Me.SematHa.Location = New System.Drawing.Point(88, 46)
        Me.SematHa.Name = "SematHa"
        Me.SematHa.Size = New System.Drawing.Size(220, 21)
        Me.SematHa.TabIndex = 79
        Me.SematHa.Text = "انتخاب سمت..."
        '
        'DataGridViewX1
        '
        Me.DataGridViewX1.AllowUserToAddRows = False
        Me.DataGridViewX1.AllowUserToDeleteRows = False
        Me.DataGridViewX1.AllowUserToResizeColumns = False
        Me.DataGridViewX1.AllowUserToResizeRows = False
        Me.DataGridViewX1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewX1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column4, Me.Column2, Me.Column5, Me.Column3, Me.Column6})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewX1.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewX1.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.DataGridViewX1.Location = New System.Drawing.Point(12, 75)
        Me.DataGridViewX1.Name = "DataGridViewX1"
        Me.DataGridViewX1.Size = New System.Drawing.Size(633, 234)
        Me.DataGridViewX1.TabIndex = 80
        '
        'Column1
        '
        Me.Column1.HeaderText = "نام و نام خانوادگی"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 200
        '
        'Column4
        '
        Me.Column4.DateFormat = AmirCalendar.DateFormat.[Short]
        Me.Column4.HeaderText = "از تاریخ"
        Me.Column4.Name = "Column4"
        Me.Column4.ShowFarsiDigitInCell = False
        Me.Column4.Theme = AmirCalendar.CalendarTheme.WhiteSmoke
        Me.Column4.Width = 80
        '
        'Column2
        '
        Me.Column2.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Column2.BackgroundStyle.Class = "DataGridViewBorder"
        Me.Column2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column2.Culture = New System.Globalization.CultureInfo("en-US")
        Me.Column2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Column2.HeaderText = "از ساعت"
        Me.Column2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Column2.Mask = "00:00"
        Me.Column2.Name = "Column2"
        Me.Column2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Column2.Text = "  :"
        Me.Column2.Width = 80
        '
        'Column5
        '
        Me.Column5.DateFormat = AmirCalendar.DateFormat.[Short]
        Me.Column5.HeaderText = "تا تاریخ"
        Me.Column5.Name = "Column5"
        Me.Column5.ShowFarsiDigitInCell = False
        Me.Column5.Theme = AmirCalendar.CalendarTheme.WhiteSmoke
        Me.Column5.Width = 80
        '
        'Column3
        '
        Me.Column3.BackColor = System.Drawing.SystemColors.Window
        '
        '
        '
        Me.Column3.BackgroundStyle.Class = "DataGridViewBorder"
        Me.Column3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column3.Culture = New System.Globalization.CultureInfo("en-US")
        Me.Column3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Column3.HeaderText = "تا ساعت"
        Me.Column3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Column3.Mask = "00:00"
        Me.Column3.Name = "Column3"
        Me.Column3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Column3.Text = "  :"
        Me.Column3.Width = 80
        '
        'Column6
        '
        Me.Column6.Checked = True
        Me.Column6.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.Column6.CheckValue = "N"
        Me.Column6.HeaderText = "حذف؟"
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 50
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Location = New System.Drawing.Point(12, 318)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(70, 23)
        Me.ButtonX1.TabIndex = 81
        Me.ButtonX1.TabStop = False
        Me.ButtonX1.Text = "خروج"
        '
        'ButtonX2
        '
        Me.ButtonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX2.Enabled = False
        Me.ButtonX2.Location = New System.Drawing.Point(88, 318)
        Me.ButtonX2.Name = "ButtonX2"
        Me.ButtonX2.Size = New System.Drawing.Size(70, 23)
        Me.ButtonX2.TabIndex = 82
        Me.ButtonX2.TabStop = False
        Me.ButtonX2.Text = "ذخیره"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(657, 40)
        Me.Label1.TabIndex = 83
        Me.Label1.Text = "ثبت  و ویرایش زمانهای حضور کادر درمانگاه"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SabetForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(657, 352)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonX2)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.DataGridViewX1)
        Me.Controls.Add(Me.SematHa)
        Me.Controls.Add(Me.ButtonX7)
        Me.Controls.Add(Me.Shifts)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SabetForm"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        CType(Me.DataGridViewX1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Private WithEvents ButtonX7 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Shifts As ComboBox
    Friend WithEvents SematHa As ComboBox
    Friend WithEvents DataGridViewX1 As DevComponents.DotNetBar.Controls.DataGridViewX
    Private WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Private WithEvents ButtonX2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Label1 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As AmirCalendar.DataGridViewFarsiDatePickerColumn
    Friend WithEvents Column2 As DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn
    Friend WithEvents Column5 As AmirCalendar.DataGridViewFarsiDatePickerColumn
    Friend WithEvents Column3 As DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn
    Friend WithEvents Column6 As DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn
End Class
