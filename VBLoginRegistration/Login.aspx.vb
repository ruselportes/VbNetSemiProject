Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim conStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString
        Using con As New MySqlConnection(conStr)
            Try
                con.Open()
                Dim query As String = "SELECT * FROM users WHERE username=@username AND password=@password"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.HasRows Then
                            lblMessage.ForeColor = Drawing.Color.Green
                            lblMessage.Text = "Login successful!"
                            reader.Read()
                            ' ✅ Save username to session
                            Session("username") = reader("username").ToString()

                            ' Redirect to home
                            Response.Redirect("Home.aspx")

                        Else
                            lblMessage.Text = "Invalid username or password."
                        End If
                    End Using
                End Using
            Catch ex As Exception
                lblMessage.Text = "Error: " & ex.Message
            End Try
        End Using
    End Sub

    Protected Sub btnRegistration_Click(sender As Object, e As EventArgs) Handles btnRegistration.Click
        Response.Redirect("Register.aspx")
    End Sub
End Class
