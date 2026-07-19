<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Laporan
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnLapDataPengembalian = New System.Windows.Forms.Button()
        Me.btnLapDataPinjaman = New System.Windows.Forms.Button()
        Me.btnLapDataAnggota = New System.Windows.Forms.Button()
        Me.btnLapDataBuku = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.Controls.Add(Me.btnLapDataPengembalian)
        Me.Panel1.Controls.Add(Me.btnLapDataPinjaman)
        Me.Panel1.Controls.Add(Me.btnLapDataAnggota)
        Me.Panel1.Controls.Add(Me.btnLapDataBuku)
        Me.Panel1.Location = New System.Drawing.Point(12, 92)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(776, 55)
        Me.Panel1.TabIndex = 0
        '
        'btnLapDataPengembalian
        '
        Me.btnLapDataPengembalian.Location = New System.Drawing.Point(546, 3)
        Me.btnLapDataPengembalian.Name = "btnLapDataPengembalian"
        Me.btnLapDataPengembalian.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataPengembalian.TabIndex = 3
        Me.btnLapDataPengembalian.Text = "LAPORAN DATA PENGEMBALIAN"
        Me.btnLapDataPengembalian.UseVisualStyleBackColor = True
        '
        'btnLapDataPinjaman
        '
        Me.btnLapDataPinjaman.Location = New System.Drawing.Point(365, 3)
        Me.btnLapDataPinjaman.Name = "btnLapDataPinjaman"
        Me.btnLapDataPinjaman.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataPinjaman.TabIndex = 2
        Me.btnLapDataPinjaman.Text = "LAPORAN DATA PEMINJAMAN"
        Me.btnLapDataPinjaman.UseVisualStyleBackColor = True
        '
        'btnLapDataAnggota
        '
        Me.btnLapDataAnggota.Location = New System.Drawing.Point(184, 3)
        Me.btnLapDataAnggota.Name = "btnLapDataAnggota"
        Me.btnLapDataAnggota.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataAnggota.TabIndex = 1
        Me.btnLapDataAnggota.Text = "LAPORAN DATA ANGGOTA"
        Me.btnLapDataAnggota.UseVisualStyleBackColor = True
        '
        'btnLapDataBuku
        '
        Me.btnLapDataBuku.Location = New System.Drawing.Point(3, 3)
        Me.btnLapDataBuku.Name = "btnLapDataBuku"
        Me.btnLapDataBuku.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataBuku.TabIndex = 0
        Me.btnLapDataBuku.Text = "LAPORAN DATA BUKU"
        Me.btnLapDataBuku.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.dgvLaporan)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 153)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 388)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Hasil Laporan"
        '
        'dgvLaporan
        '
        Me.dgvLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporan.Location = New System.Drawing.Point(6, 21)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.RowTemplate.Height = 24
        Me.dgvLaporan.Size = New System.Drawing.Size(764, 361)
        Me.dgvLaporan.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.lblTitle.Size = New System.Drawing.Size(800, 89)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "HALAMAN LAPORAN" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "APLIKASI PERPUSTAKAAN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Laporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 553)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "Laporan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Laporan"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLapDataPengembalian As Button
    Friend WithEvents btnLapDataPinjaman As Button
    Friend WithEvents btnLapDataAnggota As Button
    Friend WithEvents btnLapDataBuku As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvLaporan As DataGridView
    Friend WithEvents lblTitle As Label
End Class 