
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmMantenimientoEquipo
    Private cn_mant As New CnMantenimientoEquipo
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Public coditem As Integer = 0
    Public estado_item As String = ""
    Private tipo As String = ""
    Dim vista As New DataView

    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub

    Sub limpiar()
        txtcodigo.Text = ""
        txtdetalle.Text = ""
        txtdetalle.Select()
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        If (estado_item = "ROBADO") Then
            msj_advert("Item se encuentra Robado, solo puede consultar la información del Mantenimiento")
            Return
        End If
        Nuevo()
    End Sub

    Private Sub FrmModelo_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F1
                btnnuevo.PerformClick()
            Case Keys.F2
                btneditar.PerformClick()
            Case Keys.F3
                btncancelar.PerformClick()
            Case Keys.F4
                btnactualizar.PerformClick()
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtcodigo.Clear()
        txtdetalle.Clear()
        txtdetalle.Enabled = False
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdetalle.Text = "" OrElse txtdetalle.Text.Length = 0) Then
                msj_advert("Detalle no Valida")
                Return
            End If
            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                tipo = IIf(rbt1.Checked, "CORRECTIVO", "PREVENTIVO")
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub Cambio()
        btnnuevo.Visible = False
        btneditar.Visible = False
        btnguardar.Visible = True
        btncancelar.Visible = True
        txtdetalle.Enabled = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoMantenimientoEquipo
            obj.Operacion = operacion
            obj.Cod = IIf(operacion = 0, 0, txtcodigo.Text)
            obj.Coditem = coditem
            obj.Tipo = tipo
            obj.Detalle = txtdetalle.Text
            obj.Fecha = dtfecha.Value.ToShortDateString
            obj.Dniusuario = FI_DniUsuario
            MensajeBgWk = cn_mant.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    If (VP_NewRegist) Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
                txtdetalle.Focus()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txtdetalle.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdetalle.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            basicas.Filtrar_Tabla(dtg_Listado, True)
            Cancelar()
            Consultar()
            dtfecha.Value = Now().Date
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoMantenimientoEquipo
        obj.Coditem = coditem
        dtg_Listado.DataSource = cn_mant.Cn_Consultar(obj)
    End Sub
    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
                    .Columns(0).Width = 80
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Hidden = True
                    .Columns(2).Width = 350
                    .Columns(2).Header.Caption = "Detalle"
                    .Columns(3).Header.Caption = "Fecha"
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            txtcodigo.Text = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            If MsgBox("¿Esta Seguro de Eliminar el Registro ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                operacion = 2
                If Not BackgroundWorker2.IsBusy Then
                    Ptbx_Cargando.Visible = True
                    BackgroundWorker2.RunWorkerAsync()
                End If
            End If
        End If
    End Sub


    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        If (estado_item = "ROBADO") Then
            msj_advert("Item se encuentra Robado, solo puede consultar la información del Mantenimiento")
            Return
        End If

        If (dtg_Listado.Rows.Count > 0) Then
            If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                If (dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString = "CORRECTIVO") Then
                    rbt1.Checked = True
                Else
                    rbt2.Checked = True
                End If
                txtdetalle.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                dtfecha.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                txtdetalle.Select()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub



    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (operacion = 1) Then
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                If (txtcodigo.Text.ToString.Length <> 0) Then
                    If (dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString = "CORRECTIVO") Then
                        rbt1.Checked = True
                    Else
                        rbt2.Checked = True
                    End If
                    txtdetalle.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                    dtfecha.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                    txtdetalle.Select()
                Else
                    txtcodigo.Text = 0
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtdetalle.GotFocus
        basicas.FormatoCampoActivo(txtdetalle)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtdetalle.LostFocus
        basicas.FormatoCampoInactivo(txtdetalle)
    End Sub

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub

End Class