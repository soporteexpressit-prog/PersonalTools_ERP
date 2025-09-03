
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmSupuestos
    Dim cn_at As New CnAreasTraajo
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codigo As Integer = 0
    Dim codtipo As Integer = 0
    Dim vista As New DataView
    Private unidad_medida As String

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

    Sub ListarTiposReferencias()
        Dim cn As New CnFundos
        Dim tb As New DataTable
        tb = cn.Cn_ListarTiposReferenciasV1().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Tipo"
        With cbxtipo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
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
    Sub ListarConceptosHC()
        Dim cn_ci As New CnCatIncidentes
        Dim tb As New DataTable
        tb = cn_ci.Cn_ConsultarConceptosHCV1().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione un Concepto"
        With cbxconcepto
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(2)(0)
            End If
        End With
    End Sub
    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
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

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                codtipo = cbxtipo.Value
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                unidad_medida = cbxunidad.ActiveRow().Cells(2).Value.ToString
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
            Dim obj As New CoAreaTrabajo
            obj.Operacion = operacion
            obj.Cod = codigo
            obj.Codfundo = codtipo
            obj.Descripcion = txtdescripcion.Text
            obj.Unidadmedida = unidad_medida
            obj.Valor = txtvalor.Text
            obj.Referencia_actividad = txtreferencia.Text
            obj.Fuente1 = txtfuente1.Text
            obj.Fuente2 = txtfuente2.Text
            obj.Fuente3 = txtfuente3.Text
            obj.Fecha = dtfecha.Value.ToShortTimeString
            MensajeBgWk = cn_at.Cn_MantenimientoReferenciaV1(obj)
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
            ListarTiposReferencias()
            ListarUnidades()
            ListarConceptosHC()

            If (VP_NewRegist) Then
                btnnuevo.PerformClick()
            End If
            basicas.Filtrar_Tabla(dtg_Listado, True)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        dtg_Listado.DataSource = cn_at.Cn_ConsultarReferencias()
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
                .Columns(1).Header.Caption = "Referencia"
                .Columns(2).Width = 200
                .Columns(3).Width = 200
                .Columns(4).Width = 200
            End With
        End With
    End Sub


    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            codigo = dtg_Listado.ActiveRow.Cells(0).Value
            Dim desc As String = dtg_Listado.ActiveRow.Cells(1).Value
            If MsgBox("¿Esta Seguro de Eliminar la Referencia : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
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

    Sub Seleccionar()
        Try
            If (dtg_Listado.Rows.Count > 0) AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                codigo = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString)
                cbxtipo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                cbxconcepto.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                cbxunidad.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString
                txtvalor.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(5).Value.ToString
                txtreferencia.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(6).Value.ToString
                txtfuente1.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString
                txtfuente2.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString
                txtfuente3.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(9).Value.ToString
                dtfecha.Value = IIf(dtg_Listado.DisplayLayout.ActiveRow.Cells(10).Value.ToString.Length = 0, Now.Date, dtg_Listado.DisplayLayout.ActiveRow.Cells(10).Value.ToString)
                txtdescripcion.Focus()
            End If
        Catch ex As Exception
            msj_advert("Seleccione un Registro")
        End Try
    End Sub
    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        Seleccionar()
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Seleccionar()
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

    Private Sub cbxfundo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 50
                .Columns(1).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub txtvalor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtvalor.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub btnnuevo_concepto_Click(sender As Object, e As EventArgs) Handles btnnuevo_concepto.Click
        Try
            Dim f As New v1_FrmConceptosHC
            f.Show()
            ListarConceptosHC()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxconcepto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxconcepto.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Conceptos"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxunidad_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxunidad.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Unidades de Medida"
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class
