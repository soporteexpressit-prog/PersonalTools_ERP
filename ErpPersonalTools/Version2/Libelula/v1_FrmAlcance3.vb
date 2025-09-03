
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FrmAlcance3
    Dim cn_turno As New CnTurnos
    Dim MensajeBgWk As String = ""
    Public operacion As Integer
    Public codturno As Integer = 0
    Public codmodulo As Integer = 0
    Public unidad_medida As String = ""

    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdescripcion.Text = "" OrElse txtdescripcion.Text.Length = 0) Then
                msj_advert("Descripción no Valida")
                txtdescripcion.Focus()
                Return

            End If

            If Not BackgroundWorker2.IsBusy Then
                codturno = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                unidad_medida = cbxunidad.ActiveRow().Cells(2).Value.ToString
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
            obj.unidadmedida = unidad_medida
            MensajeBgWk = cn_turno.Cn_MantenimientoAlcance3(obj)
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
                    txtdescripcion.Focus()
                    Close()
                Else
                    msj_advert(MensajeBgWk)
                    If (e.Result.ToString = 1) Then
                        txtdescripcion.Focus()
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
    Private Sub txtnumero_KeyPress(sender As Object, e As KeyPressEventArgs)
        basicas.ValidarNumeros(e)
    End Sub
    Private Sub btnnuevo_unidad_Click(sender As Object, e As EventArgs) Handles btnnuevo_unidad.Click
        Try
            Dim f As New v1_FrmUnidades
            f.Show()
            ListarUnidades()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub ListarUnidades()
        Dim cn As New CnFundos
        Dim tb As New DataTable
        tb = cn.Cn_ListarUnidadesV1().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Unidad"
        With cbxunidad
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(2).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(2)(0)
            End If
        End With
    End Sub
    Private Sub v1_FrmAlcance3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListarUnidades()
    End Sub
End Class