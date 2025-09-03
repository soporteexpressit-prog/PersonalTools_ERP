
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmTurnos
    Dim cn_turno As New CnTurnos
    Dim MensajeBgWk As String = ""
    Public operacion As Integer
    Public codturno As Integer = 0
    Public codmodulo As Integer = 0


    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) Then
                If txtdescripcion.Text = "" OrElse txtdescripcion.Text.Length = 0 Then
                    msj_advert("Descripción no Valida")
                    txtdescripcion.Focus()
                    Return
                End If
                If txtnumero.Text = "" OrElse txtnumero.Text.Length = 0 Then
                    msj_advert("Número no Valida")
                    txtnumero.Focus()
                    Return
                End If
            End If

            If Not BackgroundWorker2.IsBusy Then
                codturno = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoTurno
            obj.Operacion = operacion
            obj.Cod = codturno
            obj.Codmodulo = codmodulo
            obj.Descripcion = txtdescripcion.Text
            obj.Numero = txtnumero.Text
            MensajeBgWk = cn_turno.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    txtdescripcion.Focus()
                    If VP_NewRegist Then
                        Close()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                    If (e.Result.ToString = 1) Then
                        txtdescripcion.Focus()
                    Else
                        txtnumero.Focus()
                    End If
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub FrmTurnos_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub


    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub
    Private Sub txtdescripcion_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdescripcion.KeyPress
        basicas.ValidarLetrasyNumeros(e)
    End Sub
    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtdescripcion.GotFocus
        basicas.FormatoCampoActivo(txtdescripcion)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtdescripcion.LostFocus
        basicas.FormatoCampoInactivo(txtdescripcion)
    End Sub
    Private Sub txtnumero_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnumero.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

End Class