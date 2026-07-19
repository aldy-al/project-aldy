Imports System.Data
Imports MySql.Data.MySqlClient

Public Class DataPinjaman
    Private Sub ShowData()
        Using DA As New MySqlDataAdapter("SELECT * FROM Peminjaman", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Peminjaman")
            dgvDataPinjaman.DataSource = DS.Tables("Peminjaman")
        End Using
    End Sub

    Private Sub DataPinjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowData()
    End Sub

    Private Sub dgvDataPinjaman_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataPinjaman.CellClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataPinjaman.Rows(e.RowIndex)
            txtNoPinjam.Text = selectedRow.Cells(0).Value.ToString()
            dtpTglPinjam.Value = CDate(selectedRow.Cells(1).Value)
            cmbKdAnggota.Text = selectedRow.Cells(2).Value.ToString() ' Ganti txtKdAnggota ke cmbKdAnggota
            txtNamaSiswa.Text = selectedRow.Cells(3).Value.ToString()
            txtKdJudul.Text = selectedRow.Cells(4).Value.ToString()
            txtJudulBuku.Text = selectedRow.Cells(5).Value.ToString()
            txtStatus.Text = selectedRow.Cells(6).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        txtNoPinjam.Clear()
        dtpTglPinjam.Value = Date.Now
        cmbKdAnggota.Text = "" ' Ganti txtKdAnggota ke cmbKdAnggota
        txtNamaSiswa.Clear()
        txtKdJudul.Clear()
        txtJudulBuku.Clear()
        txtStatus.Clear()
        txtNoPinjam.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Using CMD As New MySqlCommand("INSERT INTO Peminjaman (NO_PINJAM, TGL_PINJAM, KD_ANGGOTA, NAMA_SISWA, KD_JUDUL, JUDUL_BUKU, STATUS) VALUES (@no, @tgl, @kd_a, @nama, @kd_j, @judul, @status)", Conn)
            CMD.Parameters.AddWithValue("@no", txtNoPinjam.Text)
            CMD.Parameters.AddWithValue("@tgl", dtpTglPinjam.Value)
            CMD.Parameters.AddWithValue("@kd_a", cmbKdAnggota.Text) ' Ganti txtKdAnggota ke cmbKdAnggota
            CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
            CMD.Parameters.AddWithValue("@kd_j", txtKdJudul.Text)
            CMD.Parameters.AddWithValue("@judul", txtJudulBuku.Text)
            CMD.Parameters.AddWithValue("@status", txtStatus.Text)
            CMD.ExecuteNonQuery()
        End Using
        ShowData()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvDataPinjaman.SelectedRows.Count > 0 Then
            Using CMD As New MySqlCommand("UPDATE Peminjaman SET TGL_PINJAM = @tgl, KD_ANGGOTA = @kd_a, NAMA_SISWA = @nama, KD_JUDUL = @kd_j, JUDUL_BUKU = @judul, STATUS = @status WHERE NO_PINJAM = @no", Conn)
                CMD.Parameters.AddWithValue("@tgl", dtpTglPinjam.Value)
                CMD.Parameters.AddWithValue("@kd_a", cmbKdAnggota.Text) ' Ganti txtKdAnggota ke cmbKdAnggota
                CMD.Parameters.AddWithValue("@nama", txtNamaSiswa.Text)
                CMD.Parameters.AddWithValue("@kd_j", txtKdJudul.Text)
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

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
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

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class 