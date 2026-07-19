Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class DataPinjamanPage
    Inherits UserControl

    ' --- Deklarasi Kontrol ---
    Private GroupBox1 As GroupBox
    Private txtStatus As TextBox
    Private lblStatus As Label
    Private txtJudulBuku As TextBox
    Private lblJudulBuku As Label
    Private cmbKdJudul As ComboBox ' Ganti dari TextBox ke ComboBox
    Private lblKdJudul As Label
    Private txtNamaSiswa As TextBox
    Private lblNamaSiswa As Label
    Private cmbKdAnggota As ComboBox ' Tambahan ComboBox
    Private lblKdAnggota As Label
    Private dtpTglPinjam As DateTimePicker
    Private lblTglPinjam As Label
    Private txtNoPinjam As TextBox
    Private lblNoPinjam As Label
    Private GroupBox2 As GroupBox
    Private btnExit As Button
    Private btnAdd As Button
    Private btnDelete As Button
    Private btnEdit As Button
    Private btnSave As Button
    Private GroupBox3 As GroupBox
    Private dgvDataPinjaman As DataGridView

    Public Sub New()
        InitializeComponent()
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnEdit.Click, AddressOf btnEdit_Click
        AddHandler btnDelete.Click, AddressOf btnDelete_Click
        AddHandler btnAdd.Click, AddressOf btnAdd_Click
        AddHandler btnExit.Click, AddressOf btnExit_Click
        AddHandler dgvDataPinjaman.CellClick, AddressOf dgvDataPinjaman_CellClick
        AddHandler cmbKdAnggota.SelectedIndexChanged, AddressOf cmbKdAnggota_SelectedIndexChanged
        AddHandler cmbKdJudul.SelectedIndexChanged, AddressOf cmbKdJudul_SelectedIndexChanged
        IsiComboKdAnggota() ' Tambahan agar ComboBox terisi otomatis
        IsiComboKdJudul() ' Tambahan agar ComboBox Kd Judul terisi otomatis
        ShowData()
    End Sub

    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.txtJudulBuku = New System.Windows.Forms.TextBox()
        Me.lblJudulBuku = New System.Windows.Forms.Label()
        Me.cmbKdJudul = New System.Windows.Forms.ComboBox() ' Ganti dari TextBox ke ComboBox
        Me.lblKdJudul = New System.Windows.Forms.Label()
        Me.txtNamaSiswa = New System.Windows.Forms.TextBox()
        Me.lblNamaSiswa = New System.Windows.Forms.Label()
        Me.cmbKdAnggota = New System.Windows.Forms.ComboBox() ' Tambahan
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
        'GroupBox1
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.lblStatus)
        Me.GroupBox1.Controls.Add(Me.txtJudulBuku)
        Me.GroupBox1.Controls.Add(Me.lblJudulBuku)
        Me.GroupBox1.Controls.Add(Me.cmbKdJudul)
        Me.GroupBox1.Controls.Add(Me.lblKdJudul)
        Me.GroupBox1.Controls.Add(Me.txtNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.lblNamaSiswa)
        Me.GroupBox1.Controls.Add(Me.cmbKdAnggota) ' Tambahan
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
        'txtStatus
        Me.txtStatus.Location = New System.Drawing.Point(520, 127)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(132, 22)
        Me.txtStatus.TabIndex = 13
        'lblStatus
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(421, 130)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(48, 17)
        Me.lblStatus.TabIndex = 12
        Me.lblStatus.Text = "Status"
        'txtJudulBuku
        Me.txtJudulBuku.Location = New System.Drawing.Point(520, 96)
        Me.txtJudulBuku.Name = "txtJudulBuku"
        Me.txtJudulBuku.Size = New System.Drawing.Size(235, 22)
        Me.txtJudulBuku.TabIndex = 11
        'lblJudulBuku
        Me.lblJudulBuku.AutoSize = True
        Me.lblJudulBuku.Location = New System.Drawing.Point(421, 99)
        Me.lblJudulBuku.Name = "lblJudulBuku"
        Me.lblJudulBuku.Size = New System.Drawing.Size(77, 17)
        Me.lblJudulBuku.TabIndex = 10
        Me.lblJudulBuku.Text = "Judul Buku"
        'cmbKdJudul
        Me.cmbKdJudul.Location = New System.Drawing.Point(520, 65)
        Me.cmbKdJudul.Name = "cmbKdJudul"
        Me.cmbKdJudul.Size = New System.Drawing.Size(132, 22)
        Me.cmbKdJudul.TabIndex = 9
        'lblKdJudul
        Me.lblKdJudul.AutoSize = True
        Me.lblKdJudul.Location = New System.Drawing.Point(421, 68)
        Me.lblKdJudul.Name = "lblKdJudul"
        Me.lblKdJudul.Size = New System.Drawing.Size(61, 17)
        Me.lblKdJudul.TabIndex = 8
        Me.lblKdJudul.Text = "Kd Judul"
        'txtNamaSiswa
        Me.txtNamaSiswa.Location = New System.Drawing.Point(126, 127)
        Me.txtNamaSiswa.Name = "txtNamaSiswa"
        Me.txtNamaSiswa.Size = New System.Drawing.Size(235, 22)
        Me.txtNamaSiswa.TabIndex = 7
        'lblNamaSiswa
        Me.lblNamaSiswa.AutoSize = True
        Me.lblNamaSiswa.Location = New System.Drawing.Point(27, 130)
        Me.lblNamaSiswa.Name = "lblNamaSiswa"
        Me.lblNamaSiswa.Size = New System.Drawing.Size(85, 17)
        Me.lblNamaSiswa.TabIndex = 6
        Me.lblNamaSiswa.Text = "Nama Siswa"
        'cmbKdAnggota
        Me.cmbKdAnggota.Location = New System.Drawing.Point(126, 96)
        Me.cmbKdAnggota.Name = "cmbKdAnggota"
        Me.cmbKdAnggota.Size = New System.Drawing.Size(132, 22)
        Me.cmbKdAnggota.TabIndex = 5
        'lblKdAnggota
        Me.lblKdAnggota.AutoSize = True
        Me.lblKdAnggota.Location = New System.Drawing.Point(27, 99)
        Me.lblKdAnggota.Name = "lblKdAnggota"
        Me.lblKdAnggota.Size = New System.Drawing.Size(80, 17)
        Me.lblKdAnggota.TabIndex = 4
        Me.lblKdAnggota.Text = "Kd Anggota"
        'dtpTglPinjam
        Me.dtpTglPinjam.Location = New System.Drawing.Point(126, 65)
        Me.dtpTglPinjam.Name = "dtpTglPinjam"
        Me.dtpTglPinjam.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglPinjam.TabIndex = 3
        'lblTglPinjam
        Me.lblTglPinjam.AutoSize = True
        Me.lblTglPinjam.Location = New System.Drawing.Point(27, 68)
        Me.lblTglPinjam.Name = "lblTglPinjam"
        Me.lblTglPinjam.Size = New System.Drawing.Size(72, 17)
        Me.lblTglPinjam.TabIndex = 2
        Me.lblTglPinjam.Text = "Tgl Pinjam"
        'txtNoPinjam
        Me.txtNoPinjam.Location = New System.Drawing.Point(126, 34)
        Me.txtNoPinjam.Name = "txtNoPinjam"
        Me.txtNoPinjam.Size = New System.Drawing.Size(132, 22)
        Me.txtNoPinjam.TabIndex = 1
        'lblNoPinjam
        Me.lblNoPinjam.AutoSize = True
        Me.lblNoPinjam.Location = New System.Drawing.Point(27, 37)
        Me.lblNoPinjam.Name = "lblNoPinjam"
        Me.lblNoPinjam.Size = New System.Drawing.Size(70, 17)
        Me.lblNoPinjam.TabIndex = 0
        Me.lblNoPinjam.Text = "No Pinjam"
        'GroupBox2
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
        'btnExit
        Me.btnExit.Location = New System.Drawing.Point(459, 21)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(100, 35)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = True
        'btnAdd
        Me.btnAdd.Location = New System.Drawing.Point(353, 21)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(100, 35)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = True
        'btnDelete
        Me.btnDelete.Location = New System.Drawing.Point(247, 21)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 35)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "DELETE"
        Me.btnDelete.UseVisualStyleBackColor = True
        'btnEdit
        Me.btnEdit.Location = New System.Drawing.Point(141, 21)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 35)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.Text = "EDIT"
        Me.btnEdit.UseVisualStyleBackColor = True
        'btnSave
        Me.btnSave.Location = New System.Drawing.Point(35, 21)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 35)
        Me.btnSave.TabIndex = 0
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = True
        'GroupBox3
        Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.dgvDataPinjaman)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Anggota"
        'dgvDataAnggota
        Me.dgvDataPinjaman.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataPinjaman.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataPinjaman.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataPinjaman.Name = "dgvDataPinjaman"
        Me.dgvDataPinjaman.RowTemplate.Height = 24
        Me.dgvDataPinjaman.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataPinjaman.TabIndex = 0
        'UserControl Layout
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataPinjaman, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub ShowData()
        Using DA As New MySqlDataAdapter("SELECT * FROM Peminjaman", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Peminjaman")
            dgvDataPinjaman.DataSource = DS.Tables("Peminjaman")
        End Using
    End Sub

    Private Sub DataPinjamanPage_Load(sender As Object, e As EventArgs)
        ShowData()
        IsiComboKdAnggota() ' Tambahan, setelah InitializeComponent()
    End Sub

    Private Sub dgvDataPinjaman_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataPinjaman.Rows(e.RowIndex)
            txtNoPinjam.Text = selectedRow.Cells(0).Value.ToString()
            dtpTglPinjam.Value = CDate(selectedRow.Cells(1).Value)
            cmbKdAnggota.Text = selectedRow.Cells(2).Value.ToString() ' Ganti txtKdAnggota ke cmbKdAnggota
            txtNamaSiswa.Text = selectedRow.Cells(3).Value.ToString()
            cmbKdJudul.Text = selectedRow.Cells(4).Value.ToString()
            txtJudulBuku.Text = selectedRow.Cells(5).Value.ToString()
            txtStatus.Text = selectedRow.Cells(6).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)
        txtNoPinjam.Clear()
        dtpTglPinjam.Value = Date.Now
        cmbKdAnggota.Text = "" ' Ganti txtKdAnggota ke cmbKdAnggota
        txtNamaSiswa.Clear()
        cmbKdJudul.Text = ""
        txtJudulBuku.Clear()
        txtStatus.Clear()
        txtNoPinjam.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Using conn As New MySqlConnection("Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;")
            conn.Open()
            ' Insert ke Peminjaman
            Using CMD As New MySqlCommand("INSERT INTO Peminjaman (NO_PINJAM, TGL_PINJAM, KD_ANGGOTA, NAMA_SISWA, KD_JUDUL, JUDUL_BUKU, STATUS) VALUES (@no, @tgl, @kd_a, @nama, @kd_j, @judul, @status)", conn)
                CMD.Parameters.AddWithValue("@no", txtNoPinjam.Text)
                CMD.Parameters.AddWithValue("@tgl", dtpTglPinjam.Value)
                CMD.Parameters.AddWithValue("@kd_a", cmbKdAnggota.Text) ' Ganti txtKdAnggota ke cmbKdAnggota
                CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
                CMD.Parameters.AddWithValue("@kd_j", cmbKdJudul.Text)
                CMD.Parameters.AddWithValue("@judul", txtJudulBuku.Text)
                CMD.Parameters.AddWithValue("@status", txtStatus.Text)
                CMD.ExecuteNonQuery()
            End Using
            ' Update stok buku
            Using CMD2 As New MySqlCommand("UPDATE Buku SET STOK = STOK - 1 WHERE KD_BUKU = @kd", conn)
                CMD2.Parameters.AddWithValue("@kd", cmbKdJudul.Text)
                CMD2.ExecuteNonQuery()
            End Using
        End Using
        ShowData()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs)
        If dgvDataPinjaman.SelectedRows.Count > 0 Then
            Using CMD As New MySqlCommand("UPDATE Peminjaman SET TGL_PINJAM = @tgl, KD_ANGGOTA = @kd_a, NAMA_SISWA = @nama, KD_JUDUL = @kd_j, JUDUL_BUKU = @judul, STATUS = @status WHERE NO_PINJAM = @no", Conn)
                CMD.Parameters.AddWithValue("@tgl", dtpTglPinjam.Value)
                CMD.Parameters.AddWithValue("@kd_a", cmbKdAnggota.Text) ' Ganti txtKdAnggota ke cmbKdAnggota
                CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
                CMD.Parameters.AddWithValue("@kd_j", cmbKdJudul.Text)
                CMD.Parameters.AddWithValue("@judul", txtJudulBuku.Text)
                CMD.Parameters.AddWithValue("@status", txtStatus.Text)
                CMD.Parameters.AddWithValue("@no", txtNoPinjam.Text)
                CMD.ExecuteNonQuery()
            End Using
            ShowData()
        Else
            MessageBox.Show("Please select a row to edit.")
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        If dgvDataPinjaman.SelectedRows.Count > 0 Then
            Using CMD As New MySqlCommand("DELETE FROM Peminjaman WHERE NO_PINJAM = @no", Conn)
                CMD.Parameters.AddWithValue("@no", txtNoPinjam.Text)
                CMD.ExecuteNonQuery()
            End Using
            ShowData()
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        btnAdd.PerformClick()
    End Sub

    ' --- Tambahan: Isi ComboBox Kd Anggota dari tabel siswa ---
    Private Sub IsiComboKdAnggota()
        cmbKdAnggota.Items.Clear()
        Try
            Call Connect() ' Pastikan ada di DatabaseModule.vb
            Dim cmd As New MySqlCommand("SELECT KD_ANGGOTA FROM siswa", Conn)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbKdAnggota.Items.Add(dr("KD_ANGGOTA").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data anggota: " & ex.Message)
        End Try
    End Sub

    ' --- Tambahan: Tampilkan nama siswa otomatis dari tabel siswa ---
    Private Sub cmbKdAnggota_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Call Connect()
            Dim cmd As New MySqlCommand("SELECT NAMA_SISWA FROM siswa WHERE KD_ANGGOTA='" & cmbKdAnggota.Text & "'", Conn)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                txtNamaSiswa.Text = dr("NAMA_SISWA").ToString()
            End If
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil nama siswa: " & ex.Message)
        End Try
    End Sub

    ' --- Tambahan: Isi ComboBox Kd Judul dari tabel buku ---
    Private Sub IsiComboKdJudul()
        cmbKdJudul.Items.Clear()
        Try
            Call Connect()
            Dim cmd As New MySqlCommand("SELECT KD_BUKU FROM buku", Conn)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbKdJudul.Items.Add(dr("KD_BUKU").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data buku: " & ex.Message)
        End Try
    End Sub

    ' --- Tambahan: Tampilkan judul buku otomatis dari tabel buku ---
    Private Sub cmbKdJudul_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Call Connect()
            Dim cmd As New MySqlCommand("SELECT JUDUL_BUKU FROM buku WHERE KD_BUKU='" & cmbKdJudul.Text & "'", Conn)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                txtJudulBuku.Text = dr("JUDUL_BUKU").ToString()
            End If
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil judul buku: " & ex.Message)
        End Try
    End Sub
End Class 