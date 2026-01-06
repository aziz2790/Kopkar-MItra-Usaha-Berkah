Imports System.Data.SqlClient
Public Class FormDataEmoney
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
        ComboBox2.Text = ""
        TextBox4.Text = ""
        ComboBox1.Text = ""
    End Sub
    Sub tutup()
        TextBox2.Enabled = False
        ComboBox1.Enabled = False
        ComboBox2.Enabled = False
        TextBox4.Enabled = False
        TextBox1.Focus()
    End Sub
    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from vemoney", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "vemoney")
        DataGridView1.DataSource = (Ds.Tables("vemoney"))

        Da = New SqlDataAdapter("Select * from tbpelanggan", Conn)
        Dim dt As New DataTable
        Try
            Da.Fill(dt)
            ComboBox1.DataSource = dt
            ComboBox1.ValueMember = "idpelanggan"
            ComboBox1.DisplayMember = "idpelanggan"
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        TextBox1.Focus()
    End Sub


    Private Sub FormDataEmoney_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        KondisiAwal()
        tutup()

    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            If ComboBox1.Text = "" Then
                MsgBox("Silahkan masukan id pelanggan ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From tbpelanggan  where idpelanggan ='" & ComboBox1.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id barang Tidak Ada, Silahkan coba lagi!")
                    TextBox1.Focus()
                Else

                    TextBox4.Text = RD.Item("nama")
                    ComboBox1.Text = RD.Item("idpelanggan")

                    ComboBox2.Focus()

                End If
            End If
        End If
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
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
                ComboBox1.Text = RD.Item("idpelanggan")
                TextBox4.Text = RD.Item("nama")
                TextBox2.Text = RD.Item("saldo")
                ComboBox2.Text = RD.Item("status")
                ComboBox1.Enabled = True
                ComboBox2.Enabled = True
                TextBox1.Focus()

            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox4.Text = "" Or ComboBox1.Text = "" Or ComboBox2.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbemoney  where idemoney='" & TextBox1.Text & "'", Conn)
            Cmd = New SqlCommand("Select * From tbemoney  where idpelanggan='" & ComboBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id emoney atau id pelanggan sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbemoney values ('" & TextBox1.Text & "','" & ComboBox1.Text & "','" & TextBox2.Text & "','" & ComboBox2.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call KondisiAwal()
                Call Bersih()
                TextBox1.Focus()
            End If
        End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan Cari id emoney yang akan di Hapus ")
        Else
            If MessageBox.Show("Yakin akan dihapus..?", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim CMD As SqlCommand
                Dim hapus As String = "delete From tbemoney  where idemoney='" & TextBox1.Text & "'"
                CMD = New SqlCommand(hapus, Conn)
                CMD.ExecuteNonQuery()
                MsgBox("Data Berhasil diHapus")
                Call KondisiAwal()
                Call Bersih()
            End If
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Bersih()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan cari id emoney yang akan di Edit ")
        Else
            Call Koneksi()
            Dim edit As String = "update tbemoney set idpelanggan ='" & ComboBox1.Text & "',saldo='" & TextBox2.Text & "',status='" & ComboBox2.Text & "'where idemoney='" & TextBox1.Text & "'"
            Cmd = New SqlCommand(edit, Conn)
            Cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diUpdate")
            Call KondisiAwal()
            Call Bersih()
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        TextBox2.Text = "0"
        ComboBox1.Enabled = True
        ComboBox2.Enabled = True
        TextBox1.Focus()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        LaporanDataEmoney.Show()
    End Sub
End Class