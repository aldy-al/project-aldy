<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataBuku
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
        Me.txtIsbn = New System.Windows.Forms.TextBox()
        Me.lblIsbn = New System.Windows.Forms.Label()
        Me.txtStok = New System.Windows.Forms.TextBox()
        Me.lblStok = New System.Windows.Forms.Label()
        Me.txtThTerbit = New System.Windows.Forms.TextBox()
        Me.lblThTerbit = New System.Windows.Forms.Label()
        Me.txtPengarang = New System.Windows.Forms.TextBox()
        Me.lblPengarang = New System.Windows.Forms.Label()
        Me.txtJudulBuku = New System.Windows.Forms.TextBox()
        Me.lblJudulBuku = New System.Windows.Forms.Label()
        Me.txtKdJudul = New System.Windows.Forms.TextBox()
        Me.lblKdJudul = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvDataBuku = New System.Windows.Forms.DataGridView()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDataBuku, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtIsbn)
        Me.GroupBox1.Controls.Add(Me.lblIsbn)
        Me.GroupBox1.Controls.Add(Me.txtStok)
        Me.GroupBox1.Controls.Add(Me.lblStok)
        Me.GroupBox1.Controls.Add(Me.txtThTerbit)
        Me.GroupBox1.Controls.Add(Me.lblThTerbit)
        Me.GroupBox1.Controls.Add(Me.txtPengarang)
        Me.GroupBox1.Controls.Add(Me.lblPengarang)
        Me.GroupBox1.Controls.Add(Me.txtJudulBuku)
        Me.GroupBox1.Controls.Add(Me.lblJudulBuku)
        Me.GroupBox1.Controls.Add(Me.txtKdJudul)
        Me.GroupBox1.Controls.Add(Me.lblKdJudul)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 170)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Input Data Buku"
        '
        'txtIsbn
        '
        Me.txtIsbn.Location = New System.Drawing.Point(520, 68)
        Me.txtIsbn.Name = "txtIsbn"
        Me.txtIsbn.Size = New System.Drawing.Size(235, 22)
        Me.txtIsbn.TabIndex = 11
        '
        'lblIsbn
        '
        Me.lblIsbn.AutoSize = True
        Me.lblIsbn.Location = New System.Drawing.Point(421, 71)
        Me.lblIsbn.Name = "lblIsbn"
        Me.lblIsbn.Size = New System.Drawing.Size(39, 17)
        Me.lblIsbn.TabIndex = 10
        Me.lblIsbn.Text = "ISBN"
        '
        'txtStok
        '
        Me.txtStok.Location = New System.Drawing.Point(520, 37)
        Me.txtStok.Name = "txtStok"
        Me.txtStok.Size = New System.Drawing.Size(132, 22)
        Me.txtStok.TabIndex = 9
        '
        'lblStok
        '
        Me.lblStok.AutoSize = True
        Me.lblStok.Location = New System.Drawing.Point(421, 40)
        Me.lblStok.Name = "lblStok"
        Me.lblStok.Size = New System.Drawing.Size(36, 17)
        Me.lblStok.TabIndex = 8
        Me.lblStok.Text = "Stok"
        '
        'txtThTerbit
        '
        Me.txtThTerbit.Location = New System.Drawing.Point(126, 127)
        Me.txtThTerbit.Name = "txtThTerbit"
        Me.txtThTerbit.Size = New System.Drawing.Size(132, 22)
        Me.txtThTerbit.TabIndex = 7
        '
        'lblThTerbit
        '
        Me.lblThTerbit.AutoSize = True
        Me.lblThTerbit.Location = New System.Drawing.Point(27, 130)
        Me.lblThTerbit.Name = "lblThTerbit"
        Me.lblThTerbit.Size = New System.Drawing.Size(66, 17)
        Me.lblThTerbit.TabIndex = 6
        Me.lblThTerbit.Text = "Th Terbit"
        '
        'txtPengarang
        '
        Me.txtPengarang.Location = New System.Drawing.Point(126, 96)
        Me.txtPengarang.Name = "txtPengarang"
        Me.txtPengarang.Size = New System.Drawing.Size(235, 22)
        Me.txtPengarang.TabIndex = 5
        '
        'lblPengarang
        '
        Me.lblPengarang.AutoSize = True
        Me.lblPengarang.Location = New System.Drawing.Point(27, 99)
        Me.lblPengarang.Name = "lblPengarang"
        Me.lblPengarang.Size = New System.Drawing.Size(75, 17)
        Me.lblPengarang.TabIndex = 4
        Me.lblPengarang.Text = "Pengarang"
        '
        'txtJudulBuku
        '
        Me.txtJudulBuku.Location = New System.Drawing.Point(126, 65)
        Me.txtJudulBuku.Name = "txtJudulBuku"
        Me.txtJudulBuku.Size = New System.Drawing.Size(235, 22)
        Me.txtJudulBuku.TabIndex = 3
        '
        'lblJudulBuku
        '
        Me.lblJudulBuku.AutoSize = True
        Me.lblJudulBuku.Location = New System.Drawing.Point(27, 68)
        Me.lblJudulBuku.Name = "lblJudulBuku"
        Me.lblJudulBuku.Size = New System.Drawing.Size(77, 17)
        Me.lblJudulBuku.TabIndex = 2
        Me.lblJudulBuku.Text = "Judul Buku"
        '
        'txtKdJudul
        '
        Me.txtKdJudul.Location = New System.Drawing.Point(126, 34)
        Me.txtKdJudul.Name = "txtKdJudul"
        Me.txtKdJudul.Size = New System.Drawing.Size(132, 22)
        Me.txtKdJudul.TabIndex = 1
        '
        'lblKdJudul
        '
        Me.lblKdJudul.AutoSize = True
        Me.lblKdJudul.Location = New System.Drawing.Point(27, 37)
        Me.lblKdJudul.Name = "lblKdJudul"
        Me.lblKdJudul.Size = New System.Drawing.Size(61, 17)
        Me.lblKdJudul.TabIndex = 0
        Me.lblKdJudul.Text = "Kd Judul"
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
        Me.GroupBox3.Controls.Add(Me.dgvDataBuku)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Buku"
        '
        'dgvDataBuku
        '
        Me.dgvDataBuku.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataBuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataBuku.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataBuku.Name = "dgvDataBuku"
        Me.dgvDataBuku.RowTemplate.Height = 24
        Me.dgvDataBuku.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataBuku.TabIndex = 0
        '
        'DataBuku
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 553)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataBuku"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data Buku"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataBuku, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtThTerbit As TextBox
    Friend WithEvents lblThTerbit As Label
    Friend WithEvents txtPengarang As TextBox
    Friend WithEvents lblPengarang As Label
    Friend WithEvents txtJudulBuku As TextBox
    Friend WithEvents lblJudulBuku As Label
    Friend WithEvents txtKdJudul As TextBox
    Friend WithEvents lblKdJudul As Label
    Friend WithEvents txtIsbn As TextBox
    Friend WithEvents lblIsbn As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents lblStok As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dgvDataBuku As DataGridView
End Class 