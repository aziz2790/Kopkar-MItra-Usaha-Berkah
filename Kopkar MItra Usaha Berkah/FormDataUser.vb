Imports System.Data.SqlClient
Public Class FormDataUser
    Dim Conn As SqlConnection
    Dim Da As SqlDataAdapter
    Dim Ds As DataSet
    Dim Cmd As SqlCommand
    Dim RD As SqlDataReader
    Dim LokasiDB As String
    Sub Koneksi()
        LokasiDB = "Data Source=DESKTOP-06V66NJ\SQLEXPRESS;" _
            + "Initial Catalog=dbkopkar;Integrated Security=True"
        Conn = New SqlConnection(LokasiDB)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub
    Sub Bersih()
        TextBox1.Text = ""
        TextBox2.Text = ""
    End Sub
    Sub tutup()
        TextBox2.Enabled = False
        TextBox1.Focus()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan masukan user name ")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tblogin  where username='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If Not RD.HasRows Then
                MsgBox("NIM Tidak Ada, Silahkan coba lagi!")
                TextBox1.Focus()
            Else
                TextBox2.Text = RD.Item("password")
                TextBox1.Focus()

            End If
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox2.Enabled = True
        TextBox1.Focus()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
           
            Call Koneksi()
                Dim simpan As String = "insert into tblogin values ('" & TextBox1.Text & "','" & TextBox2.Text & "')"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call Bersih()
                TextBox1.Focus()
            End If

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan cari user name yang akan di Ubah ")
        Else
            Call Koneksi()
            Dim edit As String = "update tblogin set password ='" & TextBox2.Text & "'where username='" & TextBox1.Text & "'"
            Cmd = New SqlCommand(edit, Conn)
            Cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diUpdate")

            Call Bersih()
        End If

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan Cari user name yang akan di Hapus ")
        Else
            If MessageBox.Show("Yakin akan dihapus..?", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim CMD As SqlCommand
                Dim hapus As String = "delete From tblogin  where username ='" & TextBox1.Text & "'"
                CMD = New SqlCommand(hapus, Conn)
                CMD.ExecuteNonQuery()
                MsgBox("Data Berhasil diHapus")

                Call Bersih()
            End If
        End If
    End Sub

    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DbkopkarDataSet.tblogin' table. You can move, or remove it, as needed.

        Call tutup()
    End Sub

End Class