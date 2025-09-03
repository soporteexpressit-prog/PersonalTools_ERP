Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmValvulas
    Dim cn_valvulas As New CnValvulas
    Dim MensajeBgWk As String = ""
    Public operacion As Integer
    Public codlote As Integer = 0
    Public codvalvula As Integer = 0


    Sub Mantenimiento()
        Try

            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtnumero.Text = "" OrElse txtnumero.Text.Length = 0) Then
                msj_advert("Descripción no Válida")
                txtnumero.Focus()
                Return
            End If

            If Not BackgroundWorker2.IsBusy Then

                codvalvula = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoValulas
            obj.Operacion = operacion
            obj.Cod = codvalvula
            obj.Codlote = codlote
            obj.Numero = txtnumero.Text
            obj.Ha = txtha.Text
            MensajeBgWk = cn_valvulas.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            'VP_NewSecund = codfundo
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

                    txtha.Clear()
                    txtnumero.Select()
                    'Close()
                Else
                    msj_advert(MensajeBgWk)
                    txtnumero.Focus()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtnumero.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub FrmValvulas_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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

    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtnumero.GotFocus
        basicas.FormatoCampoActivo(txtnumero)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtnumero.LostFocus
        basicas.FormatoCampoInactivo(txtnumero)
    End Sub

    Private Sub txtnumero_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txtnumero.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtha_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtha.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub FrmValvulas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtnumero.Focus()
    End Sub
End Class