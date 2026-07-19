Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class LaporanPage
    Inherits UserControl

    ' --- Deklarasi Kontrol ---
    Private Panel1 As Panel
    Private btnLapDataPengembalian As Button
    Private btnLapDataPinjaman As Button
    Private btnLapDataAnggota As Button
    Private btnLapDataBuku As Button
    Private GroupBox1 As GroupBox
    Private dgvLaporan As DataGridView
    Private lblTitle As Label

    Public Sub New()
        InitializeComponent()
        AddHandler btnLapDataBuku.Click, AddressOf btnLapDataBuku_Click
        AddHandler btnLapDataAnggota.Click, AddressOf btnLapDataAnggota_Click
        AddHandler btnLapDataPinjaman.Click, AddressOf btnLapDataPinjaman_Click
        AddHandler btnLapDataPengembalian.Click, AddressOf btnLapDataPengembalian_Click
    End Sub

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
        'Panel1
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
        'btnLapDataPengembalian
        Me.btnLapDataPengembalian.Location = New System.Drawing.Point(546, 3)
        Me.btnLapDataPengembalian.Name = "btnLapDataPengembalian"
        Me.btnLapDataPengembalian.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataPengembalian.TabIndex = 3
        Me.btnLapDataPengembalian.Text = "LAPORAN DATA PENGEMBALIAN"
        Me.btnLapDataPengembalian.UseVisualStyleBackColor = True
        'btnLapDataPinjaman
        Me.btnLapDataPinjaman.Location = New System.Drawing.Point(365, 3)
        Me.btnLapDataPinjaman.Name = "btnLapDataPinjaman"
        Me.btnLapDataPinjaman.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataPinjaman.TabIndex = 2
        Me.btnLapDataPinjaman.Text = "LAPORAN DATA PEMINJAMAN"
        Me.btnLapDataPinjaman.UseVisualStyleBackColor = True
        'btnLapDataAnggota
        Me.btnLapDataAnggota.Location = New System.Drawing.Point(184, 3)
        Me.btnLapDataAnggota.Name = "btnLapDataAnggota"
        Me.btnLapDataAnggota.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataAnggota.TabIndex = 1
        Me.btnLapDataAnggota.Text = "LAPORAN DATA ANGGOTA"
        Me.btnLapDataAnggota.UseVisualStyleBackColor = True
        'btnLapDataBuku
        Me.btnLapDataBuku.Location = New System.Drawing.Point(3, 3)
        Me.btnLapDataBuku.Name = "btnLapDataBuku"
        Me.btnLapDataBuku.Size = New System.Drawing.Size(175, 45)
        Me.btnLapDataBuku.TabIndex = 0
        Me.btnLapDataBuku.Text = "LAPORAN DATA BUKU"
        Me.btnLapDataBuku.UseVisualStyleBackColor = True
        'GroupBox1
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
        'dgvLaporan
        Me.dgvLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporan.Location = New System.Drawing.Point(6, 21)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.RowTemplate.Height = 24
        Me.dgvLaporan.Size = New System.Drawing.Size(764, 361)
        Me.dgvLaporan.TabIndex = 0
        'lblTitle
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.lblTitle.Size = New System.Drawing.Size(800, 89)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "HALAMAN LAPORAN" & vbCrLf & "APLIKASI PERPUSTAKAAN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        'UserControl Layout
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblTitle)
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub btnLapDataBuku_Click(sender As Object, e As EventArgs)
        DA = New MySqlDataAdapter("SELECT * FROM Buku", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Buku")
        dgvLaporan.DataSource = DS.Tables("Buku")
    End Sub

    Private Sub btnLapDataAnggota_Click(sender As Object, e As EventArgs)
        DA = New MySqlDataAdapter("SELECT * FROM Siswa", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Siswa")
        dgvLaporan.DataSource = DS.Tables("Siswa")
    End Sub

    Private Sub btnLapDataPinjaman_Click(sender As Object, e As EventArgs)
        DA = New MySqlDataAdapter("SELECT * FROM Peminjaman", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Peminjaman")
        dgvLaporan.DataSource = DS.Tables("Peminjaman")
    End Sub

    Private Sub btnLapDataPengembalian_Click(sender As Object, e As EventArgs)
        DA = New MySqlDataAdapter("SELECT * FROM Pengembalian", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Pengembalian")
        dgvLaporan.DataSource = DS.Tables("Pengembalian")
    End Sub
End Class 