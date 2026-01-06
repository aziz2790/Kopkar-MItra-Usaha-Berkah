Imports System.Data.SqlClient

Public Class FormLaporanTopup
    Dim Conn As SqlConnection
    Dim Da As SqlDataAdapter
    Dim Ds As DataSet
    Dim Cmd As SqlCommand
    Dim RD As SqlDataReader
    Dim LokasiDB As String
    Sub Koneksi()
        LokasiDB = "Data Source=localhost;" _
            + "Initial Catalog=dbkopkar;Integrated Security=True"
        Conn = New SqlConnection(LokasiDB)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
       
        LaporanTopUp.Show()
    End Sub


    Private Sub FormLaporanTopup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            If TextBox1.Text = "" Then
                MsgBox("Silahkan masukan id emoney ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From vemoney  where idemoney ='" & TextBox1.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id emoney Tidak Ada, Silahkan coba lagi!")
                    TextBox1.Focus()
                Else
                    TextBox2.Text = RD.Item("idpelanggan")
                    TextBox3.Text = RD.Item("nama")
                    Button2.Focus()

                End If
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        LaporanTopUppelanggan.Show()

    End Sub
End Class