Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class DataPengembalianPage
    Inherits UserControl

    ' --- Deklarasi Kontrol ---
    Private GroupBox1 As GroupBox
    Private txtDenda As TextBox
    Private lblDenda As Label
    Private txtLambat As TextBox
    Private lblLambat As Label
    Private txtLama As TextBox
    Private lblLama As Label
    Private dtpTglKembali As DateTimePicker
    Private lblTglKembali As Label
    Private dtpTglPinjam As DateTimePicker
    Private lblTglPinjam As Label
    Private cmbNoPinjam As ComboBox ' Ganti dari TextBox ke ComboBox
    Private lblNoPinjam As Label
    Private txtNoKembali As TextBox
    Private lblNoKembali As Label
    Private GroupBox2 As GroupBox
    Private btnExit As Button
    Private btnAdd As Button
    Private btnDelete As Button
    Private btnEdit As Button
    Private btnSave As Button
    Private GroupBox3 As GroupBox
    Private dgvDataPengembalian As DataGridView

    Public Sub New()
        InitializeComponent()
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnEdit.Click, AddressOf btnEdit_Click
        AddHandler btnDelete.Click, AddressOf btnDelete_Click
        AddHandler btnAdd.Click, AddressOf btnAdd_Click
        AddHandler btnExit.Click, AddressOf btnExit_Click
        AddHandler dgvDataPengembalian.CellClick, AddressOf dgvDataPengembalian_CellClick
        AddHandler cmbNoPinjam.SelectedIndexChanged, AddressOf cmbNoPinjam_SelectedIndexChanged
        IsiComboNoPinjam() ' Tambahan agar ComboBox terisi otomatis
        ShowData()
    End Sub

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
        Me.cmbNoPinjam = New System.Windows.Forms.ComboBox() ' Ganti dari TextBox ke ComboBox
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
        'GroupBox1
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
        Me.GroupBox1.Controls.Add(Me.cmbNoPinjam)
        Me.GroupBox1.Controls.Add(Me.lblNoPinjam)
        Me.GroupBox1.Controls.Add(Me.txtNoKembali)
        Me.GroupBox1.Controls.Add(Me.lblNoKembali)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 170)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Input Data Pengembalian"
        'txtDenda
        Me.txtDenda.Location = New System.Drawing.Point(520, 96)
        Me.txtDenda.Name = "txtDenda"
        Me.txtDenda.Size = New System.Drawing.Size(132, 22)
        Me.txtDenda.TabIndex = 13
        'lblDenda
        Me.lblDenda.AutoSize = True
        Me.lblDenda.Location = New System.Drawing.Point(421, 99)
        Me.lblDenda.Name = "lblDenda"
        Me.lblDenda.Size = New System.Drawing.Size(50, 17)
        Me.lblDenda.TabIndex = 12
        Me.lblDenda.Text = "Denda"
        'txtLambat
        Me.txtLambat.Location = New System.Drawing.Point(520, 65)
        Me.txtLambat.Name = "txtLambat"
        Me.txtLambat.Size = New System.Drawing.Size(132, 22)
        Me.txtLambat.TabIndex = 11
        'lblLambat
        Me.lblLambat.AutoSize = True
        Me.lblLambat.Location = New System.Drawing.Point(421, 68)
        Me.lblLambat.Name = "lblLambat"
        Me.lblLambat.Size = New System.Drawing.Size(56, 17)
        Me.lblLambat.TabIndex = 10
        Me.lblLambat.Text = "Lambat"
        'txtLama
        Me.txtLama.Location = New System.Drawing.Point(520, 34)
        Me.txtLama.Name = "txtLama"
        Me.txtLama.Size = New System.Drawing.Size(132, 22)
        Me.txtLama.TabIndex = 9
        'lblLama
        Me.lblLama.AutoSize = True
        Me.lblLama.Location = New System.Drawing.Point(421, 37)
        Me.lblLama.Name = "lblLama"
        Me.lblLama.Size = New System.Drawing.Size(43, 17)
        Me.lblLama.TabIndex = 8
        Me.lblLama.Text = "Lama"
        'dtpTglKembali
        Me.dtpTglKembali.Location = New System.Drawing.Point(126, 127)
        Me.dtpTglKembali.Name = "dtpTglKembali"
        Me.dtpTglKembali.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglKembali.TabIndex = 7
        'lblTglKembali
        Me.lblTglKembali.AutoSize = True
        Me.lblTglKembali.Location = New System.Drawing.Point(27, 130)
        Me.lblTglKembali.Name = "lblTglKembali"
        Me.lblTglKembali.Size = New System.Drawing.Size(80, 17)
        Me.lblTglKembali.TabIndex = 6
        Me.lblTglKembali.Text = "Tgl Kembali"
        'dtpTglPinjam
        Me.dtpTglPinjam.Location = New System.Drawing.Point(126, 96)
        Me.dtpTglPinjam.Name = "dtpTglPinjam"
        Me.dtpTglPinjam.Size = New System.Drawing.Size(235, 22)
        Me.dtpTglPinjam.TabIndex = 5
        'lblTglPinjam
        Me.lblTglPinjam.AutoSize = True
        Me.lblTglPinjam.Location = New System.Drawing.Point(27, 99)
        Me.lblTglPinjam.Name = "lblTglPinjam"
        Me.lblTglPinjam.Size = New System.Drawing.Size(72, 17)
        Me.lblTglPinjam.TabIndex = 4
        Me.lblTglPinjam.Text = "Tgl Pinjam"
        'cmbNoPinjam
        Me.cmbNoPinjam.Location = New System.Drawing.Point(126, 65)
        Me.cmbNoPinjam.Name = "cmbNoPinjam"
        Me.cmbNoPinjam.Size = New System.Drawing.Size(132, 22)
        Me.cmbNoPinjam.TabIndex = 3
        'lblNoPinjam
        Me.lblNoPinjam.AutoSize = True
        Me.lblNoPinjam.Location = New System.Drawing.Point(27, 68)
        Me.lblNoPinjam.Name = "lblNoPinjam"
        Me.lblNoPinjam.Size = New System.Drawing.Size(70, 17)
        Me.lblNoPinjam.TabIndex = 2
        Me.lblNoPinjam.Text = "No Pinjam"
        'txtNoKembali
        Me.txtNoKembali.Location = New System.Drawing.Point(126, 34)
        Me.txtNoKembali.Name = "txtNoKembali"
        Me.txtNoKembali.Size = New System.Drawing.Size(132, 22)
        Me.txtNoKembali.TabIndex = 1
        'lblNoKembali
        Me.lblNoKembali.AutoSize = True
        Me.lblNoKembali.Location = New System.Drawing.Point(27, 37)
        Me.lblNoKembali.Name = "lblNoKembali"
        Me.lblNoKembali.Size = New System.Drawing.Size(78, 17)
        Me.lblNoKembali.TabIndex = 0
        Me.lblNoKembali.Text = "No Kembali"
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
        Me.GroupBox3.Controls.Add(Me.dgvDataPengembalian)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 262)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 279)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Pengembalian"
        'dgvDataPengembalian
        Me.dgvDataPengembalian.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDataPengembalian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataPengembalian.Location = New System.Drawing.Point(6, 21)
        Me.dgvDataPengembalian.Name = "dgvDataPengembalian"
        Me.dgvDataPengembalian.RowTemplate.Height = 24
        Me.dgvDataPengembalian.Size = New System.Drawing.Size(764, 252)
        Me.dgvDataPengembalian.TabIndex = 0
        'UserControl Layout
        Me.GroupBox1.Dock = DockStyle.Top
        Me.GroupBox1.Height = 170
        Me.GroupBox2.Dock = DockStyle.Top
        Me.GroupBox2.Height = 68
        Me.GroupBox3.Dock = DockStyle.Fill
        Me.dgvDataPengembalian.Dock = DockStyle.Fill
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataPengembalian, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub ShowData()
        DA = New MySqlDataAdapter("SELECT * FROM Pengembalian", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Pengembalian")
        dgvDataPengembalian.DataSource = DS.Tables("Pengembalian")
    End Sub

    Private Sub DataPengembalianPage_Load(sender As Object, e As EventArgs)
        ShowData()
    End Sub

    Private Sub dgvDataPengembalian_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataPengembalian.Rows(e.RowIndex)
            txtNoKembali.Text = selectedRow.Cells(0).Value.ToString()
            cmbNoPinjam.Text = selectedRow.Cells(1).Value.ToString()
            dtpTglPinjam.Value = CDate(selectedRow.Cells(2).Value)
            dtpTglKembali.Value = CDate(selectedRow.Cells(3).Value)
            txtLama.Text = selectedRow.Cells(4).Value.ToString()
            txtLambat.Text = selectedRow.Cells(5).Value.ToString()
            txtDenda.Text = selectedRow.Cells(6).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)
        txtNoKembali.Clear()
        cmbNoPinjam.Text = ""
        dtpTglPinjam.Value = Date.Now
        dtpTglKembali.Value = Date.Now
        txtLama.Clear()
        txtLambat.Clear()
        txtDenda.Clear()
        txtNoKembali.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        CMD = New MySqlCommand("INSERT INTO Pengembalian (NO_KEMBALI, NO_PINJAM, TGL_PINJAM, TGL_KEMBALI, LAMA, LAMBAT, DENDA) VALUES (@no_k, @no_p, @tgl_p, @tgl_k, @lama, @lambat, @denda)", Conn)
        CMD.Parameters.AddWithValue("@no_k", txtNoKembali.Text)
        CMD.Parameters.AddWithValue("@no_p", cmbNoPinjam.Text)
        CMD.Parameters.AddWithValue("@tgl_p", dtpTglPinjam.Value)
        CMD.Parameters.AddWithValue("@tgl_k", dtpTglKembali.Value)
        ' Perbaikan parsing angka
        Dim lama As Integer = 0
        Dim lambat As Integer = 0
        Dim denda As Decimal = 0
        Integer.TryParse(txtLama.Text, lama)
        Integer.TryParse(txtLambat.Text, lambat)
        Decimal.TryParse(txtDenda.Text, denda)
        CMD.Parameters.AddWithValue("@lama", lama)
        CMD.Parameters.AddWithValue("@lambat", lambat)
        CMD.Parameters.AddWithValue("@denda", denda)
        CMD.ExecuteNonQuery()
        ShowData()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs)
        If dgvDataPengembalian.SelectedRows.Count > 0 Then
            CMD = New MySqlCommand("UPDATE Pengembalian SET NO_PINJAM = @no_p, TGL_PINJAM = @tgl_p, TGL_KEMBALI = @tgl_k, LAMA = @lama, LAMBAT = @lambat, DENDA = @denda WHERE NO_KEMBALI = @no_k", Conn)
            CMD.Parameters.AddWithValue("@no_p", cmbNoPinjam.Text)
            CMD.Parameters.AddWithValue("@tgl_p", dtpTglPinjam.Value)
            CMD.Parameters.AddWithValue("@tgl_k", dtpTglKembali.Value)
            CMD.Parameters.AddWithValue("@lama", Integer.Parse(txtLama.Text))
            CMD.Parameters.AddWithValue("@lambat", Integer.Parse(txtLambat.Text))
            CMD.Parameters.AddWithValue("@denda", Decimal.Parse(txtDenda.Text))
            CMD.Parameters.AddWithValue("@no_k", txtNoKembali.Text)
            CMD.ExecuteNonQuery()
            ShowData()
        Else
            MessageBox.Show("Please select a row to edit.")
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        If dgvDataPengembalian.SelectedRows.Count > 0 Then
            CMD = New MySqlCommand("DELETE FROM Pengembalian WHERE NO_KEMBALI = @no_k", Conn)
            CMD.Parameters.AddWithValue("@no_k", txtNoKembali.Text)
            CMD.ExecuteNonQuery()
            ShowData()
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        btnAdd.PerformClick()
    End Sub

    ' --- Tambahan: Isi ComboBox No Pinjam dari tabel peminjaman ---
    Private Sub IsiComboNoPinjam()
        cmbNoPinjam.Items.Clear()
        Try
            Call Connect()
            Dim cmd As New MySqlCommand("SELECT NO_PINJAM FROM peminjaman", Conn)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbNoPinjam.Items.Add(dr("NO_PINJAM").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data pinjaman: " & ex.Message)
        End Try
    End Sub

    ' --- Tambahan: Otomatis isi No Kembali saat No Pinjam dipilih ---
    Private Sub cmbNoPinjam_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cmbNoPinjam.SelectedIndex <> -1 Then
            txtNoKembali.Text = "K" & Mid(cmbNoPinjam.Text, 2)
            ' Anda bisa tambahkan pengisian field lain di sini jika perlu
        End If
    End Sub
End Class 