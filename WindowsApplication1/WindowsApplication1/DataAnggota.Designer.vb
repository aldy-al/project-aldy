<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataAnggota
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
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.lblNoHp = New System.Windows.Forms.Label()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.lblAlamat = New System.Windows.Forms.Label()
        Me.txtKelas = New System.Windows.Forms.TextBox()
        Me.lblKelas = New System.Windows.Forms.Label()
        Me.txtNis = New System.Windows.Forms.TextBox()
        Me.lblNis = New System.Windows.Forms.Label()
        Me.txtNamaSiswa = New System.Windows.Forms.TextBox()
        Me.lblNamaSiswa = New System.Windows.Forms.Label()
        Me.txtKdAnggota = New System.Windows.Forms.TextBox()
        Me.lblKdAnggota = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnImport = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvDataAnggota = New System.Windows.Forms.DataGridView()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDataAnggota, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtEmail)
        Me.GroupBox1.Controls.Add(Me.lblEmail)
        Me.GroupBox1.Controls.Add(Me.txtNoHp)
        Me.GroupBox1.Controls.Add(Me.lblNoHp)
        Me.GroupBox1.Controls.Add(Me.txtAlamat)
        Me.GroupBox1.Controls.Add(Me.lblAlamat)
        Me.GroupBox1.Controls.Add(Me.txtKelas)
        Me.GroupBox1.Controls.Add(Me.lblKelas)
        Me.GroupBox1.Controls.Add(Me.txtNis)
        Me.GroupBox1.Controls.Add(Me.lblNis)
        Me.GroupBox1.Controls.Add(Me.txtNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.lblNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.txtKdAnggota)
        Me.GroupBox1.Controls.Add(Me.lblKdAnggota)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 170)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Input Data Anggota"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(520, 96)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(235, 22)
        Me.txtEmail.TabIndex = 13
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(421, 99)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(42, 17)
        Me.lblEmail.TabIndex = 12
        Me.lblEmail.Text = "Email"
        '
        'txtNoHp
        '
        Me.txtNoHp.Location = New System.Drawing.Point(520, 65)
        Me.txtNoHp.Name = "txtNoHp"
        Me.txtNoHp.Size = New System.Drawing.Size(132, 22)
        Me.txtNoHp.TabIndex = 11
        '
        'lblNoHp
        '
        Me.lblNoHp.AutoSize = True
        Me.lblNoHp.Location = New System.Drawing.Point(421, 68)
        Me.lblNoHp.Name = "lblNoHp"
        Me.lblNoHp.Size = New System.Drawing.Size(49, 17)
        Me.lblNoHp.TabIndex = 10
        Me.lblNoHp.Text = "No Hp"
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(520, 34)
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(235, 22)
        Me.txtAlamat.TabIndex = 9
        '
        'lblAlamat
        '
        Me.lblAlamat.AutoSize = True
        Me.lblAlamat.Location = New System.Drawing.Point(421, 37)
        Me.lblAlamat.Name = "lblAlamat"
        Me.lblAlamat.Size = New System.Drawing.Size(51, 17)
        Me.lblAlamat.TabIndex = 8
        Me.lblAlamat.Text = "Alamat"
        '
        'txtKelas
        '
        Me.txtKelas.Location = New System.Drawing.Point(126, 127)
        Me.txtKelas.Name = "txtKelas"
        Me.txtKelas.Size = New System.Drawing.Size(132, 22)
        Me.txtKelas.TabIndex = 7
        '
        'lblKelas
        '
        Me.lblKelas.AutoSize = True
        Me.lblKelas.Location = New System.Drawing.Point(27, 130)
        Me.lblKelas.Name = "lblKelas"
        Me.lblKelas.Size = New System.Drawing.Size(42, 17)
        Me.lblKelas.TabIndex = 6
        Me.lblKelas.Text = "Kelas"
        '
        'txtNis
        '
        Me.txtNis.Location = New System.Drawing.Point(126, 96)
        Me.txtNis.Name = "txtNis"
        Me.txtNis.Size = New System.Drawing.Size(132, 22)
        Me.txtNis.TabIndex = 5
        '
        'lblNis
        '
        Me.lblNis.AutoSize = True
        Me.lblNis.Location = New System.Drawing.Point(27, 99)
        Me.lblNis.Name = "lblNis"
        Me.lblNis.Size = New System.Drawing.Size(30, 17)
        Me.lblNis.TabIndex = 4
        Me.lblNis.Text = "NIS"
        '
        'txtNamaSiswa
        '
        Me.txtNamaSiswa.Location = New System.Drawing.Point(126, 65)
        Me.txtNamaSiswa.Name = "txtNamaSiswa"
        Me.txtNamaSiswa.Size = New System.Drawing.Size(235, 22)
        Me.txtNamaSiswa.TabIndex = 3
        '
        'lblNamaSiswa
        '
        Me.lblNamaSiswa.AutoSize = True
        Me.lblNamaSiswa.Location = New System.Drawing.Point(27, 68)
        Me.lblNamaSiswa.Name = "lblNamaSiswa"
        Me.lblNamaSiswa.Size = New System.Drawing.Size(85, 17)
        Me.lblNamaSiswa.TabIndex = 2
        Me.lblNamaSiswa.Text = "Nama Siswa"
        '
        'txtKdAnggota
        '
        Me.txtKdAnggota.Location = New System.Drawing.Point(126, 34)
        Me.txtKdAnggota.Name = "txtKdAnggota"
        Me.txtKdAnggota.Size = New System.Drawing.Size(132, 22)
        Me.txtKdAnggota.TabIndex = 1
        '
        'lblKdAnggota
        '
        Me.lblKdAnggota.AutoSize = True
        Me.lblKdAnggota.Location = New System.Drawing.Point(27, 37)
        Me.lblKdAnggota.Name = "lblKdAnggota"
        Me.lblKdAnggota.Size = New System.Drawing.Size(80, 17)
        Me.lblKdAnggota.TabIndex = 0
        Me.lblKdAnggota.Text = "Kd Anggota"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.btnImport)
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
        'btnImport
        '
        Me.btnImport.Location = New System.Drawing.Point(601, 21)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(120, 35)
        Me.btnImport.TabIndex = 5
        Me.btnImport.Text = "IMPORT FILE"
        Me.btnImport.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(479, 21)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(100, 35)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(373, 21)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(100, 35)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(267, 21)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 35)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "DELETE"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(161, 21)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 35)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "EDIT"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(55, 21)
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
        Me.GroupBox3.Controls.Add(Me.dgvDataAnggota)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Anggota"
        '
        'dgvDataAnggota
        '
        Me.dgvDataAnggota.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataAnggota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataAnggota.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataAnggota.Name = "dgvDataAnggota"
        Me.dgvDataAnggota.RowTemplate.Height = 24
        Me.dgvDataAnggota.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataAnggota.TabIndex = 0
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'DataAnggota
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 553)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataAnggota"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data Anggota"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataAnggota, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents lblNoHp As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents txtKelas As TextBox
    Friend WithEvents lblKelas As Label
    Friend WithEvents txtNis As TextBox
    Friend WithEvents lblNis As Label
    Friend WithEvents txtNamaSiswa As TextBox
    Friend WithEvents lblNamaSiswa As Label
    Friend WithEvents txtKdAnggota As TextBox
    Friend WithEvents lblKdAnggota As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnImport As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dgvDataAnggota As DataGridView
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
End Class 