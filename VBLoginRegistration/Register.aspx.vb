Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Register
    Inherits System.Web.UI.Page

    Protected Sub btnRegister_Click(sender As Object, e As EventArgs)
        Dim conStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString
        Using con As New MySqlConnection(conStr)
            Try
                con.Open()
                Dim query As String = "INSERT INTO users (fullname, username, password) VALUES (@fullname, @username, @password)"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@fullname", txtFullname.Text)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                    cmd.ExecuteNonQuery()
                End Using
                lblMessage.ForeColor = Drawing.Color.Green
                lblMessage.Text = "Registration successful! Go to Login page."
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            End Try
        End Using
    End Sub

    Protected Sub btnGoLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Response.Redirect("login.aspx")
    End Sub
End Class
