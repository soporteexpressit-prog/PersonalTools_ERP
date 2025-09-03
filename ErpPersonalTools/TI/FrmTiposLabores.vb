
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmTiposLabores
    Dim cn_tl As New CnTiposLabores
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim cod As Integer = 0
    Dim vista As New DataView


    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub

    Sub limpiar()
        txtcodigo.Text = ""
        txtdescripcion.Text = ""
        txtdescripcion.Select()
        cod = 0
    End Sub

    Private Sub bnuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub FrmFundos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F1
                btnnuevo.PerformClick()
            Case Keys.F2
                btneditar.PerformClick()
            Case Keys.F3
                btncancelar.PerformClick()
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Private Sub bcancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtcodigo.Clear()
        txtdescripcion.Clear()
        txtdescripcion.Enabled = False
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 1 Or operacion = 2) Then
                If txtcodigo.Text = "" Or txtcodigo.Text.Length = 0 Then
                    msj_advert("Seleccione un Registro")
                    Exit Sub
                End If
            End If
            If (operacion = 0 Or operacion = 1) Then
                If txtdescripcion.Text = "" Or txtdescripcion.Text.Length = 0 Then
                    msj_advert("Descripción no Valida")
                    Exit Sub
                End If
            End If

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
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
        txtdescripcion.Enabled = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoTiposLabores
            obj.Operacion = operacion
            obj.Cod = cod
            obj.Descripcion = txtdescripcion.Text
            MensajeBgWk = cn_tl.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing Or e.Cancelled = True Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    If (VP_NewRegist = True) Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
                txtdescripcion.Focus()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txtdescripcion.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(ByVal sender As System.Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            If (VP_NewRegist = True) Then
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoTiposLabores
        obj.Descripcion = ""
        dtg_Listado.DataSource = cn_tl.Cn_Consultar(obj)
    End Sub



    Private Sub dtg_Listado_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout
                '.EmptyRowSettings.ShowEmptyRows = True
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 100
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 280
                    .Columns(1).Header.Caption = "Tipo de Labores"
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Dtg_Listado_BeforeRowsDeleted(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete Then
            If Not (dtg_Listado.ActiveRow Is Nothing) Then
                cod = dtg_Listado.ActiveRow.Cells(0).Value
                Dim desc As String = dtg_Listado.ActiveRow.Cells(1).Value
                If MsgBox("¿Esta Seguro de Eliminar el Tipo de Labores : " + desc + " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    operacion = 2
                    If Not BackgroundWorker2.IsBusy Then
                        Ptbx_Cargando.Visible = True
                        BackgroundWorker2.RunWorkerAsync()
                    End If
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
        If (dtg_Listado.Rows.Count > 0) Then
            If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                cod = txtcodigo.Text
                txtdescripcion.Focus()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As Infragistics.Win.UltraWinGrid.ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 Then
                If (operacion = 1) Then
                    txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                    txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                    cod = txtcodigo.Text
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
End Class