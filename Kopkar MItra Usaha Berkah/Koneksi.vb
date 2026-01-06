Imports System.Data.SqlClient

Module Koneksi
    Public konek As SqlConnection

    Sub konekDB()
        Try
            konek = New SqlConnection("Data Source=DESKTOP-06V66NJ\SQLEXPRESS;Initial Catalog=dbkopkar;Integrated Security=True")
            konek.Open()
            MsgBox("Koneksi ke database berhasil.")
        Catch ex As Exception
            MsgBox("Koneksi ke database bermasalah, periksa koneksi jaringan Anda: " & ex.Message)
        End Try
    End Sub

    Sub tutupDB()
        Try
            If konek IsNot Nothing AndAlso konek.State = ConnectionState.Open Then
                konek.Close()
            End If
        Catch ex As Exception
            MsgBox("Menutup koneksi bermasalah: " & ex.Message)
        End Try
    End Sub
End Module
