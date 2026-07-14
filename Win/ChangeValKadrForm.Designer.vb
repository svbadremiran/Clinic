<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ChangeValKadrForm
    Inherits DevComponents.DotNetBar.Office2007Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChangeValKadrForm))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.RizDg = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column9 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column10 = New DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.Shift = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.Okbtn = New DevComponents.DotNetBar.ButtonX()
        Me.RDG = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.NewKadrDg = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ButtonX2 = New DevComponents.DotNetBar.ButtonX()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.Sum = New DevComponents.DotNetBar.LabelX()
        Me.ButtonX3 = New DevComponents.DotNetBar.ButtonX()
        CType(Me.RizDg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RDG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NewKadrDg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(932, 40)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "ویرایش دریافتی کادر شیفت"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LabelX4
        '
        Me.LabelX4.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX4.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX4.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX4.BackgroundStyle.BorderBottomWidth = 1
        Me.LabelX4.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.LabelX4.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.LabelX4.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.LabelX4.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX4.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX4.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX4.BackgroundStyle.BorderLeftWidth = 1
        Me.LabelX4.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX4.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX4.BackgroundStyle.BorderRightWidth = 1
        Me.LabelX4.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX4.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX4.BackgroundStyle.BorderTopWidth = 1
        Me.LabelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX4.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.LabelX4.Location = New System.Drawing.Point(839, 74)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(81, 26)
        Me.LabelX4.TabIndex = 38
        Me.LabelX4.Text = "زمان شیفت:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'RizDg
        '
        Me.RizDg.AllowUserToAddRows = False
        Me.RizDg.AllowUserToDeleteRows = False
        Me.RizDg.AllowUserToResizeColumns = False
        Me.RizDg.AllowUserToResizeRows = False
        Me.RizDg.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RizDg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RizDg.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Column9, Me.Column10})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.RizDg.DefaultCellStyle = DataGridViewCellStyle1
        Me.RizDg.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.RizDg.Location = New System.Drawing.Point(12, 45)
        Me.RizDg.MultiSelect = False
        Me.RizDg.Name = "RizDg"
        Me.RizDg.ReadOnly = True
        Me.RizDg.RowHeadersWidth = 21
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RizDg.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.RizDg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.RizDg.Size = New System.Drawing.Size(551, 466)
        Me.RizDg.TabIndex = 29
        Me.RizDg.TabStop = False
        Me.RizDg.Visible = False
        '
        'Column5
        '
        Me.Column5.HeaderText = "ردیف"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 40
        '
        'Column6
        '
        Me.Column6.HeaderText = "نام بیمار"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column7
        '
        Me.Column7.HeaderText = "توضیحات"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        Me.Column7.Width = 160
        '
        'Column8
        '
        '
        '
        '
        Me.Column8.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column8.DisplayFormat = "n0"
        Me.Column8.HeaderText = "مبلغ کل"
        Me.Column8.Increment = 1.0R
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        Me.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column8.Width = 70
        '
        'Column9
        '
        '
        '
        '
        Me.Column9.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column9.DisplayFormat = "n0"
        Me.Column9.HeaderText = "د. کادر"
        Me.Column9.Increment = 1.0R
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        Me.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column9.Width = 70
        '
        'Column10
        '
        Me.Column10.Checked = True
        Me.Column10.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.Column10.CheckValue = "N"
        Me.Column10.HeaderText = "انتخاب؟"
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        Me.Column10.Width = 60
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Location = New System.Drawing.Point(569, 517)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(351, 23)
        Me.ButtonX1.TabIndex = 30
        Me.ButtonX1.TabStop = False
        Me.ButtonX1.Text = "خروج"
        '
        'LabelX1
        '
        Me.LabelX1.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX1.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX1.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX1.BackgroundStyle.BorderBottomWidth = 1
        Me.LabelX1.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.LabelX1.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.LabelX1.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.LabelX1.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX1.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX1.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX1.BackgroundStyle.BorderLeftWidth = 1
        Me.LabelX1.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX1.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX1.BackgroundStyle.BorderRightWidth = 1
        Me.LabelX1.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX1.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX1.BackgroundStyle.BorderTopWidth = 1
        Me.LabelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX1.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.LabelX1.Location = New System.Drawing.Point(839, 45)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(81, 23)
        Me.LabelX1.TabIndex = 32
        Me.LabelX1.Text = "تاریخ شیفت:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Shift
        '
        Me.Shift.DisplayMember = "Text"
        Me.Shift.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Shift.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Shift.FormattingEnabled = True
        Me.Shift.ItemHeight = 15
        Me.Shift.Location = New System.Drawing.Point(569, 73)
        Me.Shift.Name = "Shift"
        Me.Shift.Size = New System.Drawing.Size(264, 21)
        Me.Shift.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.Shift.TabIndex = 40
        '
        'Okbtn
        '
        Me.Okbtn.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Okbtn.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Okbtn.Location = New System.Drawing.Point(569, 99)
        Me.Okbtn.Name = "Okbtn"
        Me.Okbtn.Size = New System.Drawing.Size(216, 23)
        Me.Okbtn.TabIndex = 41
        Me.Okbtn.Text = "تائید تاریخ و زمان شیفت"
        '
        'RDG
        '
        Me.RDG.AllowUserToAddRows = False
        Me.RDG.AllowUserToDeleteRows = False
        Me.RDG.AllowUserToResizeColumns = False
        Me.RDG.AllowUserToResizeRows = False
        Me.RDG.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RDG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RDG.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Tahoma", 8.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.RDG.DefaultCellStyle = DataGridViewCellStyle3
        Me.RDG.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.RDG.Location = New System.Drawing.Point(569, 128)
        Me.RDG.MultiSelect = False
        Me.RDG.Name = "RDG"
        Me.RDG.ReadOnly = True
        Me.RDG.RowHeadersWidth = 21
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RDG.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.RDG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.RDG.Size = New System.Drawing.Size(359, 187)
        Me.RDG.TabIndex = 42
        Me.RDG.TabStop = False
        Me.RDG.Visible = False
        '
        'Column1
        '
        Me.Column1.HeaderText = "ردیف"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 40
        '
        'Column2
        '
        Me.Column2.HeaderText = "نام و نام خانوادگی"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 130
        '
        'Column3
        '
        Me.Column3.HeaderText = "سمت"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 70
        '
        'Column4
        '
        '
        '
        '
        Me.Column4.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column4.DisplayFormat = "n0"
        Me.Column4.HeaderText = "مبلغ شیفت"
        Me.Column4.Increment = 1.0R
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 90
        '
        'NewKadrDg
        '
        Me.NewKadrDg.AllowUserToAddRows = False
        Me.NewKadrDg.AllowUserToDeleteRows = False
        Me.NewKadrDg.AllowUserToResizeColumns = False
        Me.NewKadrDg.AllowUserToResizeRows = False
        Me.NewKadrDg.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewKadrDg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.NewKadrDg.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Tahoma", 8.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.NewKadrDg.DefaultCellStyle = DataGridViewCellStyle5
        Me.NewKadrDg.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.NewKadrDg.Location = New System.Drawing.Point(569, 321)
        Me.NewKadrDg.MultiSelect = False
        Me.NewKadrDg.Name = "NewKadrDg"
        Me.NewKadrDg.ReadOnly = True
        Me.NewKadrDg.RowHeadersWidth = 21
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewKadrDg.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.NewKadrDg.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.NewKadrDg.Size = New System.Drawing.Size(359, 190)
        Me.NewKadrDg.TabIndex = 43
        Me.NewKadrDg.TabStop = False
        Me.NewKadrDg.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "ردیف"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 40
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "نام و نام خانوادگی"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 130
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "سمت"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 70
        '
        'ButtonX2
        '
        Me.ButtonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX2.Enabled = False
        Me.ButtonX2.Location = New System.Drawing.Point(12, 517)
        Me.ButtonX2.Name = "ButtonX2"
        Me.ButtonX2.Size = New System.Drawing.Size(243, 23)
        Me.ButtonX2.TabIndex = 44
        Me.ButtonX2.TabStop = False
        Me.ButtonX2.Text = "تغییر موارد انتخابی به حساب کادر جدید"
        '
        'LabelX2
        '
        Me.LabelX2.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX2.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX2.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX2.BackgroundStyle.BorderBottomWidth = 1
        Me.LabelX2.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.LabelX2.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.LabelX2.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.LabelX2.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX2.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX2.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX2.BackgroundStyle.BorderLeftWidth = 1
        Me.LabelX2.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX2.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX2.BackgroundStyle.BorderRightWidth = 1
        Me.LabelX2.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX2.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX2.BackgroundStyle.BorderTopWidth = 1
        Me.LabelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX2.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.LabelX2.Location = New System.Drawing.Point(437, 517)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(126, 26)
        Me.LabelX2.TabIndex = 45
        Me.LabelX2.Text = "جمع مبلغ انتخاب شده:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'Sum
        '
        Me.Sum.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.Sum.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Sum.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.Sum.BackgroundStyle.BorderBottomWidth = 1
        Me.Sum.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.Sum.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.Sum.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.Sum.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.Sum.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Sum.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.Sum.BackgroundStyle.BorderLeftWidth = 1
        Me.Sum.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Sum.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.Sum.BackgroundStyle.BorderRightWidth = 1
        Me.Sum.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.Sum.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.Sum.BackgroundStyle.BorderTopWidth = 1
        Me.Sum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Sum.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.Sum.Location = New System.Drawing.Point(261, 517)
        Me.Sum.Name = "Sum"
        Me.Sum.Size = New System.Drawing.Size(170, 26)
        Me.Sum.TabIndex = 46
        Me.Sum.Text = "0"
        Me.Sum.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'ButtonX3
        '
        Me.ButtonX3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX3.Location = New System.Drawing.Point(791, 99)
        Me.ButtonX3.Name = "ButtonX3"
        Me.ButtonX3.Size = New System.Drawing.Size(129, 23)
        Me.ButtonX3.TabIndex = 47
        Me.ButtonX3.Text = "ثبت ساعات حضور"
        '
        'ChangeValKadrForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(932, 552)
        Me.Controls.Add(Me.ButtonX3)
        Me.Controls.Add(Me.Sum)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.ButtonX2)
        Me.Controls.Add(Me.NewKadrDg)
        Me.Controls.Add(Me.RDG)
        Me.Controls.Add(Me.Okbtn)
        Me.Controls.Add(Me.Shift)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.RizDg)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.LabelX1)
        Me.Controls.Add(Me.Label1)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ChangeValKadrForm"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        CType(Me.RizDg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RDG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NewKadrDg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Private WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Friend WithEvents RizDg As DevComponents.DotNetBar.Controls.DataGridViewX
    Private WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Private WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Friend WithEvents Shift As DevComponents.DotNetBar.Controls.ComboBoxEx
    Private WithEvents Okbtn As DevComponents.DotNetBar.ButtonX
    Friend WithEvents RDG As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents NewKadrDg As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents ButtonX2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column9 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column10 As DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn
    Private WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Private WithEvents Sum As DevComponents.DotNetBar.LabelX
    Private WithEvents ButtonX3 As DevComponents.DotNetBar.ButtonX
End Class
