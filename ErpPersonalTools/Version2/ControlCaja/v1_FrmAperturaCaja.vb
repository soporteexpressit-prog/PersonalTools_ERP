Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FrmAperturaCaja

    Private Sub FReg_Caja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        basicas.ListarSede(cbxsede)
        basicas.ListarTipoCambio(cbxtipocambio)
        txt_glosa.Focus()
    End Sub
    Sub ObtenerSaldo()
        txtsaldoanterior.Text = basicas.ObtenerSaldoAnteriorCaja(cbxtipocambio.ActiveRow.Cells(0).Value.ToString).ToString
    End Sub
    Sub AperturarCaja()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario With {
            .Codsede = cbxsede.Value,
            .Total = txtmonto.Text,
            .Observacion = txt_glosa.Text,
            .DNIUsuario = FI_DniUsuario,
            .Saldoanterior = txtsaldoanterior.Text,
            .CodTipoCambio = cbxtipocambio.ActiveRow.Cells(0).Value.ToString
        }
        Dim MensajeBgWk As String = la.Cn_AperturaCaja(obj)
        If (obj.Codreturn = 0) Then
            msj_ok(MensajeBgWk)
            Dispose()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private Sub cbxtipocambio_ValueChanged_1(sender As Object, e As EventArgs) Handles cbxtipocambio.ValueChanged
        Try
            With cbxtipocambio.ActiveRow
                txttipocambio.Text = .Cells(2).Value
                ObtenerSaldo()
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    'Sub Obtene

    Private Sub txtmonto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtmonto.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub ToolStripGuardar_Click(sender As Object, e As EventArgs) Handles ToolStripGuardar.Click
        If (CDec(txtmonto.Text) = 0 OrElse txtmonto.Text.Length = 0) Then
            msj_advert("Ingrese Monto PorFavor")
            txtmonto.Select()
            txtmonto.Focus()
        ElseIf (txt_glosa.Text.Length = 0) Then
            msj_advert("Ingrese una Observación")
            txt_glosa.Select()
            txt_glosa.Focus()
        Else
            AperturarCaja()
        End If
        'End If
        'basicas.Obtener_Valores_x_Usuario()
    End Sub

    Private Sub bSalir_Click(sender As Object, e As EventArgs) Handles bSalir.Click
        Dispose()
    End Sub
End Class