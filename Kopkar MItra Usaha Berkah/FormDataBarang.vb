Imports System.Data.SqlClient
Public Class FormDataBarang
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
        ComboBox1.Text = ""
        TextBox4.Text = ""
    End Sub

    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from tbbarang", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "tbbarang")
        DataGridView1.DataSource = (Ds.Tables("tbbarang"))
        Call tutup()
        TextBox1.Focus()
    End Sub
    Sub tutup()
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        ComboBox1.Enabled = False
        TextBox4.Enabled = False
        TextBox1.Focus()
    End Sub
    Sub buka()
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        ComboBox1.Enabled = True
        TextBox4.Enabled = True
        TextBox1.Focus()
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox1.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbbarang  where idbarang='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id barang sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbbarang values ('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & ComboBox1.Text & "','" & TextBox4.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call Bersih()
                Call KondisiAwal()
                btntambah.Focus()
            End If
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call tutup()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan Cari id barang yang akan di Hapus ")
        Else
            If MessageBox.Show("Yakin akan dihapus..?", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim CMD As SqlCommand
                Dim hapus As String = "delete From tbbarang  where idbarang='" & TextBox1.Text & "'"
                CMD = New SqlCommand(hapus, Conn)
                CMD.ExecuteNonQuery()
                MsgBox("Data Berhasil diHapus")
                Call KondisiAwal()
                Call Bersih()
            End If
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan cari id barang yang akan di Edit ")
        Else
            Call Koneksi()
            Dim edit As String = "update tbbarang set nama ='" & TextBox2.Text & "',harga='" & TextBox3.Text & "',satuan='" & ComboBox1.Text & "',stok='" & TextBox4.Text & "'where idbarang='" & TextBox1.Text & "'"
            Cmd = New SqlCommand(edit, Conn)
            Cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diUpdate")
            Call KondisiAwal()
            Call Bersih()
        End If
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        TextBox1.MaxLength = 13

    End Sub

    Private Sub TextBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox3.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan masukan id barang ")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbbarang  where idbarang='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If Not RD.HasRows Then
                MsgBox("id barang Tidak Ada, Silahkan coba lagi!")
                TextBox1.Focus()
            Else
                TextBox2.Text = RD.Item("nama")
                TextBox3.Text = RD.Item("harga")
                ComboBox1.Text = RD.Item("satuan")
                TextBox4.Text = RD.Item("stok")
                Call buka()
                TextBox1.Focus()

            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btntambah.Click
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        ComboBox1.Enabled = True
        TextBox4.Enabled = True
        TextBox1.Focus()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call KondisiAwal()
        Call Bersih()
        Call tutup()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        LaporanDataBarang.Show()

    End Sub

   
End Class
