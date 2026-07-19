Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.IO

Public Class DataAnggota
    Private Sub ShowData()
        Using DA As New MySqlDataAdapter("SELECT * FROM Siswa", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Siswa")
            dgvDataAnggota.DataSource = DS.Tables("Siswa")
        End Using
    End Sub

    Private Sub DataAnggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowData()
    End Sub

    Private Sub dgvDataAnggota_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataAnggota.CellClick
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

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        txtKdAnggota.Clear()
        txtNamaSiswa.Clear()
        txtNis.Clear()
        txtKelas.Clear()
        txtAlamat.Clear()
        txtNoHp.Clear()
        txtEmail.Clear()
        txtKdAnggota.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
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

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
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

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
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

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        OpenFileDialog1.Filter = "CSV Files (*.csv)|*.csv"
        OpenFileDialog1.Title = "Select a CSV File"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim reader As New StreamReader(OpenFileDialog1.FileName)
            Dim importedCount As Integer = 0
            ' Skip header row
            reader.ReadLine()
            While Not reader.EndOfStream
                Dim line As String = reader.ReadLine()
                Dim fields() As String = line.Split(","c)
                Using CMD As New MySqlCommand("INSERT INTO Siswa (KD_ANGGOTA, NAMA_SISWA, NIS, KELAS, ALAMAT, NO_HP, EMAIL) VALUES (@kd, @nama, @nis, @kelas, @alamat, @hp, @email)", Conn)
                    CMD.Parameters.AddWithValue("@kd", fields(0))
                    CMD.Parameters.AddWithValue("@nama", fields(1))
                    CMD.Parameters.AddWithValue("@nis", fields(2))
                    CMD.Parameters.AddWithValue("@kelas", fields(3))
                    CMD.Parameters.AddWithValue("@alamat", fields(4))
                    CMD.Parameters.AddWithValue("@hp", fields(5))
                    CMD.Parameters.AddWithValue("@email", fields(6))
                    CMD.ExecuteNonQuery()
                End Using
                importedCount += 1
            End While
            MessageBox.Show(importedCount.ToString() & " records imported successfully.")
            ShowData()
        End If
    End Sub
End Class 