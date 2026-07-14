<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SelectShiftForm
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SelectShiftForm))
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX5 = New DevComponents.DotNetBar.LabelX()
        Me.ShiftGrid = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HamkaranShift = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn()
        Me.MemberReserv = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn()
        Me.MemTxt = New DevComponents.DotNetBar.LabelX()
        Me.TavizGrid = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewButtonXColumn1 = New DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn()
        Me.TavizTxt = New DevComponents.DotNetBar.LabelX()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        CType(Me.ShiftGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HamkaranShift, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MemberReserv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TavizGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        '
        '
        '
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelX3.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelX3.ForeColor = System.Drawing.Color.White
        Me.LabelX3.Location = New System.Drawing.Point(0, 0)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(656, 41)
        Me.LabelX3.TabIndex = 14
        Me.LabelX3.Text = "انتخاب شیفت"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Center
        '

        'LabelX5
        '
        Me.LabelX5.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX5.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX5.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX5.BackgroundStyle.BorderBottomWidth = 1
        Me.LabelX5.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.LabelX5.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.LabelX5.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.LabelX5.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX5.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX5.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX5.BackgroundStyle.BorderLeftWidth = 1
        Me.LabelX5.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX5.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX5.BackgroundStyle.BorderRightWidth = 1
        Me.LabelX5.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX5.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX5.BackgroundStyle.BorderTopWidth = 1
        Me.LabelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX5.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.LabelX5.Location = New System.Drawing.Point(379, 55)
        Me.LabelX5.Name = "LabelX5"
        Me.LabelX5.Size = New System.Drawing.Size(267, 26)
        Me.LabelX5.TabIndex = 42
        Me.LabelX5.Text = "تاریخ شیفت جاری:"
        Me.LabelX5.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'ShiftGrid
        '
        Me.ShiftGrid.AllowUserToAddRows = False
        Me.ShiftGrid.AllowUserToDeleteRows = False
        Me.ShiftGrid.AllowUserToResizeColumns = False
        Me.ShiftGrid.AllowUserToResizeRows = False
        Me.ShiftGrid.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ShiftGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ShiftGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn4})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ShiftGrid.DefaultCellStyle = DataGridViewCellStyle1
        Me.ShiftGrid.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.ShiftGrid.Location = New System.Drawing.Point(381, 87)
        Me.ShiftGrid.Name = "ShiftGrid"
        Me.ShiftGrid.ReadOnly = True
        Me.ShiftGrid.RowHeadersWidth = 21
        Me.ShiftGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.ShiftGrid.ShowCellToolTips = False
        Me.ShiftGrid.Size = New System.Drawing.Size(265, 212)
        Me.ShiftGrid.TabIndex = 51
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "شیفت"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 170
        '
        'HamkaranShift
        '
        Me.HamkaranShift.AllowUserToAddRows = False
        Me.HamkaranShift.AllowUserToDeleteRows = False
        Me.HamkaranShift.AllowUserToResizeColumns = False
        Me.HamkaranShift.AllowUserToResizeRows = False
        Me.HamkaranShift.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.HamkaranShift.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.HamkaranShift.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.DataGridViewTextBoxColumn6, Me.Column2})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.DarkSlateBlue
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DarkSlateBlue
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.HamkaranShift.DefaultCellStyle = DataGridViewCellStyle2
        Me.HamkaranShift.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.HamkaranShift.Location = New System.Drawing.Point(12, 87)
        Me.HamkaranShift.Name = "HamkaranShift"
        Me.HamkaranShift.ReadOnly = True
        Me.HamkaranShift.RowHeadersWidth = 21
        Me.HamkaranShift.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.HamkaranShift.ShowCellToolTips = False
        Me.HamkaranShift.Size = New System.Drawing.Size(363, 212)
        Me.HamkaranShift.TabIndex = 73
        Me.HamkaranShift.Visible = False
        '
        'Column1
        '
        Me.Column1.HeaderText = "سمت"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 70
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.HeaderText = "همکاران شیفت"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Width = 140
        '
        'Column2
        '
        Me.Column2.HeaderText = "انتخاب یا تغییر"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Text = Nothing
        '
        'MemberReserv
        '
        Me.MemberReserv.AllowUserToAddRows = False
        Me.MemberReserv.AllowUserToDeleteRows = False
        Me.MemberReserv.AllowUserToResizeColumns = False
        Me.MemberReserv.AllowUserToResizeRows = False
        Me.MemberReserv.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MemberReserv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MemberReserv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.Column3})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.MemberReserv.DefaultCellStyle = DataGridViewCellStyle3
        Me.MemberReserv.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.MemberReserv.Location = New System.Drawing.Point(379, 341)
        Me.MemberReserv.Name = "MemberReserv"
        Me.MemberReserv.ReadOnly = True
        Me.MemberReserv.RowHeadersWidth = 21
        Me.MemberReserv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.MemberReserv.ShowCellToolTips = False
        Me.MemberReserv.Size = New System.Drawing.Size(265, 212)
        Me.MemberReserv.TabIndex = 75
        Me.MemberReserv.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "نام و نام خانوادگی"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 140
        '
        'Column3
        '
        Me.Column3.HeaderText = "انتخاب"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Text = Nothing
        Me.Column3.Width = 80
        '
        'MemTxt
        '
        Me.MemTxt.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.MemTxt.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.MemTxt.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.MemTxt.BackgroundStyle.BorderBottomWidth = 1
        Me.MemTxt.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.MemTxt.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.MemTxt.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.MemTxt.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.MemTxt.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.MemTxt.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.MemTxt.BackgroundStyle.BorderLeftWidth = 1
        Me.MemTxt.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.MemTxt.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.MemTxt.BackgroundStyle.BorderRightWidth = 1
        Me.MemTxt.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.MemTxt.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.MemTxt.BackgroundStyle.BorderTopWidth = 1
        Me.MemTxt.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.MemTxt.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.MemTxt.Location = New System.Drawing.Point(377, 309)
        Me.MemTxt.Name = "MemTxt"
        Me.MemTxt.Size = New System.Drawing.Size(267, 26)
        Me.MemTxt.TabIndex = 74
        Me.MemTxt.Text = "انتخاب یا تغییر با:"
        Me.MemTxt.TextAlignment = System.Drawing.StringAlignment.Center
        Me.MemTxt.Visible = False
        '
        'TavizGrid
        '
        Me.TavizGrid.AllowUserToAddRows = False
        Me.TavizGrid.AllowUserToDeleteRows = False
        Me.TavizGrid.AllowUserToResizeColumns = False
        Me.TavizGrid.AllowUserToResizeRows = False
        Me.TavizGrid.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TavizGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TavizGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.Column4, Me.DataGridViewButtonXColumn1})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TavizGrid.DefaultCellStyle = DataGridViewCellStyle4
        Me.TavizGrid.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.TavizGrid.Location = New System.Drawing.Point(12, 341)
        Me.TavizGrid.Name = "TavizGrid"
        Me.TavizGrid.ReadOnly = True
        Me.TavizGrid.RowHeadersWidth = 21
        Me.TavizGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.TavizGrid.ShowCellToolTips = False
        Me.TavizGrid.Size = New System.Drawing.Size(361, 212)
        Me.TavizGrid.TabIndex = 76
        Me.TavizGrid.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "تاریخ"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 170
        '
        'Column4
        '
        Me.Column4.HeaderText = "شیفت"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 80
        '
        'DataGridViewButtonXColumn1
        '
        Me.DataGridViewButtonXColumn1.HeaderText = "انتخاب"
        Me.DataGridViewButtonXColumn1.Name = "DataGridViewButtonXColumn1"
        Me.DataGridViewButtonXColumn1.ReadOnly = True
        Me.DataGridViewButtonXColumn1.Text = Nothing
        Me.DataGridViewButtonXColumn1.Width = 60
        '
        'TavizTxt
        '
        Me.TavizTxt.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.TavizTxt.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.TavizTxt.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.TavizTxt.BackgroundStyle.BorderBottomWidth = 1
        Me.TavizTxt.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.TavizTxt.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.TavizTxt.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.TavizTxt.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.TavizTxt.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.TavizTxt.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.TavizTxt.BackgroundStyle.BorderLeftWidth = 1
        Me.TavizTxt.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.TavizTxt.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.TavizTxt.BackgroundStyle.BorderRightWidth = 1
        Me.TavizTxt.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.TavizTxt.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.TavizTxt.BackgroundStyle.BorderTopWidth = 1
        Me.TavizTxt.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TavizTxt.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.TavizTxt.Location = New System.Drawing.Point(12, 309)
        Me.TavizTxt.Name = "TavizTxt"
        Me.TavizTxt.Size = New System.Drawing.Size(359, 26)
        Me.TavizTxt.TabIndex = 77
        Me.TavizTxt.Text = "انتخاب شیفت تعویضی(فقط با شیفت حداکثر سی روز آینده)"
        Me.TavizTxt.TextAlignment = System.Drawing.StringAlignment.Center
        Me.TavizTxt.Visible = False
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Enabled = False
        Me.ButtonX1.Location = New System.Drawing.Point(12, 54)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(134, 23)
        Me.ButtonX1.TabIndex = 78
        Me.ButtonX1.TabStop = False
        Me.ButtonX1.Text = "تائید شیفت و بازگشت"
        '
        'SelectShiftForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(656, 576)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.TavizTxt)
        Me.Controls.Add(Me.TavizGrid)
        Me.Controls.Add(Me.MemberReserv)
        Me.Controls.Add(Me.MemTxt)
        Me.Controls.Add(Me.HamkaranShift)
        Me.Controls.Add(Me.ShiftGrid)
        Me.Controls.Add(Me.LabelX5)
        Me.Controls.Add(Me.LabelX3)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SelectShiftForm"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        CType(Me.ShiftGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HamkaranShift, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MemberReserv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TavizGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Private WithEvents LabelX5 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ShiftGrid As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents HamkaranShift As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MemberReserv As DevComponents.DotNetBar.Controls.DataGridViewX
    Private WithEvents MemTxt As DevComponents.DotNetBar.LabelX
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn
    Private WithEvents TavizTxt As DevComponents.DotNetBar.LabelX
    Friend WithEvents TavizGrid As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewButtonXColumn1 As DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn
    Private WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
End Class
