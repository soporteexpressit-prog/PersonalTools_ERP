
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmLugaresTrabajo
    Dim cn_lt As New CnLugaresTrabajo
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codigo As Integer = 0
    Dim codat As Integer = 0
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
        codigo = 0
    End Sub

    Sub ListarFundos()
        Dim obj As New CoFundos
        Dim cn As New CnFundos
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Fundo"
        With cbxfundo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarAreasTrabajo(idfundo As Integer)
        Dim obj As New CoAreaTrabajo
        Dim cn As New CnAreasTraajo
        obj.Descripcion = ""
        obj.Codfundo = idfundo
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Área de Vigilancia"
        With cbxarea_trabajo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub FrmFundos_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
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
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdescripcion.Text = "" OrElse txtdescripcion.Text.Length = 0) Then
                msj_advert("Descripción no Valida")
                Return
            End If


            If txtlatitud.Text = "" OrElse txtlatitud.Text.Length = 0 Then
                msj_advert("Latitud no Valida")
                Return
            End If
            If txtlongitud.Text = "" OrElse txtlongitud.Text.Length = 0 Then
                msj_advert("Longiud no Valida")
                Return
            End If

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                codat = cbxarea_trabajo.Value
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



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoLugaresTrabajo
            obj.Operacion = operacion
            obj.Cod = codigo
            obj.Codat = codat
            obj.Descripcion = txtdescripcion.Text
            obj.Latitud = txtlatitud.Text
            obj.Longitud = txtlongitud.Text
            MensajeBgWk = cn_lt.Cn_Mantenimiento(obj)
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
                        VP_LugarTrabajo = txtdescripcion.Text
                        VP_IdLugar = VP_NewCod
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

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            ListarFundos()


            If (VP_NewRegist) Then
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub cbxfundo_ValueChanged(sender As Object, e As EventArgs) Handles cbxfundo.ValueChanged
        Try
            ListarAreasTrabajo(cbxfundo.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoLugaresTrabajo
        obj.Descripcion = ""
        dtg_Listado.DataSource = cn_lt.Cn_Consultar(obj)
    End Sub



    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        With e.Layout
            '.EmptyRowSettings.ShowEmptyRows = True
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
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Código"
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 200
                '.Columns(1).Header.Caption = "Lugar de Trabajo"
                .Columns(2).Hidden = True
                .Columns(3).Width = 200
                '.Columns(3).Header.Caption = "Área de Trabajo"
                .Columns(4).Hidden = True
                .Columns(5).Width = 200
                .Columns(5).Header.Caption = "Fundo"

                .Columns(6).Width = 100
                .Columns(6).Header.Caption = "Latitud"
                .Columns(7).Width = 100
                .Columns(7).Header.Caption = "Longitud"
                .Columns(5).Header.VisiblePosition = 0
                .Columns(3).Header.VisiblePosition = 1
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub


    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            codigo = dtg_Listado.ActiveRow.Cells(0).Value
            Dim desc As String = dtg_Listado.ActiveRow.Cells(1).Value
            If MsgBox("¿Esta Seguro de Eliminar el Lugar de Trabajo : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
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
        If (dtg_Listado.Rows.Count > 0) Then
            If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                cbxfundo.Value = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString)
                cbxarea_trabajo.Value = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString)
                txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                txtlatitud.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(6).Value.ToString
                txtlongitud.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString
                codigo = txtcodigo.Text
                txtdescripcion.Select()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) AndAlso (operacion = 1) Then
                cbxfundo.Value = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString)
                cbxarea_trabajo.Value = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString)
                txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString

                txtlatitud.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(6).Value.ToString
                txtlongitud.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString

                codigo = txtcodigo.Text
                txtdescripcion.Select()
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

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub cbxfundo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxfundo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 50
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxarea_trabajo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxarea_trabajo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 50
                .Columns(1).Width = 200
                .Columns(2).Hidden = True
                .Columns(3).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnueva_area_trabajo_Click(sender As Object, e As EventArgs) Handles btnnueva_area_trabajo.Click
        Dim f As New FrmOAreasTrabajo
        VP_NewRegist = True
        f.codfundo = cbxfundo.Value
        f.ShowDialog()
        ListarAreasTrabajo(cbxfundo.Value)
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim f As New FrmOFundos
        f.ShowDialog()
        ListarFundos()
    End Sub
End Class