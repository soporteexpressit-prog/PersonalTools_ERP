
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FAprobarTransferencia
    Public codmov As Integer
    Public aprobar As Boolean
    Sub AnularTransferencia()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario
        obj.Codigo = codmov
        obj.DNIUsuario = FI_DniUsuario
        obj.Observacion = txtobservacion.Text
        Dim MensajeBgWk As String = la.Cn_AprobacionTransferencia(obj)
        msj_ok(MensajeBgWk)
        VP_Consular = True
        Dispose()
    End Sub

    Sub Guardar()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario
        obj.Codigo = codmov
        obj.DNIUsuario = FI_DniUsuario
        obj.Observacion = txtobservacion.Text
        Dim MensajeBgWk As String = la.Cn_AprobacionTransferencia(obj)
        msj_ok(MensajeBgWk)
        VP_Consular = True
        Dispose()
    End Sub
    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        Try
            If (txtobservacion.Text.Length = 0) Then
                msj_advert("No ha ingresao la Observación")
                txtobservacion.Focus()
                Return
            Else

                Dim resultado As DialogResult = MessageBox.Show("¿Quieres continuar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If resultado = DialogResult.OK Then
                    If (aprobar) Then
                        Guardar()
                    Else
                        AnularTransferencia()
                    End If

                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TsBtn_Cerrar_Click(sender As Object, e As EventArgs) Handles TsBtn_Cerrar.Click
        Dispose()
    End Sub

End Class