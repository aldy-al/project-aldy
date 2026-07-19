Imports MySql.Data.MySqlClient

Module DatabaseModule
    Public Conn As MySqlConnection
    Public DA As MySqlDataAdapter
    Public DS As DataSet
    Public CMD As MySqlCommand
    Public RD As MySqlDataReader

    Public Sub Connect()
        Try
            Dim connStr As String = "Server=127.0.0.1;Port=3306;Database=db_perpustakaan;Uid=root;Pwd=;Protocol=tcp;"
            Conn = New MySqlConnection(connStr)
            If Conn.State = ConnectionState.Closed Then
                Conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Tidak dapat terhubung ke database MySQL." & vbCrLf & "Pesan Error: " & ex.Message, "Koneksi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module 