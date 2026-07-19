Imports System.Data
Imports MySql.Data.MySqlClient

Public Class DataPengembalian
    Private Sub ShowData()
        DA = New MySqlDataAdapter("SELECT * FROM Pengembalian", Conn)
        DS = New DataSet()
        DA.Fill(DS, "Pengembalian")
        dgvDataPengembalian.DataSource = DS.Tables("Pengembalian")
    End Sub

    Private Sub DataPengembalian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowData()
    End Sub

    Private Sub dgvDataPengembalian_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataPengembalian.CellClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvDataPengembalian.Rows(e.RowIndex)
            txtNoKembali.Text = selectedRow.Cells(0).Value.ToString()
            txtNoPinjam.Text = selectedRow.Cells(1).Value.ToString()
            dtpTglPinjam.Value = CDate(selectedRow.Cells(2).Value)
            dtpTglKembali.Value = CDate(selectedRow.Cells(3).Value)
            txtLama.Text = selectedRow.Cells(4).Value.ToString()
            txtLambat.Text = selectedRow.Cells(5).Value.ToString()
            txtDenda.Text = selectedRow.Cells(6).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        txtNoKembali.Clear()
        txtNoPinjam.Clear()
        dtpTglPinjam.Value = Date.Now
        dtpTglKembali.Value = Date.Now
        txtLama.Clear()
        txtLambat.Clear()
        txtDenda.Clear()
        txtNoKembali.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        CMD = New MySqlCommand("INSERT INTO Pengembalian (NO_KEMBALI, NO_PINJAM, TGL_PINJAM, TGL_KEMBALI, LAMA, LAMBAT, DENDA) VALUES (@no_k, @no_p, @tgl_p, @tgl_k, @lama, @lambat, @denda)", Conn)
        CMD.Parameters.AddWithValue("@no_k", txtNoKembali.Text)
        CMD.Parameters.AddWithValue("@no_p", txtNoPinjam.Text)
        CMD.Parameters.AddWithValue("@tgl_p", dtpTglPinjam.Value)
        CMD.Parameters.AddWithValue("@tgl_k", dtpTglKembali.Value)
        CMD.Parameters.AddWithValue("@lama", Integer.Parse(txtLama.Text))
        CMD.Parameters.AddWithValue("@lambat", Integer.Parse(txtLambat.Text))
        CMD.Parameters.AddWithValue("@denda", Decimal.Parse(txtDenda.Text))
        CMD.ExecuteNonQuery()
        ShowData()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvDataPengembalian.SelectedRows.Count > 0 Then
            CMD = New MySqlCommand("UPDATE Pengembalian SET NO_PINJAM = @no_p, TGL_PINJAM = @tgl_p, TGL_KEMBALI = @tgl_k, LAMA = @lama, LAMBAT = @lambat, DENDA = @denda WHERE NO_KEMBALI = @no_k", Conn)
            CMD.Parameters.AddWithValue("@no_p", txtNoPinjam.Text)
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

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvDataPengembalian.SelectedRows.Count > 0 Then
            CMD = New MySqlCommand("DELETE FROM Pengembalian WHERE NO_KEMBALI = @no_k", Conn)
            CMD.Parameters.AddWithValue("@no_k", txtNoKembali.Text)
            CMD.ExecuteNonQuery()
            ShowData()
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class 