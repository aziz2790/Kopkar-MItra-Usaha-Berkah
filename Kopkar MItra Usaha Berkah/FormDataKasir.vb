Imports System.Data.SqlClient
Public Class FormDataKasir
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
        DateTimePicker1.Text = ""
        DateTimePicker1.Text = ""
    End Sub

    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from tbkasir", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "tbkasir")
        DataGridView1.DataSource = (Ds.Tables("tbkasir"))
    End Sub
    Sub tutup()
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        DateTimePicker1.Enabled = False
        DateTimePicker2.Enabled = False
        TextBox1.Focus()
    End Sub
    Private Sub FormDataKasir_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call tutup()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or DateTimePicker1.Text = "" Or DateTimePicker2.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbkasir  where idkasir='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id kasir sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbkasir values ('" & TextBox1.Text & "','" & TextBox2.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "','" & Format(DateTimePicker2.Value, "yyyy-MM-dd") & "','" & TextBox3.Text & "','" & TextBox4.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call Bersih()
                Call KondisiAwal()
                TextBox1.Focus()
            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan masukan id barang ")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbkasir  where idkasir='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If Not RD.HasRows Then
                MsgBox("id kasir Tidak Ada, Silahkan coba lagi!")
                TextBox1.Focus()
            Else
                TextBox2.Text = RD.Item("nama")
                DateTimePicker1.Text = RD.Item("tgllahir")
                DateTimePicker2.Text = RD.Item("tglmasuk")
                TextBox3.Text = RD.Item("nohp")
                TextBox4.Text = RD.Item("Alamat")
                TextBox1.Focus()
                Call KondisiAwal()
                TextBox2.Enabled = False
                TextBox3.Enabled = False
                TextBox4.Enabled = False
            End If
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call KondisiAwal()
        Call Bersih()
        Call tutup()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        DateTimePicker1.Enabled = True
        DateTimePicker2.Enabled = True
        TextBox1.Focus()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan Cari id kasir yang akan di Hapus ")
        Else
            If MessageBox.Show("Yakin akan dihapus..?", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim CMD As SqlCommand
                Dim hapus As String = "delete From tbkasir  where idkasir ='" & TextBox1.Text & "'"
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
            MsgBox("Silahkan cari id kasir yang akan di Edit ")
        Else
            Call Koneksi()
            Dim edit As String = "update tbkasir set nama ='" & TextBox2.Text & "',tgllahir='" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "',tglmasuk='" & Format(DateTimePicker2.Value, "yyyy-MM-dd") & "',nohp='" & TextBox3.Text & "',Alamat='" & TextBox4.Text & "'where idkasir='" & TextBox1.Text & "'"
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

    Private Sub TextBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox3.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        LaporanDataKasir.Show()
    End Sub
End Class