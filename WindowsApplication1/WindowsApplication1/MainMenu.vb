Imports System.Windows.Forms

Public Class MainMenu
    Private Sub ShowPage(page As UserControl)
        panelContent.Controls.Clear()
        page.Dock = DockStyle.Fill
        panelContent.Controls.Add(page)
    End Sub

    Private Sub btnDataBuku_Click(sender As Object, e As EventArgs) Handles btnDataBuku.Click
        ShowPage(New DataBukuPage())
    End Sub

    Private Sub btnDataAnggota_Click(sender As Object, e As EventArgs) Handles btnDataAnggota.Click
        ShowPage(New DataAnggotaPage())
    End Sub

    Private Sub btnDataPinjaman_Click(sender As Object, e As EventArgs) Handles btnDataPinjaman.Click
        ShowPage(New DataPinjamanPage())
    End Sub

    Private Sub btnDataPengembalian_Click(sender As Object, e As EventArgs) Handles btnDataPengembalian.Click
        ShowPage(New DataPengembalianPage())
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        ShowPage(New LaporanPage())
    End Sub

    Private Sub MainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowPage(New DataBukuPage())
    End Sub
End Class 