<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TokenForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TokenForm))
        Me.TokenDataGridView = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.NationalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameFamily = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Gender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Bimeh = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateExpire = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IsBaby = New DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn()
        Me.SelectB = New DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.ButtonX2 = New DevComponents.DotNetBar.ButtonX()
        Me.DoubleInput1 = New DevComponents.Editors.DoubleInput()
        CType(Me.TokenDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DoubleInput1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TokenDataGridView
        '
        Me.TokenDataGridView.AllowUserToAddRows = False
        Me.TokenDataGridView.AllowUserToDeleteRows = False
        Me.TokenDataGridView.AllowUserToResizeColumns = False
        Me.TokenDataGridView.AllowUserToResizeRows = False
        Me.TokenDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TokenDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TokenDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NationalCode, Me.NameFamily, Me.Gender, Me.Bimeh, Me.DateExpire, Me.IsBaby, Me.SelectB})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TokenDataGridView.DefaultCellStyle = DataGridViewCellStyle1
        Me.TokenDataGridView.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TokenDataGridView.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.TokenDataGridView.Location = New System.Drawing.Point(0, 41)
        Me.TokenDataGridView.MultiSelect = False
        Me.TokenDataGridView.Name = "TokenDataGridView"
        Me.TokenDataGridView.ReadOnly = True
        Me.TokenDataGridView.RowHeadersWidth = 20
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TokenDataGridView.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.TokenDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.TokenDataGridView.Size = New System.Drawing.Size(974, 409)
        Me.TokenDataGridView.TabIndex = 31
        Me.TokenDataGridView.TabStop = False
        '
        'NationalCode
        '
        Me.NationalCode.HeaderText = "کدملی"
        Me.NationalCode.Name = "NationalCode"
        Me.NationalCode.ReadOnly = True
        Me.NationalCode.Width = 120
        '
        'NameFamily
        '
        Me.NameFamily.HeaderText = "نام و نام خانوادگی"
        Me.NameFamily.Name = "NameFamily"
        Me.NameFamily.ReadOnly = True
        Me.NameFamily.Width = 200
        '
        'Gender
        '
        Me.Gender.HeaderText = "جنسیت"
        Me.Gender.Name = "Gender"
        Me.Gender.ReadOnly = True
        '
        'Bimeh
        '
        Me.Bimeh.HeaderText = "بیمه"
        Me.Bimeh.Name = "Bimeh"
        Me.Bimeh.ReadOnly = True
        Me.Bimeh.Width = 200
        '
        'DateExpire
        '
        Me.DateExpire.HeaderText = "تاریخ انقضا"
        Me.DateExpire.Name = "DateExpire"
        Me.DateExpire.ReadOnly = True
        '
        'IsBaby
        '
        Me.IsBaby.Checked = True
        Me.IsBaby.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.IsBaby.CheckValue = "N"
        Me.IsBaby.HeaderText = "کودک؟"
        Me.IsBaby.Name = "IsBaby"
        Me.IsBaby.ReadOnly = True
        '
        'SelectB
        '
        Me.SelectB.HeaderText = "انتخاب"
        Me.SelectB.Name = "SelectB"
        Me.SelectB.ReadOnly = True
        Me.SelectB.Text = Nothing
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX1.Location = New System.Drawing.Point(624, 11)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(108, 23)
        Me.ButtonX1.TabIndex = 33
        Me.ButtonX1.TabStop = False
        Me.ButtonX1.Text = "جستجو"
        '
        'ButtonX2
        '
        Me.ButtonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.ButtonX2.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonX2.Location = New System.Drawing.Point(13, 11)
        Me.ButtonX2.Name = "ButtonX2"
        Me.ButtonX2.Size = New System.Drawing.Size(108, 23)
        Me.ButtonX2.TabIndex = 34
        Me.ButtonX2.TabStop = False
        Me.ButtonX2.Text = "بازگشت"
        '
        'DoubleInput1
        '
        '
        '
        '
        Me.DoubleInput1.BackgroundStyle.Class = "DateTimeInputBackground"
        Me.DoubleInput1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.DoubleInput1.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2
        Me.DoubleInput1.DisplayFormat = "0.############"
        Me.DoubleInput1.Increment = 1.0R
        Me.DoubleInput1.Location = New System.Drawing.Point(738, 14)
        Me.DoubleInput1.Name = "DoubleInput1"
        Me.DoubleInput1.Size = New System.Drawing.Size(224, 20)
        Me.DoubleInput1.TabIndex = 35
        '
        'TokenForm
        '
        Me.AcceptButton = Me.ButtonX1
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.MapIdeaHub.My.Resources.Resources.abc
        Me.CancelButton = Me.ButtonX2
        Me.ClientSize = New System.Drawing.Size(974, 450)
        Me.Controls.Add(Me.DoubleInput1)
        Me.Controls.Add(Me.ButtonX2)
        Me.Controls.Add(Me.ButtonX1)
        Me.Controls.Add(Me.TokenDataGridView)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "TokenForm"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "استعلام بیمار"
        Me.TopMost = True
        CType(Me.TokenDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DoubleInput1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TokenDataGridView As DevComponents.DotNetBar.Controls.DataGridViewX
    Private WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Private WithEvents ButtonX2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents DoubleInput1 As DevComponents.Editors.DoubleInput
    Friend WithEvents NationalCode As DataGridViewTextBoxColumn
    Friend WithEvents NameFamily As DataGridViewTextBoxColumn
    Friend WithEvents Gender As DataGridViewTextBoxColumn
    Friend WithEvents Bimeh As DataGridViewTextBoxColumn
    Friend WithEvents DateExpire As DataGridViewTextBoxColumn
    Friend WithEvents IsBaby As DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn
    Friend WithEvents SelectB As DevComponents.DotNetBar.Controls.DataGridViewButtonXColumn
End Class
