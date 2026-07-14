<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ShowValKadrAlert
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ShowValKadrAlert))
        Me.ValSGr = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewDoubleInputColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column11 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column7 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column17 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.DataGridViewTextBoxColumn14 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column14 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Column15 = New DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn()
        Me.Button1 = New DevComponents.DotNetBar.ButtonX()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.ValSGr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ValSGr
        '
        Me.ValSGr.AllowUserToAddRows = False
        Me.ValSGr.AllowUserToDeleteRows = False
        Me.ValSGr.AllowUserToResizeColumns = False
        Me.ValSGr.AllowUserToResizeRows = False
        Me.ValSGr.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ValSGr.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ValSGr.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn13, Me.DataGridViewDoubleInputColumn5, Me.Column11, Me.Column7, Me.Column17, Me.DataGridViewTextBoxColumn14, Me.Column14, Me.Column15})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkSlateBlue
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.DarkSlateBlue
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ValSGr.DefaultCellStyle = DataGridViewCellStyle1
        Me.ValSGr.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ValSGr.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.ValSGr.Location = New System.Drawing.Point(0, 73)
        Me.ValSGr.Name = "ValSGr"
        Me.ValSGr.RowHeadersWidth = 21
        Me.ValSGr.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.ValSGr.Size = New System.Drawing.Size(1003, 291)
        Me.ValSGr.TabIndex = 67
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.Frozen = True
        Me.DataGridViewTextBoxColumn13.HeaderText = "سمت کادر"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Width = 80
        '
        'DataGridViewDoubleInputColumn5
        '
        Me.DataGridViewDoubleInputColumn5.HeaderText = "نام و نام خانوادگی"
        Me.DataGridViewDoubleInputColumn5.Name = "DataGridViewDoubleInputColumn5"
        Me.DataGridViewDoubleInputColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewDoubleInputColumn5.Width = 150
        '
        'Column11
        '
        '
        '
        '
        Me.Column11.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column11.DisplayFormat = "n0"
        Me.Column11.HeaderText = "ثابت"
        Me.Column11.Increment = 1.0R
        Me.Column11.Name = "Column11"
        Me.Column11.Width = 120
        '
        'Column7
        '
        '
        '
        '
        Me.Column7.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column7.DisplayFormat = "n0"
        Me.Column7.HeaderText = "ویزیت-تزریقات"
        Me.Column7.Increment = 1.0R
        Me.Column7.Name = "Column7"
        Me.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column7.Width = 120
        '
        'Column17
        '
        '
        '
        '
        Me.Column17.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column17.DisplayFormat = "n0"
        Me.Column17.HeaderText = "کار عملی"
        Me.Column17.Increment = 1.0R
        Me.Column17.Name = "Column17"
        Me.Column17.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column17.Width = 120
        '
        'DataGridViewTextBoxColumn14
        '
        '
        '
        '
        Me.DataGridViewTextBoxColumn14.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.DataGridViewTextBoxColumn14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DataGridViewTextBoxColumn14.DisplayFormat = "n0"
        Me.DataGridViewTextBoxColumn14.HeaderText = "کارکرد"
        Me.DataGridViewTextBoxColumn14.Increment = 1.0R
        Me.DataGridViewTextBoxColumn14.MinValue = 0R
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn14.Width = 120
        '
        'Column14
        '
        '
        '
        '
        Me.Column14.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column14.DisplayFormat = "n0"
        Me.Column14.HeaderText = "بیس"
        Me.Column14.Increment = 1.0R
        Me.Column14.Name = "Column14"
        Me.Column14.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column14.Width = 120
        '
        'Column15
        '
        '
        '
        '
        Me.Column15.BackgroundStyle.Class = "DataGridViewNumericBorder"
        Me.Column15.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.Column15.DisplayFormat = "n0"
        Me.Column15.HeaderText = "جمع پرداختی"
        Me.Column15.Increment = 1.0R
        Me.Column15.Name = "Column15"
        Me.Column15.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column15.Width = 120
        '
        'Button1
        '
        Me.Button1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.Button1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.Button1.Location = New System.Drawing.Point(0, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(108, 23)
        Me.Button1.TabIndex = 24
        Me.Button1.Text = "ذخیره"
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Location = New System.Drawing.Point(12, 44)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(75, 23)
        Me.ButtonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ButtonX1.TabIndex = 68
        Me.ButtonX1.Text = "خروج"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1003, 40)
        Me.Label1.TabIndex = 69
        Me.Label1.Text = "کارکرد شیفت به تفکیک کادر"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ShowValKadrAlert
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1003, 364)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.ValSGr)
        Me.DoubleBuffered = True
        Me.EnableGlass = False
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ShowValKadrAlert"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "ShowValKadrAlert"
        CType(Me.ValSGr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ValSGr As DevComponents.DotNetBar.Controls.DataGridViewX
    Private WithEvents Button1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewDoubleInputColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column7 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column17 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column14 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
    Friend WithEvents Column15 As DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn
End Class
