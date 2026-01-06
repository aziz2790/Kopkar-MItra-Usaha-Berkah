Imports System.Data
Imports System.Data.SqlClient
Public Class FormTopUp
    Dim Conn As SqlConnection
    Dim Da As SqlDataAdapter
    Dim Ds As DataSet
    Dim Cmd As SqlCommand
    Dim Cmd1 As SqlCommand
    Dim RD As SqlDataReader
    Dim LokasiDB As String
    Dim saldoawal As Single
    Dim jmltopup As Single
    Dim hasil As Single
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
    Sub KondisiAwal()
        Koneksi()
        Da = New SqlDataAdapter("Select * from vtopup", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "vtopup")
        DataGridView1.DataSource = (Ds.Tables("vtopup"))

    End Sub
    Sub printnota()

        topupnota.Show()
        topupnota.MdiParent = MenuUtama
    End Sub
    Sub bersih()
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""
        TextBox10.Text = ""

    End Sub
    Sub otomasinumber()
        Cmd = New SqlCommand("Select notopup From tbtopup order by notopup desc", Conn)
        RD = Cmd.ExecuteReader
        RD.Read()
        If RD.HasRows Then
            TextBox1.Text = Val(Microsoft.VisualBasic.Mid(RD.Item("notopup"), 6, 5)) + 1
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


    Private Sub FormTopUp_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call otomasinumber()
        Label13.Text = TimeOfDay
        Label16.Text = FormatDateTime(Now, DateFormat.LongDate)
        Call kasir()


    End Sub

    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        If e.KeyChar = Chr(13) Then
            saldoawal = TextBox3.Text
            jmltopup = TextBox4.Text
            hasil = saldoawal + jmltopup
            TextBox5.Text = hasil
            Button2.Focus()
            If TextBox5.Text > 2000000 Then
                TextBox5.Text = ""
                TextBox4.Focus()
                MsgBox(" Melebihi batas saldo")
            End If
        End If
       
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox1.Text = "" Then
            MsgBox("Silahkan Isi Semua Form")
        Else
            Call Koneksi()
            Cmd = New SqlCommand("Select * From tbtopup  where notopup ='" & TextBox1.Text & "'", Conn)
            RD = Cmd.ExecuteReader
            RD.Read()
            Call Koneksi()
            Dim edit As String = "update tbemoney set saldo='" & TextBox5.Text & "'where idemoney='" & TextBox8.Text & "'"
            Cmd1 = New SqlCommand(edit, Conn)
            Cmd1.ExecuteNonQuery()

            If RD.HasRows = TextBox1.Text Then
                MsgBox("no topup sudah ada")
                TextBox1.Focus()
            Else
                Call Koneksi()
                Dim simpan As String = "insert into tbtopup values ('" & TextBox1.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "','" & Label13.Text & "','" & TextBox8.Text & "','" & ComboBox1.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & TextBox5.Text & "' )"
                Cmd = New SqlCommand(simpan, Conn)
                Cmd.ExecuteNonQuery()
                MsgBox("Input data berhasil")
                Call printnota()
                Call bersih()
                Call KondisiAwal()
                Call otomasinumber()

                TextBox8.Focus()
            End If
        End If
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

                    TextBox7.Text = RD.Item("nama")
                    ComboBox1.Text = RD.Item("idkasir")
                    ComboBox1.Enabled = False
                    TextBox8.Enabled = True
                    TextBox4.Enabled = True
                    TextBox8.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        ComboBox1.Enabled = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label13.Text = TimeOfDay
        Label16.Text = FormatDateTime(Now, DateFormat.LongDate)
    End Sub

    Private Sub TextBox8_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox8.KeyPress
        If e.KeyChar = Chr(13) Then
            If TextBox8.Text = "" Then
                MsgBox("Silahkan masukan id EMONEY ")
            Else
                Call Koneksi()
                Cmd = New SqlCommand("Select * From vemoney  where idemoney ='" & TextBox8.Text & "'", Conn)
                RD = Cmd.ExecuteReader
                RD.Read()
                If Not RD.HasRows Then
                    MsgBox("id emoney Tidak Ada, Silahkan coba lagi!")
                    TextBox1.Focus()
                Else

                    TextBox9.Text = RD.Item("idpelanggan")
                    TextBox10.Text = RD.Item("nama")
                    TextBox3.Text = RD.Item("saldo")
                    TextBox6.Text = RD.Item("status")
                    TextBox2.Text = Label13.Text

                    If TextBox6.Text = "ON" Then
                        TextBox4.Enabled = True
                        Button2.Enabled = True
                    Else
                        TextBox4.Enabled = False
                        Button2.Enabled = False
                    End If
                    TextBox4.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Call bersih()
        TextBox8.Focus()
    End Sub

   

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        FormLaporanTopup.Show()
        FormLaporanTopup.MdiParent = MenuUtama
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
       
        saldoawal = TextBox3.Text
        jmltopup = TextBox4.Text
        hasil = saldoawal + jmltopup
        TextBox5.Text = hasil
        Button2.Focus()
        If TextBox5.Text > 2000000 Then
            TextBox5.Text = ""
            TextBox4.Focus()
            MsgBox(" Melebihi batas saldo")
        End If

    End Sub

  
End Class