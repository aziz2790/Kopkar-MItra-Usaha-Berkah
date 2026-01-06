Imports System.Data.SqlClient
Public Class FormDataPelanggan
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
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
    End Sub

    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from tbpelanggan", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "tbpelanggan")
        DataGridView1.DataSource = (Ds.Tables("tbpelanggan"))
        Call tutptxt()
    End Sub
    Sub bukatxtbox()
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox5.Enabled = True
        TextBox6.Enabled = True
        TextBox7.Enabled = True
    End Sub
   
    Sub tutptxt()
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        TextBox5.Enabled = False
        TextBox6.Enabled = False
        TextBox7.Enabled = False
    End Sub
    Private Sub FormDataPelanggan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call KondisiAwal()

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Call bukatxtbox()
        TextBox1.Enabled = True
        Button2.Enabled = True
        Button4.Enabled = True
        Button6.Enabled = True


        TextBox1.Focus()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbpelanggan  where idpelanggan ='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id pelanggan sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbpelanggan values ('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "','" & TextBox5.Text & "','" & TextBox6.Text & "','" & TextBox7.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call Bersih()
                Call KondisiAwal()
                Button1.Focus()
            End If
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call KondisiAwal()
        Call Bersih()

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan Cari id pelanggan yang akan di Hapus ")
        Else
            If MessageBox.Show("Yakin akan dihapus..?", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim CMD As SqlCommand
                Dim hapus As String = "delete From tbpelanggan  where idpelanggan ='" & TextBox1.Text & "'"
                CMD = New SqlCommand(hapus, Conn)
                CMD.ExecuteNonQuery()
                MsgBox("Data Berhasil diHapus")
                Call KondisiAwal()
                Call Bersih()
            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan masukan id Pelanggan ")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbpelanggan  where idpelanggan ='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If Not RD.HasRows Then
                MsgBox("id pelanggan Tidak Ada, Silahkan coba lagi!")
                TextBox1.Focus()
            Else
                TextBox2.Text = RD.Item("noanggota")
                TextBox3.Text = RD.Item("nama")
                TextBox4.Text = RD.Item("tempatlahir")
                DateTimePicker1.Text = RD.Item("tgllahir")
                TextBox5.Text = RD.Item("nohp")
                TextBox6.Text = RD.Item("alamat")
                TextBox7.Text = RD.Item("email")
                Call bukatxtbox()
                TextBox2.Focus()

            End If
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan cari id pelanggan yang akan di Edit ")
        Else
            Call Koneksi()
            Dim edit As String = "update tbpelanggan set noanggota ='" & TextBox2.Text & "',nama='" & TextBox3.Text & "',tempatlahir='" & TextBox4.Text & "',tgllahir='" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "',nohp='" & TextBox5.Text & "',alamat='" & TextBox6.Text & "',email='" & TextBox7.Text & "'where idpelanggan='" & TextBox1.Text & "'"
            Cmd = New SqlCommand(edit, Conn)
            Cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diUpdate")
            Call KondisiAwal()
            Call Bersih()
        End If
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        LaporanDataPelanggan.Show()

    End Sub

   
End Class