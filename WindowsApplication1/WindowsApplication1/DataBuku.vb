Imports System.Data
Imports MySql.Data.MySqlClient

Public Class DataBuku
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

    Private Sub DataBuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowData()
    End Sub

    Private Sub dgvDataBuku_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataBuku.CellClick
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

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        txtKdJudul.Clear()
        txtJudulBuku.Clear()
        txtPengarang.Clear()
        txtThTerbit.Clear()
        txtIsbn.Clear()
        txtStok.Clear()
        txtKdJudul.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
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

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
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

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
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

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class 