Imports System.Data
Imports System.Data.SqlClient

Public Class FormPenjualan
    Dim Conn As SqlConnection
    Dim Da As SqlDataAdapter
    Dim Ds As DataSet
    Dim Cmd As SqlCommand
    Dim Cmd1 As SqlCommand
    Dim RD As SqlDataReader
    Dim LokasiDB As String
    Dim saldoawal As Single
    Dim total As Single
    Dim saldoakhir As Single
    Dim jumlah As Single
    Dim jmlbeli As Single
    Dim harga As Single
    Dim stokawal As Single
    Dim stokakhir As Single
    Dim jumlahbeli As Single
    Sub Koneksi()
        LokasiDB = "Data Source=DESKTOP-06V66NJ\SQLEXPRESS;" _
            + "Initial Catalog=dbkopkar;Integrated Security=True"
        Conn = New SqlConnection(LokasiDB)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub
    Sub kasir()
        Koneksi()
        Da = New SqlDataAdapter("Select * from tbkasir", Conn)
        Dim dt As New DataTable
        Try
            Da.Fill(dt)
            ComboBox1.DataSource = dt
            ComboBox1.ValueMember = "idkasir"
            ComboBox1.DisplayMember = "idkasir"
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        TextBox1.Focus()
    End Sub

    Sub otomasinumber()
        Cmd = New SqlCommand("Select nonota From tbnota order by nonota desc", Conn)
        RD = Cmd.ExecuteReader
        RD.Read()
        If RD.HasRows Then
            TextBox1.Text = Val(Microsoft.VisualBasic.Mid(RD.Item("nonota"), 6, 5)) + 1
            If Len(TextBox1.Text) = 1 Then
                TextBox1.Text = "100000" & TextBox1.Text & ""
            ElseIf Len(TextBox1.Text) = 2 Then
                TextBox1.Text = "10000" & TextBox1.Text & ""
            ElseIf Len(TextBox1.Text) = 3 Then
                TextBox1.Text = "1000" & TextBox1.Text & ""
            ElseIf Len(TextBox1.Text) = 4 Then
                TextBox1.Text = "100" & TextBox1.Text & ""
            ElseIf Len(TextBox1.Text) = 5 Then
                TextBox1.Text = "10" & TextBox1.Text & ""
            End If

        Else
            TextBox1.Text = "100000" + "1"
        End If
    End Sub
    Sub hitungtotal()
        jmlbeli = txtjmlbeli.Text
        harga = txtharga.Text
        jumlah = jmlbeli * harga
        total = jumlah + total
        txttotal.Text = total

    End Sub
    Sub hitungsaldo()
        saldoawal = txtsaldoawal.Text
        total = txttotal.Text
        saldoakhir = saldoawal - total
        txtsaldoakhir.Text = saldoakhir
        TextBox2.Text = txtsaldoakhir.Text
    End Sub
    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from tbtempisinota", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "tbtempisinota")
        DataGridView1.DataSource = (Ds.Tables("tbtempisinota"))

    End Sub
    Sub hitungjumlah()
        jmlbeli = txtjmlbeli.Text
        harga = txtharga.Text
        jumlah = jmlbeli * harga
    End Sub
    Sub bersihgridview()
        Call Koneksi()
        Dim hapus As String = "delete From tbtempisinota"
        Cmd = New SqlCommand(hapus, Conn)
        Cmd.ExecuteNonQuery()
        Call KondisiAwal()
    End Sub
    Sub printnota()

        nota.Show()
        nota.MdiParent = MenuUtama
    End Sub
    Private Sub FormPenjualan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Label18.Text = TimeOfDay
        Label17.Text = FormatDateTime(Now, DateFormat.LongDate)
        Call kasir()
        Call otomasinumber()
        Call KondisiAwal()
    End Sub
    Sub bersihlayar()
        txtidemoney.Text = ""
        txtnamapelanggan.Text = ""
        txtsaldoakhir.Text = ""
        txtsaldoawal.Text = ""
        txttotal.Text = ""
        TextBox2.Text = ""
    End Sub
  
    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label18.Text = TimeOfDay
        Label17.Text = FormatDateTime(Now, DateFormat.LongDate)
    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            If ComboBox1.Text = "" Then
                MsgBox("Silahkan masukan id kasir ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From tbkasir  where idkasir ='" & ComboBox1.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id kasir Tidak Ada, Silahkan coba lagi!")
                    TextBox1.Focus()
                Else

                    txtnamakasir.Text = RD.Item("nama")
                    ComboBox1.Text = RD.Item("idkasir")
                    ComboBox1.Enabled = False
                    txtidemoney.Enabled = True
                End If
            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        ComboBox1.Enabled = True
    End Sub

    Private Sub txtidemoney_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtidemoney.KeyPress
        If e.KeyChar = Chr(13) Then
            If txtidemoney.Text = "" Then
                MsgBox("Silahkan masukan id EMONEY ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From vemoney  where idemoney ='" & txtidemoney.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id emoney Tidak Ada, Silahkan coba lagi!")
                    TextBox1.Focus()
                Else
                    txtnamapelanggan.Text = RD.Item("nama")
                    TextBox2.Text = RD.Item("saldo")
                    txtsaldoawal.Text = RD.Item("saldo")
                    lblstatus.Text = RD.Item("status")
                    txtidbarang.Enabled = True
                    txttotal.Text = "0"
                    Call hitungsaldo()

                    TextBox2.Text = Format(Val(TextBox2.Text), "Rp,###,###.#0")
                    If lblstatus.Text = "ON" Then
                        txtidbarang.Enabled = True
                        Button2.Enabled = True
                        Button1.Enabled = True
                    Else

                        txtidbarang.Enabled = False
                        txtjmlbeli.Enabled = False
                        Button1.Enabled = False
                        Button2.Enabled = False
                    End If
                    txtidbarang.Focus()

                End If

            End If
        End If
    End Sub

    Private Sub txtidbarang_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtidbarang.KeyPress
        If e.KeyChar = Chr(13) Then
            If txtidbarang.Text = "" Then
                MsgBox("Silahkan masukan id barang ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From tbbarang  where idbarang ='" & txtidbarang.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id barang Tidak Ada, Silahkan coba lagi!")
                    txtidbarang.Focus()
                Else
                    txtnamabarang.Text = RD.Item("nama")
                    txtharga.Text = RD.Item("harga")
                    lblstok.Text = RD.Item("stok")
                    txtjmlbeli.Text = "1"
                    txtjmlbeli.Enabled = True
                    txtjmlbeli.Focus()

                End If
            End If
        End If
    End Sub

    Private Sub txtjmlbeli_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtjmlbeli.KeyPress
        If e.KeyChar = Chr(13) Then
            If TextBox1.Text = "" Or txtjmlbeli.Text = "" Then
                MsgBox("Silahkan Isi Semua Form")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From tbtempisinota  where idbarang='" & TextBox1.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If RD.HasRows = TextBox1.Text Then
                    MsgBox("Id barang sudah ada")
                    TextBox1.Focus()
                Else
                    Call Koneksi()
                    Call hitungjumlah()
                    Dim simpan As String = "insert into tbtempisinota values ('" & txtidbarang.Text & "','" & txtnamabarang.Text & "','" & txtharga.Text & "','" & txtjmlbeli.Text & "','" & jumlah & "' )"
                    Cmd = New SqlCommand(simpan, Conn)
                    Cmd.ExecuteNonQuery()
                    Call Koneksi()
                    Call hitungjumlah()
                    Dim simpa As String = "insert into tbisinota values ('" & TextBox1.Text & "','" & txtidbarang.Text & "','" & txtharga.Text & "','" & txtjmlbeli.Text & "','" & jumlah & "' )"
                    Cmd = New SqlCommand(simpa, Conn)
                    Cmd.ExecuteNonQuery()
                    MsgBox("Input data berhasil")
                    jumlahbeli = txtjmlbeli.Text
                    stokawal = lblstok.Text
                    stokakhir = stokawal - jumlahbeli
                    Dim edit As String = "update tbbarang set stok='" & stokakhir & "'where idbarang='" & txtidbarang.Text & "'"
                    Cmd1 = New SqlCommand(edit, Conn)
                    Cmd1.ExecuteNonQuery()
                    Call hitungtotal()
                    Call hitungsaldo()
                    Call KondisiAwal()
                    TextBox2.Text = Format(Val(TextBox2.Text), "Rp,###,###.#0")
                    txtidbarang.Text = ""
                    txtnamabarang.Text = ""
                    txtharga.Text = ""
                    txtjmlbeli.Text = ""
                    lblstok.Text = ""
                    txtidbarang.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Or txtjmlbeli.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbtempisinota  where idbarang='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id barang sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Call hitungjumlah()
                Dim simpan As String = "insert into tbtempisinota values ('" & txtidbarang.Text & "','" & txtnamabarang.Text & "','" & txtharga.Text & "','" & txtjmlbeli.Text & "','" & jumlah & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                Call Koneksi()
                Call hitungjumlah()
                Dim simpa As String = "insert into tbisinota values ('" & TextBox1.Text & "','" & txtidbarang.Text & "','" & txtharga.Text & "','" & txtjmlbeli.Text & "','" & jumlah & "' )"
                Cmd = New SqlCommand(simpa, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                jumlahbeli = txtjmlbeli.Text
                stokawal = lblstok.Text
                stokakhir = stokawal - jumlahbeli
                Dim edit As String = "update tbbarang set stok='" & stokakhir & "'where idbarang='" & txtidbarang.Text & "'"
                Cmd1 = New SqlCommand(edit, Conn)
                Cmd1.ExecuteNonQuery()
                Call hitungtotal()
                Call hitungsaldo()
                Call KondisiAwal()
                TextBox2.Text = Format(Val(TextBox2.Text), "Rp,###,###.#0")
                txtidbarang.Text = ""
                txtnamabarang.Text = ""
                txtharga.Text = ""
                txtjmlbeli.Text = ""
                lblstok.Text = ""
                txtidbarang.Focus()
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or ComboBox1.Text = "" Or txtidemoney.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbnota  where nonota='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            If RD.HasRows = TextBox1.Text Then
                MsgBox("Id barang sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbnota values ('" & TextBox1.Text & "','" & txtidemoney.Text & "','" & ComboBox1.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "','" & Label18.Text & "','" & txtsaldoawal.Text & "','" & txtsaldoakhir.Text & "','" & txttotal.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                Call Koneksi()
                Dim edit As String = "update tbemoney set saldo='" & txtsaldoakhir.Text & "'where idemoney='" & txtidemoney.Text & "'"
                Cmd1 = New SqlCommand(edit, Conn)
                Cmd1.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call bersihlayar()
                Call bersihgridview()
                Call KondisiAwal()
                txtidemoney.Focus()
                Call printnota()

                nota.Show()
                Call otomasinumber()
            End If
        End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call bersihgridview()
        Call bersihlayar()
        txtidbarang.Text = ""
        txtnamabarang.Text = ""
        txtharga.Text = ""
        txtjmlbeli.Text = ""
        lblstok.Text = ""
        lblstatus.Text = ""
        TextBox2.Text = ""
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        FormLaporanPenjualan.Show()
        FormLaporanPenjualan.MdiParent = MenuUtama
    End Sub
End Class