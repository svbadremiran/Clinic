<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserEdit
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserEdit))
        Me.user = New System.Windows.Forms.TextBox()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.LabelX1 = New DevComponents.DotNetBar.LabelX()
        Me.LabelX3 = New DevComponents.DotNetBar.LabelX()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.Button1 = New DevComponents.DotNetBar.ButtonX()
        Me.DorosDataGridView = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.LabelX4 = New DevComponents.DotNetBar.LabelX()
        Me.ButtonX2 = New DevComponents.DotNetBar.ButtonX()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.dastrasi = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.ComboItem3 = New DevComponents.Editors.ComboItem()
        Me.ComboItem2 = New DevComponents.Editors.ComboItem()
        Me.ComboItem1 = New DevComponents.Editors.ComboItem()
        Me.LabelX2 = New DevComponents.DotNetBar.LabelX()
        Me.pass = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.DorosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'user
        '
        Me.user.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.user.Location = New System.Drawing.Point(12, 54)
        Me.user.Name = "user"
        Me.user.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.user.Size = New System.Drawing.Size(247, 20)
        Me.user.TabIndex = 2
        '
        'T4
        '
        Me.T4.BackColor = System.Drawing.Color.Yellow
        Me.T4.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.T4.Location = New System.Drawing.Point(354, 83)
        Me.T4.Name = "T4"
        Me.T4.ReadOnly = True
        Me.T4.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.T4.Size = New System.Drawing.Size(172, 20)
        Me.T4.TabIndex = 3
        Me.T4.TabStop = False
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
        Me.LabelX1.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.LabelX1.Location = New System.Drawing.Point(265, 54)
        Me.LabelX1.Name = "LabelX1"
        Me.LabelX1.Size = New System.Drawing.Size(83, 23)
        Me.LabelX1.TabIndex = 0
        Me.LabelX1.Text = "نام کاربری:"
        Me.LabelX1.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'LabelX3
        '
        Me.LabelX3.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.LabelX3.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX3.BackgroundStyle.BorderBottomColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX3.BackgroundStyle.BorderBottomWidth = 1
        Me.LabelX3.BackgroundStyle.BorderColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2
        Me.LabelX3.BackgroundStyle.BorderColorLight2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground
        Me.LabelX3.BackgroundStyle.BorderColorLightSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionText
        Me.LabelX3.BackgroundStyle.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX3.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX3.BackgroundStyle.BorderLeftColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX3.BackgroundStyle.BorderLeftWidth = 1
        Me.LabelX3.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX3.BackgroundStyle.BorderRightColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX3.BackgroundStyle.BorderRightWidth = 1
        Me.LabelX3.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid
        Me.LabelX3.BackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarCaptionBackground2
        Me.LabelX3.BackgroundStyle.BorderTopWidth = 1
        Me.LabelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.LabelX3.BackgroundStyle.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center
        Me.LabelX3.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.LabelX3.Location = New System.Drawing.Point(532, 115)
        Me.LabelX3.Name = "LabelX3"
        Me.LabelX3.Size = New System.Drawing.Size(83, 23)
        Me.LabelX3.TabIndex = 0
        Me.LabelX3.Text = "جستجو:"
        Me.LabelX3.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.ButtonX1.Location = New System.Drawing.Point(12, 115)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(108, 23)
        Me.ButtonX1.TabIndex = 5
        Me.ButtonX1.TabStop = False
        Me.ButtonX1.Text = "خروج"
        '
        'Button1
        '
        Me.Button1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Button1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.Button1.Location = New System.Drawing.Point(240, 115)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(108, 23)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "ذخیره"
        '
        'DorosDataGridView
        '
        Me.DorosDataGridView.AllowUserToAddRows = False
        Me.DorosDataGridView.AllowUserToDeleteRows = False
        Me.DorosDataGridView.AllowUserToOrderColumns = True
        Me.DorosDataGridView.AllowUserToResizeColumns = False
        Me.DorosDataGridView.AllowUserToResizeRows = False
        Me.DorosDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DorosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DorosDataGridView.DefaultCellStyle = DataGridViewCellStyle1
        Me.DorosDataGridView.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.DorosDataGridView.Location = New System.Drawing.Point(12, 144)
        Me.DorosDataGridView.MultiSelect = False
        Me.DorosDataGridView.Name = "DorosDataGridView"
        Me.DorosDataGridView.ReadOnly = True
        Me.DorosDataGridView.RowHeadersWidth = 25
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DorosDataGridView.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.DorosDataGridView.Size = New System.Drawing.Size(603, 277)
        Me.DorosDataGridView.TabIndex = 0
        Me.DorosDataGridView.TabStop = False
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
        Me.LabelX4.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.LabelX4.Location = New System.Drawing.Point(532, 83)
        Me.LabelX4.Name = "LabelX4"
        Me.LabelX4.Size = New System.Drawing.Size(83, 26)
        Me.LabelX4.TabIndex = 0
        Me.LabelX4.Text = "کد کاربر:"
        Me.LabelX4.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'ButtonX2
        '
        Me.ButtonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX2.Enabled = False
        Me.ButtonX2.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.ButtonX2.Location = New System.Drawing.Point(126, 115)
        Me.ButtonX2.Name = "ButtonX2"
        Me.ButtonX2.Size = New System.Drawing.Size(108, 23)
        Me.ButtonX2.TabIndex = 17
        Me.ButtonX2.TabStop = False
        Me.ButtonX2.Text = "حذف کاربر"
        '
        'T5
        '
        Me.T5.BackColor = System.Drawing.Color.White
        Me.T5.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.T5.Location = New System.Drawing.Point(354, 115)
        Me.T5.Name = "T5"
        Me.T5.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.T5.Size = New System.Drawing.Size(172, 20)
        Me.T5.TabIndex = 6
        Me.T5.TabStop = False
        '
        'dastrasi
        '
        Me.dastrasi.DisplayMember = "Text"
        Me.dastrasi.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.dastrasi.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.dastrasi.FormattingEnabled = True
        Me.dastrasi.ItemHeight = 14
        Me.dastrasi.Items.AddRange(New Object() {Me.ComboItem3, Me.ComboItem2, Me.ComboItem1})
        Me.dastrasi.Location = New System.Drawing.Point(354, 54)
        Me.dastrasi.Name = "dastrasi"
        Me.dastrasi.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.dastrasi.Size = New System.Drawing.Size(260, 20)
        Me.dastrasi.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.dastrasi.TabIndex = 1
        Me.dastrasi.Text = "سطح دسترسی کاربر را انتخاب کنید..."
        '
        'ComboItem3
        '
        Me.ComboItem3.Text = "مدیر سیستم"
        '
        'ComboItem2
        '
        Me.ComboItem2.Text = "دسترسی کامل"
        '
        'ComboItem1
        '
        Me.ComboItem1.Text = "دسترسی محدود"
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
        Me.LabelX2.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.LabelX2.Location = New System.Drawing.Point(265, 83)
        Me.LabelX2.Name = "LabelX2"
        Me.LabelX2.Size = New System.Drawing.Size(83, 26)
        Me.LabelX2.TabIndex = 19
        Me.LabelX2.Text = "گذرواژه:"
        Me.LabelX2.TextAlignment = System.Drawing.StringAlignment.Center
        '
        'pass
        '
        Me.pass.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.pass.Location = New System.Drawing.Point(12, 83)
        Me.pass.Name = "pass"
        Me.pass.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.pass.Size = New System.Drawing.Size(247, 20)
        Me.pass.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(627, 40)
        Me.Label1.TabIndex = 63
        Me.Label1.Text = "ثبت و ویرایش اعضا"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'UserEdit
        '
        Me.AcceptButton = Me.Button1
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(194, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(627, 436)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pass)
        Me.Controls.Add(Me.LabelX2)
        Me.Controls.Add(Me.dastrasi)
        Me.Controls.Add(Me.T5)
        Me.Controls.Add(Me.ButtonX2)
        Me.Controls.Add(Me.LabelX4)
        Me.Controls.Add(Me.DorosDataGridView)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.LabelX3)
        Me.Controls.Add(Me.LabelX1)
        Me.Controls.Add(Me.T4)
        Me.Controls.Add(Me.user)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "UserEdit"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "دروس"
        CType(Me.DorosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents user As System.Windows.Forms.TextBox
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents DorosDataGridView As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents pass As System.Windows.Forms.TextBox
    Private WithEvents LabelX1 As DevComponents.DotNetBar.LabelX
    Private WithEvents LabelX3 As DevComponents.DotNetBar.LabelX
    Private WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Private WithEvents Button1 As DevComponents.DotNetBar.ButtonX
    Private WithEvents LabelX4 As DevComponents.DotNetBar.LabelX
    Private WithEvents ButtonX2 As DevComponents.DotNetBar.ButtonX
    Private WithEvents dastrasi As DevComponents.DotNetBar.Controls.ComboBoxEx
    Private WithEvents LabelX2 As DevComponents.DotNetBar.LabelX
    Friend WithEvents ComboItem1 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem2 As DevComponents.Editors.ComboItem
    Friend WithEvents ComboItem3 As DevComponents.Editors.ComboItem
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
