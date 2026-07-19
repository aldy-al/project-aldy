Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class DataBukuPage
    Inherits UserControl

    ' --- Deklarasi kontrol (dari Designer) ---
    Private GroupBox1 As GroupBox
    Private txtThTerbit As TextBox
    Private lblThTerbit As Label
    Private txtPengarang As TextBox
    Private lblPengarang As Label
    Private txtJudulBuku As TextBox
    Private lblJudulBuku As Label
    Private txtKdJudul As TextBox
    Private lblKdJudul As Label
    Private txtIsbn As TextBox
    Private lblIsbn As Label
    Private txtStok As TextBox
    Private lblStok As Label
    Private GroupBox2 As GroupBox
    Private btnExit As Button
    Private btnAdd As Button
    Private btnDelete As Button
    Private btnEdit As Button
    Private btnSave As Button
    Private GroupBox3 As GroupBox
    Private dgvDataBuku As DataGridView

    ' --- InitializeComponent (copy dari Designer) ---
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
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(150, 170)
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
        Me.lblPengarang.Size = New System.Drawing.Size(78, 17)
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
        Me.lblJudulBuku.Size = New System.Drawing.Size(78, 17)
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
        Me.lblKdJudul.Size = New System.Drawing.Size(63, 17)
        Me.lblKdJudul.TabIndex = 0
        Me.lblKdJudul.Text = "Kd Judul"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnExit)
        Me.GroupBox2.Controls.Add(Me.btnAdd)
        Me.GroupBox2.Controls.Add(Me.btnDelete)
        Me.GroupBox2.Controls.Add(Me.btnEdit)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Location = New System.Drawing.Point(0, 170)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(150, 68)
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
        Me.GroupBox3.Controls.Add(Me.dgvDataBuku)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Location = New System.Drawing.Point(0, 238)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(150, 0)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Buku"
        '
        'dgvDataBuku
        '
        Me.dgvDataBuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataBuku.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataBuku.Location = New System.Drawing.Point(3, 18)
        Me.dgvDataBuku.Name = "dgvDataBuku"
        Me.dgvDataBuku.RowTemplate.Height = 24
        Me.dgvDataBuku.Size = New System.Drawing.Size(144, 0)
        Me.dgvDataBuku.TabIndex = 0
        '
        'DataBukuPage
        '
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataBukuPage"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataBuku, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Public Sub New()
        InitializeComponent()
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnEdit.Click, AddressOf btnEdit_Click
        AddHandler btnDelete.Click, AddressOf btnDelete_Click
        AddHandler btnAdd.Click, AddressOf btnAdd_Click
        AddHandler btnExit.Click, AddressOf btnExit_Click
        AddHandler dgvDataBuku.CellClick, AddressOf dgvDataBuku_CellClick
        ShowData()
    End Sub

    Private Sub ShowData()
        Using conn As New MySql.Data.MySqlClient.MySqlConnection("Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;")
            conn.Open()
            Using DA As New MySql.Data.MySqlClient.MySqlDataAdapter("SELECT * FROM Buku", conn)
                Dim DS As New DataSet()
                DA.Fill(DS, "Buku")
                dgvDataBuku.DataSource = DS.Tables("Buku")
            End Using
        End Using
    End Sub

    Private Sub DataBukuPage_Load(sender As Object, e As EventArgs)
        ShowData()
    End Sub

    Private Sub dgvDataBuku_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataBuku.Rows(e.RowIndex)
            txtKdJudul.Text = selectedRow.Cells(0).Value.ToString()
            txtJudulBuku.Text = selectedRow.Cells(1).Value.ToString()
            txtPengarang.Text = selectedRow.Cells(2).Value.ToString()
            txtThTerbit.Text = selectedRow.Cells(3).Value.ToString()
            txtStok.Text = selectedRow.Cells(4).Value.ToString()
            txtIsbn.Text = selectedRow.Cells(5).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs)
        txtKdJudul.Clear()
        txtJudulBuku.Clear()
        txtPengarang.Clear()
        txtThTerbit.Clear()
        txtIsbn.Clear()
        txtStok.Clear()
        txtKdJudul.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Using conn As New MySql.Data.MySqlClient.MySqlConnection("Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;")
            conn.Open()
            Using CMD As New MySql.Data.MySqlClient.MySqlCommand("INSERT INTO Buku (KD_BUKU, JUDUL_BUKU, PENGARANG, TH_TERBIT, STOK, ISBN) VALUES (@kd, @judul, @pengarang, @th, @stok, @isbn)", conn)
                CMD.Parameters.AddWithValue("@kd", txtKdJudul.Text)
                CMD.Parameters.AddWithValue("@judul", txtJudulBuku.Text)
                CMD.Parameters.AddWithValue("@pengarang", txtPengarang.Text)
                CMD.Parameters.AddWithValue("@th", txtThTerbit.Text)
                CMD.Parameters.AddWithValue("@stok", Integer.Parse(txtStok.Text))
                CMD.Parameters.AddWithValue("@isbn", txtIsbn.Text)
                CMD.ExecuteNonQuery()
            End Using
        End Using
        ShowData()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs)
        Using conn As New MySql.Data.MySqlClient.MySqlConnection("Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;")
            conn.Open()
            Using CMD As New MySql.Data.MySqlClient.MySqlCommand("UPDATE Buku SET JUDUL_BUKU = @judul, PENGARANG = @pengarang, TH_TERBIT = @th, STOK = @stok, ISBN = @isbn WHERE KD_BUKU = @kd", conn)
                CMD.Parameters.AddWithValue("@judul", txtJudulBuku.Text)
                CMD.Parameters.AddWithValue("@pengarang", txtPengarang.Text)
                CMD.Parameters.AddWithValue("@th", txtThTerbit.Text)
                CMD.Parameters.AddWithValue("@stok", Integer.Parse(txtStok.Text))
                CMD.Parameters.AddWithValue("@isbn", txtIsbn.Text)
                CMD.Parameters.AddWithValue("@kd", txtKdJudul.Text)
                CMD.ExecuteNonQuery()
            End Using
        End Using
        ShowData()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        If dgvDataBuku.SelectedRows.Count > 0 Then
            Using conn As New MySql.Data.MySqlClient.MySqlConnection("Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;")
                conn.Open()
                Using CMD As New MySql.Data.MySqlClient.MySqlCommand("DELETE FROM Buku WHERE KD_BUKU = @kd", conn)
                    CMD.Parameters.AddWithValue("@kd", txtKdJudul.Text)
                    CMD.ExecuteNonQuery()
                End Using
            End Using
            ShowData()
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        btnAdd.PerformClick()
    End Sub
End Class 