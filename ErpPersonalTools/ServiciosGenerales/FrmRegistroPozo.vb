Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmRegistroPozo
    Public codigo As Integer = 0
    Dim cn_valvulas As New CnValvulas
    Public semana As Integer
    Public pozo As Integer
    Public año As Integer
    Public eliminar As Integer
    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub


    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoRegPozos With {
            .Cod = codigo,
            .V2 = txtv2.Text,
            .V3 = txtv3.Text,
            .V4 = txtv4.Text,
            .V5 = txtv5.Text,
            .V6 = txtv6.Text,
            .V7 = txtv7.Text,
            .V8 = txtv8.Text,
            .V9 = txtv9.Text,
            .V10 = txtv10.Text,
            .V11 = txtv11.Text,
            .Codpozo = cbxpozo.Value,
            .Semana = cbxsemana.SelectedValue,
            .Anio = cbxaño.SelectedValue,
            .Eliminar = eliminar
        }
        Dim MensajeBgWk As String = la.Cn_ControlRegPozos(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            If (codigo <> 0) Then
                Close()
            Else
                If MsgBox("¿Desea Continuar Registrando ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    txtv2.Text = "0"
                    txtv3.Text = "0"
                    txtv4.Text = "0"
                    txtv5.Text = "0"
                    txtv6.Text = "0"
                    txtv7.Text = "0"
                    txtv8.Text = "0"
                    txtv9.Text = "0"
                    txtv10.Text = "0"
                    txtv11.Text = "0"
                Else
                    Close()
                End If
            End If
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (txtv2.Text.Length = 0) Then
                msj_advert("PROFUNDIDAD no Válida")
                txtv2.Select()
                Return
            End If
            If (txtv3.Text.Length = 0) Then
                msj_advert("NIVEL ESTATICO no Válida")
                txtv3.Select()
                Return
            End If
            If (txtv4.Text.Length = 0) Then
                msj_advert("NIVEL DINAMICO no Válida")
                txtv4.Select()
                Return
            End If
            If (txtv5.Text.Length = 0) Then
                msj_advert("CAUDAL  L/S  no Válida")
                txtv5.Select()
                Return
            End If
            If (txtv6.Text.Length = 0) Then
                msj_advert("CE (MMHOS) no Válida")
                txtv6.Select()
                Return
            End If
            If (txtv7.Text.Length = 0) Then
                msj_advert("PH no Válida")
                txtv7.Select()
                Return
            End If
            If (txtv8.Text.Length = 0) Then
                msj_advert("ARENA (PPM) no Válida")
                txtv8.Select()
                Return
            End If
            If (txtv9.Text.Length = 0) Then
                msj_advert("LECTURA INICIO no Válida")
                txtv9.Select()
                Return
            End If
            If (txtv10.Text.Length = 0) Then
                msj_advert("LECTURA FINAL no Válida")
                txtv10.Select()
                Return
            End If
            If (txtv11.Text.Length = 0) Then
                msj_advert("TOTAL M3 no Válida")
                txtv11.Select()
                Return
            End If
            Guardar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub listar_año_y_semana()
        With cbxaño
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(0)
            .DisplayMember = "año"
            .ValueMember = "año"
        End With
        With cbxsemana
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(1)
            .DisplayMember = "semana"
            .ValueMember = "semana"
        End With
    End Sub
    Sub listar_pozos()
        With cbxpozo
            .DataSource = cn_valvulas.Cn_ConsultarPozos()
            .DisplayMember = "Descripcion"
            .ValueMember = "CodPozo"
            .Value = 1
        End With
    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listar_pozos()
        listar_año_y_semana()
        If (codigo <> 0) Then
            cbxaño.Text = año
            cbxsemana.Text = semana
            cbxpozo.Value = pozo
        End If
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub cbxcultivo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxpozo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 250
                .Columns(2).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TextBox7_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtv4.KeyPress, txtv3.KeyPress, txtv2.KeyPress, txtv11.KeyPress, txtv7.KeyPress, txtv6.KeyPress, txtv9.KeyPress, txtv8.KeyPress, txtv10.KeyPress, txtv5.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Sub total_kw()
        Try
            Dim im1 As Decimal = 0
            Dim im2 As Decimal = 0
            If (txtv9.Text.Length = 0) Then
                im1 = 0
            Else
                im1 = txtv9.Text
            End If
            If (txtv10.Text.Length = 0) Then
                im2 = 0
            Else
                im2 = txtv10.Text
            End If
            txtv11.Text = im2 - im1
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtv9_TextChanged(sender As Object, e As EventArgs) Handles txtv9.TextChanged
        total_kw()
    End Sub

    Private Sub txtv10_TextChanged(sender As Object, e As EventArgs) Handles txtv10.TextChanged
        total_kw()
    End Sub

    Private Sub cbxpozo_RowSelected(sender As Object, e As RowSelectedEventArgs) Handles cbxpozo.RowSelected
        txtv2.Text = cbxpozo.ActiveRow.Cells(2).Value.ToString
    End Sub
End Class