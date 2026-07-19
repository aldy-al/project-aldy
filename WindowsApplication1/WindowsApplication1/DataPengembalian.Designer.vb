<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataPengembalian
    Inherits System.Windows.Forms.Form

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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtDenda = New System.Windows.Forms.TextBox()
        Me.lblDenda = New System.Windows.Forms.Label()
        Me.txtLambat = New System.Windows.Forms.TextBox()
        Me.lblLambat = New System.Windows.Forms.Label()
        Me.txtLama = New System.Windows.Forms.TextBox()
        Me.lblLama = New System.Windows.Forms.Label()
        Me.dtpTglKembali = New System.Windows.Forms.DateTimePicker()
        Me.lblTglKembali = New System.Windows.Forms.Label()
        Me.dtpTglPinjam = New System.Windows.Forms.DateTimePicker()
        Me.lblTglPinjam = New System.Windows.Forms.Label()
        Me.txtNoPinjam = New System.Windows.Forms.TextBox()
        Me.lblNoPinjam = New System.Windows.Forms.Label()
        Me.txtNoKembali = New System.Windows.Forms.TextBox()
        Me.lblNoKembali = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvDataPengembalian = New System.Windows.Forms.DataGridView()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDataPengembalian, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtDenda)
        Me.GroupBox1.Controls.Add(Me.lblDenda)
        Me.GroupBox1.Controls.Add(Me.txtLambat)
        Me.GroupBox1.Controls.Add(Me.lblLambat)
        Me.GroupBox1.Controls.Add(Me.txtLama)
        Me.GroupBox1.Controls.Add(Me.lblLama)
        Me.GroupBox1.Controls.Add(Me.dtpTglKembali)
        Me.GroupBox1.Controls.Add(Me.lblTglKembali)
        Me.GroupBox1.Controls.Add(Me.dtpTglPinjam)
        Me.GroupBox1.Controls.Add(Me.lblTglPinjam)
        Me.GroupBox1.Controls.Add(Me.txtNoPinjam)
        Me.GroupBox1.Controls.Add(Me.lblNoPinjam)
        Me.GroupBox1.Controls.Add(Me.txtNoKembali)
        Me.GroupBox1.Controls.Add(Me.lblNoKembali)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 170)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Input Data Pengembalian"
        '
        'txtDenda
        '
        Me.txtDenda.Location = New System.Drawing.Point(520, 96)
        Me.txtDenda.Name = "txtDenda"
        Me.txtDenda.Size = New System.Drawing.Size(132, 22)
        Me.txtDenda.TabIndex = 13
        '
        'lblDenda
        '
        Me.lblDenda.AutoSize = True
        Me.lblDenda.Location = New System.Drawing.Point(421, 99)
        Me.lblDenda.Name = "lblDenda"
        Me.lblDenda.Size = New System.Drawing.Size(50, 17)
        Me.lblDenda.TabIndex = 12
        Me.lblDenda.Text = "Denda"
        '
        'txtLambat
        '
        Me.txtLambat.Location = New System.Drawing.Point(520, 65)
        Me.txtLambat.Name = "txtLambat"
        Me.txtLambat.Size = New System.Drawing.Size(132, 22)
        Me.txtLambat.TabIndex = 11
        '
        'lblLambat
        '
        Me.lblLambat.AutoSize = True
        Me.lblLambat.Location = New System.Drawing.Point(421, 68)
        Me.lblLambat.Name = "lblLambat"
        Me.lblLambat.Size = New System.Drawing.Size(56, 17)
        Me.lblLambat.TabIndex = 10
        Me.lblLambat.Text = "Lambat"
        '
        'txtLama
        '
        Me.txtLama.Location = New System.Drawing.Point(520, 34)
        Me.txtLama.Name = "txtLama"
        Me.txtLama.Size = New System.Drawing.Size(132, 22)
        Me.txtLama.TabIndex = 9
        '
        'lblLama
        '
        Me.lblLama.AutoSize = True
        Me.lblLama.Location = New System.Drawing.Point(421, 37)
        Me.lblLama.Name = "lblLama"
        Me.lblLama.Size = New System.Drawing.Size(43, 17)
        Me.lblLama.TabIndex = 8
        Me.lblLama.Text = "Lama"
        '
        'dtpTglKembali
        '
        Me.dtpTglKembali.Location = New System.Drawing.Point(126, 127)
        Me.dtpTglKembali.Name = "dtpTglKembali"
        Me.dtpTglKembali.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglKembali.TabIndex = 7
        '
        'lblTglKembali
        '
        Me.lblTglKembali.AutoSize = True
        Me.lblTglKembali.Location = New System.Drawing.Point(27, 130)
        Me.lblTglKembali.Name = "lblTglKembali"
        Me.lblTglKembali.Size = New System.Drawing.Size(80, 17)
        Me.lblTglKembali.TabIndex = 6
        Me.lblTglKembali.Text = "Tgl Kembali"
        '
        'dtpTglPinjam
        '
        Me.dtpTglPinjam.Location = New System.Drawing.Point(126, 96)
        Me.dtpTglPinjam.Name = "dtpTglPinjam"
        Me.dtpTglPinjam.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglPinjam.TabIndex = 5
        '
        'lblTglPinjam
        '
        Me.lblTglPinjam.AutoSize = True
        Me.lblTglPinjam.Location = New System.Drawing.Point(27, 99)
        Me.lblTglPinjam.Name = "lblTglPinjam"
        Me.lblTglPinjam.Size = New System.Drawing.Size(72, 17)
        Me.lblTglPinjam.TabIndex = 4
        Me.lblTglPinjam.Text = "Tgl Pinjam"
        '
        'txtNoPinjam
        '
        Me.txtNoPinjam.Location = New System.Drawing.Point(126, 65)
        Me.txtNoPinjam.Name = "txtNoPinjam"
        Me.txtNoPinjam.Size = New System.Drawing.Size(132, 22)
        Me.txtNoPinjam.TabIndex = 3
        '
        'lblNoPinjam
        '
        Me.lblNoPinjam.AutoSize = True
        Me.lblNoPinjam.Location = New System.Drawing.Point(27, 68)
        Me.lblNoPinjam.Name = "lblNoPinjam"
        Me.lblNoPinjam.Size = New System.Drawing.Size(70, 17)
        Me.lblNoPinjam.TabIndex = 2
        Me.lblNoPinjam.Text = "No Pinjam"
        '
        'txtNoKembali
        '
        Me.txtNoKembali.Location = New System.Drawing.Point(126, 34)
        Me.txtNoKembali.Name = "txtNoKembali"
        Me.txtNoKembali.Size = New System.Drawing.Size(132, 22)
        Me.txtNoKembali.TabIndex = 1
        '
        'lblNoKembali
        '
        Me.lblNoKembali.AutoSize = True
        Me.lblNoKembali.Location = New System.Drawing.Point(27, 37)
        Me.lblNoKembali.Name = "lblNoKembali"
        Me.lblNoKembali.Size = New System.Drawing.Size(78, 17)
        Me.lblNoKembali.TabIndex = 0
        Me.lblNoKembali.Text = "No Kembali"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.btnExit)
        Me.GroupBox2.Controls.Add(Me.btnAdd)
        Me.GroupBox2.Controls.Add(Me.btnDelete)
        Me.GroupBox2.Controls.Add(Me.btnEdit)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 188)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(776, 68)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Tombol Aksi"
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(459, 21)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(100, 35)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(353, 21)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(100, 35)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(247, 21)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 35)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "DELETE"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(141, 21)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 35)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "EDIT"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(35, 21)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 35)
        Me.btnSave.TabIndex = 0
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.dgvDataPengembalian)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Pengembalian"
        '
        'dgvDataPengembalian
        '
        Me.dgvDataPengembalian.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataPengembalian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataPengembalian.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataPengembalian.Name = "dgvDataPengembalian"
        Me.dgvDataPengembalian.RowTemplate.Height = 24
        Me.dgvDataPengembalian.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataPengembalian.TabIndex = 0
        '
        'DataPengembalian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 553)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataPengembalian"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data Pengembalian"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataPengembalian, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDenda As TextBox
    Friend WithEvents lblDenda As Label
    Friend WithEvents txtLambat As TextBox
    Friend WithEvents lblLambat As Label
    Friend WithEvents txtLama As TextBox
    Friend WithEvents lblLama As Label
    Friend WithEvents dtpTglKembali As DateTimePicker
    Friend WithEvents lblTglKembali As Label
    Friend WithEvents dtpTglPinjam As DateTimePicker
    Friend WithEvents lblTglPinjam As Label
    Friend WithEvents txtNoPinjam As TextBox
    Friend WithEvents lblNoPinjam As Label
    Friend WithEvents txtNoKembali As TextBox
    Friend WithEvents lblNoKembali As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dgvDataPengembalian As DataGridView
End Class 