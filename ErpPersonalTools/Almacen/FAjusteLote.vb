Imports CapaNegocio

Public Class FAjusteLote
    Public codprod As String = ""
    Public undmedida As String = ""
    Public categoria As String = ""
    Public codlote As Integer = 0


    Private Sub txtcantidad_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtcantidad.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (txtcantidad.Text.Length = 0) Then
                msj_advert("Ingrese una Cantidad")
                Return
            ElseIf (CDec(txtcantidad.Text) = 0) Then
                msj_advert("Ingrese una Cantidad")
                Return
            Else
                Dim cn As New CnIncidencia
                Dim msm As String = ""
                msm = cn.Cn_GuardarAjusteLote(IIf(rbtpositivo.Checked, "I", "S"), codprod, codlote, txtcantidad.Text, undmedida, IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS"), FI_DniUsuario, categoria)
                If (msm = "OK") Then
                    msj_ok("REGISTRADO CORRECTAMENTE")
                    Dispose()
                Else
                    msj_advert(msm)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dispose()
    End Sub

    Private Sub ButtonX2_Click(sender As Object, e As EventArgs) Handles ButtonX2.Click
        Try
            Dim cn As New CnIncidencia
            Dim msm As String = ""
            msm = cn.Cn_GuardarNuevaFechaLote(codlote, dtfecha_vencimiento.Value)
            If (msm = "OK") Then
                msj_ok("REGISTRADO CORRECTAMENTE")
                Dispose()
            Else
                msj_advert(msm)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Dispose()
    End Sub
End Class