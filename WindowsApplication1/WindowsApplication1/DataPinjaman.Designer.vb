<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataPinjaman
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
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.txtJudulBuku = New System.Windows.Forms.TextBox()
        Me.lblJudulBuku = New System.Windows.Forms.Label()
        Me.txtKdJudul = New System.Windows.Forms.TextBox()
        Me.lblKdJudul = New System.Windows.Forms.Label()
        Me.txtNamaSiswa = New System.Windows.Forms.TextBox()
        Me.lblNamaSiswa = New System.Windows.Forms.Label()
        Me.cmbKdAnggota = New System.Windows.Forms.ComboBox()
        Me.lblKdAnggota = New System.Windows.Forms.Label()
        Me.dtpTglPinjam = New System.Windows.Forms.DateTimePicker()
        Me.lblTglPinjam = New System.Windows.Forms.Label()
        Me.txtNoPinjam = New System.Windows.Forms.TextBox()
        Me.lblNoPinjam = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvDataPinjaman = New System.Windows.Forms.DataGridView()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDataPinjaman, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.lblStatus)
        Me.GroupBox1.Controls.Add(Me.txtJudulBuku)
        Me.GroupBox1.Controls.Add(Me.lblJudulBuku)
        Me.GroupBox1.Controls.Add(Me.txtKdJudul)
        Me.GroupBox1.Controls.Add(Me.lblKdJudul)
        Me.GroupBox1.Controls.Add(Me.txtNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.lblNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.cmbKdAnggota)
        Me.GroupBox1.Controls.Add(Me.lblKdAnggota)
        Me.GroupBox1.Controls.Add(Me.dtpTglPinjam)
        Me.GroupBox1.Controls.Add(Me.lblTglPinjam)
        Me.GroupBox1.Controls.Add(Me.txtNoPinjam)
        Me.GroupBox1.Controls.Add(Me.lblNoPinjam)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 170)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Input Data Peminjaman"
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(520, 127)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(132, 22)
        Me.txtStatus.TabIndex = 13
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(421, 130)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(48, 17)
        Me.lblStatus.TabIndex = 12
        Me.lblStatus.Text = "Status"
        '
        'txtJudulBuku
        '
        Me.txtJudulBuku.Location = New System.Drawing.Point(520, 96)
        Me.txtJudulBuku.Name = "txtJudulBuku"
        Me.txtJudulBuku.Size = New System.Drawing.Size(235, 22)
        Me.txtJudulBuku.TabIndex = 11
        '
        'lblJudulBuku
        '
        Me.lblJudulBuku.AutoSize = True
        Me.lblJudulBuku.Location = New System.Drawing.Point(421, 99)
        Me.lblJudulBuku.Name = "lblJudulBuku"
        Me.lblJudulBuku.Size = New System.Drawing.Size(78, 17)
        Me.lblJudulBuku.TabIndex = 10
        Me.lblJudulBuku.Text = "Judul Buku"
        '
        'txtKdJudul
        '
        Me.txtKdJudul.Location = New System.Drawing.Point(520, 65)
        Me.txtKdJudul.Name = "txtKdJudul"
        Me.txtKdJudul.Size = New System.Drawing.Size(132, 22)
        Me.txtKdJudul.TabIndex = 9
        '
        'lblKdJudul
        '
        Me.lblKdJudul.AutoSize = True
        Me.lblKdJudul.Location = New System.Drawing.Point(421, 68)
        Me.lblKdJudul.Name = "lblKdJudul"
        Me.lblKdJudul.Size = New System.Drawing.Size(63, 17)
        Me.lblKdJudul.TabIndex = 8
        Me.lblKdJudul.Text = "Kd Judul"
        '
        'txtNamaSiswa
        '
        Me.txtNamaSiswa.Location = New System.Drawing.Point(126, 127)
        Me.txtNamaSiswa.Name = "txtNamaSiswa"
        Me.txtNamaSiswa.Size = New System.Drawing.Size(235, 22)
        Me.txtNamaSiswa.TabIndex = 7
        '
        'lblNamaSiswa
        '
        Me.lblNamaSiswa.AutoSize = True
        Me.lblNamaSiswa.Location = New System.Drawing.Point(27, 130)
        Me.lblNamaSiswa.Name = "lblNamaSiswa"
        Me.lblNamaSiswa.Size = New System.Drawing.Size(85, 17)
        Me.lblNamaSiswa.TabIndex = 6
        Me.lblNamaSiswa.Text = "Nama Siswa"
        '
        'cmbKdAnggota
        '
        Me.cmbKdAnggota.Location = New System.Drawing.Point(126, 96)
        Me.cmbKdAnggota.Name = "cmbKdAnggota"
        Me.cmbKdAnggota.Size = New System.Drawing.Size(132, 22)
        Me.cmbKdAnggota.TabIndex = 5
        '
        'lblKdAnggota
        '
        Me.lblKdAnggota.AutoSize = True
        Me.lblKdAnggota.Location = New System.Drawing.Point(27, 99)
        Me.lblKdAnggota.Name = "lblKdAnggota"
        Me.lblKdAnggota.Size = New System.Drawing.Size(82, 17)
        Me.lblKdAnggota.TabIndex = 4
        Me.lblKdAnggota.Text = "Kd Anggota"
        '
        'dtpTglPinjam
        '
        Me.dtpTglPinjam.Location = New System.Drawing.Point(126, 65)
        Me.dtpTglPinjam.Name = "dtpTglPinjam"
        Me.dtpTglPinjam.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglPinjam.TabIndex = 3
        '
        'lblTglPinjam
        '
        Me.lblTglPinjam.AutoSize = True
        Me.lblTglPinjam.Location = New System.Drawing.Point(27, 68)
        Me.lblTglPinjam.Name = "lblTglPinjam"
        Me.lblTglPinjam.Size = New System.Drawing.Size(74, 17)
        Me.lblTglPinjam.TabIndex = 2
        Me.lblTglPinjam.Text = "Tgl Pinjam"
        '
        'txtNoPinjam
        '
        Me.txtNoPinjam.Location = New System.Drawing.Point(126, 34)
        Me.txtNoPinjam.Name = "txtNoPinjam"
        Me.txtNoPinjam.Size = New System.Drawing.Size(132, 22)
        Me.txtNoPinjam.TabIndex = 1
        '
        'lblNoPinjam
        '
        Me.lblNoPinjam.AutoSize = True
        Me.lblNoPinjam.Location = New System.Drawing.Point(27, 37)
        Me.lblNoPinjam.Name = "lblNoPinjam"
        Me.lblNoPinjam.Size = New System.Drawing.Size(72, 17)
        Me.lblNoPinjam.TabIndex = 0
        Me.lblNoPinjam.Text = "No Pinjam"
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
        Me.GroupBox3.Controls.Add(Me.dgvDataPinjaman)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Peminjaman"
        '
        'dgvDataPinjaman
        '
        Me.dgvDataPinjaman.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataPinjaman.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataPinjaman.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataPinjaman.Name = "dgvDataPinjaman"
        Me.dgvDataPinjaman.RowTemplate.Height = 24
        Me.dgvDataPinjaman.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataPinjaman.TabIndex = 0
        '
        'DataPinjaman
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 553)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataPinjaman"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data Peminjaman"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataPinjaman, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtJudulBuku As TextBox
    Friend WithEvents lblJudulBuku As Label
    Friend WithEvents txtKdJudul As TextBox
    Friend WithEvents lblKdJudul As Label
    Friend WithEvents txtNamaSiswa As TextBox
    Friend WithEvents lblNamaSiswa As Label
    Friend WithEvents cmbKdAnggota As ComboBox
    Friend WithEvents lblKdAnggota As Label
    Friend WithEvents dtpTglPinjam As DateTimePicker
    Friend WithEvents lblTglPinjam As Label
    Friend WithEvents txtNoPinjam As TextBox
    Friend WithEvents lblNoPinjam As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dgvDataPinjaman As DataGridView
End Class 