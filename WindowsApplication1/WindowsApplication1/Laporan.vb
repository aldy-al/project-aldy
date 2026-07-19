Imports System.Data
Imports MySql.Data.MySqlClient

Public Class Laporan
    Private Sub btnLapDataBuku_Click(sender As Object, e As EventArgs) Handles btnLapDataBuku.Click
        Using DA As New MySqlDataAdapter("SELECT * FROM Buku", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Buku")
            dgvLaporan.DataSource = DS.Tables("Buku")
        End Using
    End Sub

    Private Sub btnLapDataAnggota_Click(sender As Object, e As EventArgs) Handles btnLapDataAnggota.Click
        Using DA As New MySqlDataAdapter("SELECT * FROM Siswa", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Siswa")
            dgvLaporan.DataSource = DS.Tables("Siswa")
        End Using
    End Sub

    Private Sub btnLapDataPinjaman_Click(sender As Object, e As EventArgs) Handles btnLapDataPinjaman.Click
        Using DA As New MySqlDataAdapter("SELECT * FROM Peminjaman", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Peminjaman")
            dgvLaporan.DataSource = DS.Tables("Peminjaman")
        End Using
    End Sub

    Private Sub btnLapDataPengembalian_Click(sender As Object, e As EventArgs) Handles btnLapDataPengembalian.Click
        Using DA As New MySqlDataAdapter("SELECT * FROM Pengembalian", Conn)
            Dim DS As New DataSet()
            DA.Fill(DS, "Pengembalian")
            dgvLaporan.DataSource = DS.Tables("Pengembalian")
        End Using
    End Sub
End Class 