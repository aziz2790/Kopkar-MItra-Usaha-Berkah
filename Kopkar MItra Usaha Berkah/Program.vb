Imports System.Data.SqlClient

Module Program
    Sub Main()
        Koneksi.konekDB()

        Try
            If Koneksi.konek IsNot Nothing AndAlso Koneksi.konek.State = ConnectionState.Open Then
                Console.WriteLine("Koneksi berhasil!")
            Else
                Console.WriteLine("Koneksi gagal!")
            End If
        Catch ex As Exception
            Console.WriteLine("Terjadi kesalahan: " & ex.Message)
        Finally
            Koneksi.tutupDB()
        End Try

        Console.ReadLine()
    End Sub
End Module
