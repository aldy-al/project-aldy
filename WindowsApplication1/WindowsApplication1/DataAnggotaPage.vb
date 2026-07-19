Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Windows.Forms
Imports ClosedXML.Excel

Public Class DataAnggotaPage
    Inherits UserControl

    ' --- Deklarasi Kontrol ---
    Private GroupBox1 As GroupBox
    Private txtEmail As TextBox
    Private lblEmail As Label
    Private txtNoHp As TextBox
    Private lblNoHp As Label
    Private txtAlamat As TextBox
    Private lblAlamat As Label
    Private txtKelas As TextBox
    Private lblKelas As Label
    Private txtNis As TextBox
    Private lblNis As Label
    Private txtNamaSiswa As TextBox
    Private lblNamaSiswa As Label
    Private txtKdAnggota As TextBox
    Private lblKdAnggota As Label
    Private GroupBox2 As GroupBox
    Private btnImportExcel As Button
    Private btnDownloadFormat As Button
    Private btnExit As Button
    Private btnAdd As Button
    Private btnDelete As Button
    Private btnEdit As Button
    Private btnSave As Button
    Private GroupBox3 As GroupBox
    Private dgvDataAnggota As DataGridView
    Private OpenFileDialog1 As OpenFileDialog

    Public Sub New()
        InitializeComponent()
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnEdit.Click, AddressOf btnEdit_Click
        AddHandler btnDelete.Click, AddressOf btnDelete_Click
        AddHandler btnAdd.Click, AddressOf btnAdd_Click
        AddHandler btnExit.Click, AddressOf btnExit_Click
        AddHandler btnImportExcel.Click, AddressOf btnImportExcel_Click
        AddHandler btnDownloadFormat.Click, AddressOf btnDownloadFormat_Click
        AddHandler dgvDataAnggota.CellClick, AddressOf dgvDataAnggota_CellClick
        ShowData()
    End Sub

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
        Me.btnImportExcel = New System.Windows.Forms.Button()
        Me.btnDownloadFormat = New System.Windows.Forms.Button()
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
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1029, 170)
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
        Me.lblNoHp.Size = New System.Drawing.Size(48, 17)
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
        Me.lblKelas.Size = New System.Drawing.Size(43, 17)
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
        Me.lblKdAnggota.Size = New System.Drawing.Size(82, 17)
        Me.lblKdAnggota.TabIndex = 0
        Me.lblKdAnggota.Text = "Kd Anggota"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnImportExcel)
        Me.GroupBox2.Controls.Add(Me.btnDownloadFormat)
        Me.GroupBox2.Controls.Add(Me.btnExit)
        Me.GroupBox2.Controls.Add(Me.btnAdd)
        Me.GroupBox2.Controls.Add(Me.btnDelete)
        Me.GroupBox2.Controls.Add(Me.btnEdit)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Location = New System.Drawing.Point(0, 170)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1029, 68)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Tombol Aksi"
        '
        'btnImportExcel
        '
        Me.btnImportExcel.Location = New System.Drawing.Point(595, 21)
        Me.btnImportExcel.Name = "btnImportExcel"
        Me.btnImportExcel.Size = New System.Drawing.Size(130, 35)
        Me.btnImportExcel.TabIndex = 6
        Me.btnImportExcel.Text = "IMPORT EXCEL"
        Me.btnImportExcel.UseVisualStyleBackColor = True
        '
        'btnDownloadFormat
        '
        Me.btnDownloadFormat.Location = New System.Drawing.Point(731, 21)
        Me.btnDownloadFormat.Name = "btnDownloadFormat"
        Me.btnDownloadFormat.Size = New System.Drawing.Size(150, 35)
        Me.btnDownloadFormat.TabIndex = 7
        Me.btnDownloadFormat.Text = "DOWNLOAD FORMAT"
        Me.btnDownloadFormat.UseVisualStyleBackColor = True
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
        Me.GroupBox3.Controls.Add(Me.dgvDataAnggota)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Location = New System.Drawing.Point(0, 238)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(1029, 313)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Data Anggota"
        '
        'dgvDataAnggota
        '
        Me.dgvDataAnggota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataAnggota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataAnggota.Location = New System.Drawing.Point(3, 18)
        Me.dgvDataAnggota.Name = "dgvDataAnggota"
        Me.dgvDataAnggota.RowTemplate.Height = 24
        Me.dgvDataAnggota.Size = New System.Drawing.Size(1023, 292)
        Me.dgvDataAnggota.TabIndex = 0
        '
        'DataAnggotaPage
        '
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "DataAnggotaPage"
        Me.Size = New System.Drawing.Size(1029, 551)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDataAnggota, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Private Sub ShowData()
        Using DA As New MySqlDataAdapter("SELECT * FROM Siswa", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Siswa")
            dgvDataAnggota.DataSource = DS.Tables("Siswa")
        End Using
    End Sub

    Private Sub DataAnggotaPage_Load(ByVal sender As Object, ByVal e As EventArgs)
        ShowData()
    End Sub

    Private Sub dgvDataAnggota_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataAnggota.Rows(e.RowIndex)
            txtKdAnggota.Text = selectedRow.Cells(0).Value.ToString()
            txtNamaSiswa.Text = selectedRow.Cells(1).Value.ToString()
            txtNis.Text = selectedRow.Cells(2).Value.ToString()
            txtKelas.Text = selectedRow.Cells(3).Value.ToString()
            txtAlamat.Text = selectedRow.Cells(4).Value.ToString()
            txtNoHp.Text = selectedRow.Cells(5).Value.ToString()
            txtEmail.Text = selectedRow.Cells(6).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs)
        txtKdAnggota.Clear()
        txtNamaSiswa.Clear()
        txtNis.Clear()
        txtKelas.Clear()
        txtAlamat.Clear()
        txtNoHp.Clear()
        txtEmail.Clear()
        txtKdAnggota.Focus()
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        Using CMD As New MySqlCommand("INSERT INTO Siswa (KD_ANGGOTA, NAMA_SISWA, NIS, KELAS, ALAMAT, NO_HP, EMAIL) VALUES (@kd, @nama, @nis, @kelas, @alamat, @hp, @email)", Conn)
            CMD.Parameters.AddWithValue("@kd", txtKdAnggota.Text)
            CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
            CMD.Parameters.AddWithValue("@nis", txtNis.Text)
            CMD.Parameters.AddWithValue("@kelas", txtKelas.Text)
            CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            CMD.Parameters.AddWithValue("@hp", txtNoHp.Text)
            CMD.Parameters.AddWithValue("@email", txtEmail.Text)
            CMD.ExecuteNonQuery()
        End Using
        ShowData()
    End Sub

    Private Sub btnEdit_Click(ByVal sender As Object, ByVal e As EventArgs)
        If dgvDataAnggota.SelectedRows.Count > 0 Then
            Using CMD As New MySqlCommand("UPDATE Siswa SET NAMA_SISWA = @nama, NIS = @nis, KELAS = @kelas, ALAMAT = @alamat, NO_HP = @hp, EMAIL = @email WHERE KD_ANGGOTA = @kd", Conn)
                CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
                CMD.Parameters.AddWithValue("@nis", txtNis.Text)
                CMD.Parameters.AddWithValue("@kelas", txtKelas.Text)
                CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                CMD.Parameters.AddWithValue("@hp", txtNoHp.Text)
                CMD.Parameters.AddWithValue("@email", txtEmail.Text)
                CMD.Parameters.AddWithValue("@kd", txtKdAnggota.Text)
                CMD.ExecuteNonQuery()
            End Using
            ShowData()
        Else
            MessageBox.Show("Please select a row to edit.")
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs)
        If dgvDataAnggota.SelectedRows.Count > 0 Then
            Using CMD As New MySqlCommand("DELETE FROM Siswa WHERE KD_ANGGOTA = @kd", Conn)
                CMD.Parameters.AddWithValue("@kd", txtKdAnggota.Text)
                CMD.ExecuteNonQuery()
            End Using
            ShowData()
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As EventArgs)
        btnAdd.PerformClick()
    End Sub

    Private Sub btnImportExcel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Excel Files (*.xlsx)|*.xlsx"
        ofd.Title = "Select an Excel File"
        If ofd.ShowDialog() = DialogResult.OK Then
            Dim dt As New DataTable()
            Try
                Using workbook As New ClosedXML.Excel.XLWorkbook(ofd.FileName)
                    Dim worksheet = workbook.Worksheet(1)
                    Dim firstRow = True
                    For Each row As ClosedXML.Excel.IXLRow In worksheet.RowsUsed()
                        If firstRow Then
                            For Each cell As ClosedXML.Excel.IXLCell In row.CellsUsed()
                                dt.Columns.Add(cell.Value.ToString())
                            Next
                            firstRow = False
                        Else
                            dt.Rows.Add()
                            Dim i As Integer = 0
                            For Each cell As ClosedXML.Excel.IXLCell In row.CellsUsed()
                                dt.Rows(dt.Rows.Count - 1)(i) = cell.Value.ToString()
                                i += 1
                            Next
                        End If
                    Next
                End Using
            Catch ex As IOException
                MessageBox.Show("File Excel tidak dapat dibuka karena sedang digunakan oleh aplikasi lain (misalnya Excel). Tutup file tersebut lalu coba lagi." & Environment.NewLine & Environment.NewLine & ex.Message, "Gagal Membuka File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As Exception
                MessageBox.Show("Gagal membaca file Excel: " & ex.Message, "Import Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

            dgvDataAnggota.DataSource = dt
            Dim importedCount As Integer = 0
            Try
                For Each row As DataRow In dt.Rows
                    ' Debug: tampilkan data yang terbaca
                    'MessageBox.Show("Kolom: " & row.ItemArray.Length.ToString() & " | Data: " & String.Join(",", row.ItemArray))
                    If row.ItemArray.Length = 7 AndAlso Not String.IsNullOrWhiteSpace(row(0).ToString()) Then
                        Using CMD As New MySql.Data.MySqlClient.MySqlCommand("INSERT INTO Siswa (KD_ANGGOTA, NAMA_SISWA, NIS, KELAS, ALAMAT, NO_HP, EMAIL) VALUES (@kd, @nama, @nis, @kelas, @alamat, @hp, @email)", Conn)
                            CMD.Parameters.AddWithValue("@kd", row(0).ToString())
                            CMD.Parameters.AddWithValue("@nama", row(1).ToString())
                            CMD.Parameters.AddWithValue("@nis", row(2).ToString())
                            CMD.Parameters.AddWithValue("@kelas", row(3).ToString())
                            CMD.Parameters.AddWithValue("@alamat", row(4).ToString())
                            CMD.Parameters.AddWithValue("@hp", row(5).ToString())
                            CMD.Parameters.AddWithValue("@email", row(6).ToString())
                            CMD.ExecuteNonQuery()
                        End Using
                        importedCount += 1
                    End If
                Next
                MessageBox.Show(importedCount.ToString() & " records imported from Excel successfully.")
                ShowData()
            Catch ex As Exception
                MessageBox.Show("Import sebagian gagal setelah " & importedCount.ToString() & " data tersimpan: " & ex.Message, "Import Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ShowData()
            End Try
        End If
    End Sub

    Private Sub btnDownloadFormat_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel Files (*.xlsx)|*.xlsx"
        sfd.Title = "Simpan Format Import Excel"
        sfd.FileName = "Format_Import_Anggota.xlsx"
        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                Using workbook As New ClosedXML.Excel.XLWorkbook()
                    Dim worksheet = workbook.Worksheets.Add("Format Anggota")
                    Dim headers() As String = {"KD_ANGGOTA", "NAMA_SISWA", "NIS", "KELAS", "ALAMAT", "NO_HP", "EMAIL"}
                    For col As Integer = 0 To headers.Length - 1
                        worksheet.Cell(1, col + 1).Value = headers(col)
                        worksheet.Cell(1, col + 1).Style.Font.Bold = True
                    Next
                    worksheet.Cell(2, 1).Value = "A001"
                    worksheet.Cell(2, 2).Value = "Budi Santoso"
                    worksheet.Cell(2, 3).Value = "1234567890"
                    worksheet.Cell(2, 4).Value = "IX-A"
                    worksheet.Cell(2, 5).Value = "Jl. Contoh No. 1"
                    worksheet.Cell(2, 6).Value = "081234567890"
                    worksheet.Cell(2, 7).Value = "budi@example.com"
                    worksheet.Columns().AdjustToContents()
                    workbook.SaveAs(sfd.FileName)
                End Using
                MessageBox.Show("Format Excel berhasil disimpan di:" & Environment.NewLine & sfd.FileName, "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As IOException
                MessageBox.Show("File tidak dapat disimpan karena sedang digunakan oleh aplikasi lain (misalnya Excel). Tutup file tersebut lalu coba lagi." & Environment.NewLine & Environment.NewLine & ex.Message, "Gagal Menyimpan File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Gagal membuat format Excel: " & ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class