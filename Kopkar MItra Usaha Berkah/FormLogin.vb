Imports System.Data.SqlClient
Public Class FormLogin

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        Dim drLogin As SqlDataReader
        Dim CMDLogin As SqlCommand
        Dim SQL As String
        Koneksi.konekDB()
        SQL = "SELECT * FROM tblogin " _
        + "WHERE username = '" & txtusername.Text & "' " _
        + "And password= '" & txtpassword.Text & "'"
        CMDLogin = New SqlCommand
        CMDLogin.CommandType = CommandType.Text
        CMDLogin.Connection = konek
        CMDLogin.CommandText = SQL

        drLogin = CMDLogin.ExecuteReader()
        If drLogin.HasRows Then
            txtusername.Text = ""
            txtpassword.Text = ""
            MenuUtama.Show()

            'disini
        Else
            MsgBox("Nama User atau Password salah",
                   +vbCritical, "Password Salah")
        End If
        konek.Close()
        CMDLogin.Dispose()
        drLogin.Close()
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Dim konfirmasi As String
        konfirmasi = MsgBox(" Anda yakin mau keluar ?", vbQuestion + vbYesNo, "Konfirmasi")
        If konfirmasi = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub FormLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Koneksi.konekDB() ' Memanggil fungsi untuk terhubung ke database

        Dim simpan As String = "insert into [tblogin] (username, password) values (@nama, @namalengkap)"
        Dim Cmd As New SqlCommand(simpan, Koneksi.konek)
        Cmd.Parameters.AddWithValue("@nama", txtusername.Text)
        Cmd.Parameters.AddWithValue("@namalengkap", txtpassword.Text)
        Cmd.ExecuteNonQuery()
        Koneksi.tutupDB()
        ' Menutup koneksi setelah selesai

        txtpassword.Clear()
        txtusername.Clear()


        MsgBox("Data tersimpan ")
    End Sub
End Class
