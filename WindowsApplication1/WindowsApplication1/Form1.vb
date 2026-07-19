Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Using CMD As New MySqlCommand("SELECT * FROM Admin WHERE ID = @user AND PASS = @pass", Conn)
            CMD.Parameters.AddWithValue("@user", txtUsername.Text)
            CMD.Parameters.AddWithValue("@pass", txtPassword.Text)
            Using RD As MySqlDataReader = CMD.ExecuteReader()
                If RD.Read() Then
                    MessageBox.Show("Login Successful!")
                    Dim mainMenuForm As New MainMenu()
                    mainMenuForm.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Invalid username or password.")
                End If
            End Using
        End Using
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txtUsername.Clear()
        txtPassword.Clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class
