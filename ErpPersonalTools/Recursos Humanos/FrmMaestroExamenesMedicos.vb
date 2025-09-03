
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class FrmMaestroExamenesMedicos
    Dim cn_modelo As New CnModelos
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codigo As Integer = 0
    Dim codsubarea As Integer = 0
    Dim codexamen As Integer = 0
    Dim vista As New DataView

    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub

    Sub limpiar()
        txtcodigo.Text = ""
        txtdias.Text = ""
        txtdias.Select()
        codsubarea = 0
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtcodigo.Clear()
        txtdias.Clear()
        txtdias.Enabled = False
        codsubarea = 0
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdias.Text = "" OrElse txtdias.Text.Length = 0) Then
                msj_advert("N° de Días no Valida")
                Return
            End If
            If (cbxexamen.Value = Nothing) Then
                msj_advert("Seleccione una Marca")
                Return
            End If
            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                codsubarea = cbxsubarea.Value
                codexamen = cbxexamen.Value
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub Cambio()
        btnnuevo.Visible = False
        btnguardar.Visible = True
        btncancelar.Visible = True
        txtdias.Enabled = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoModelo
            obj.Operacion = operacion
            obj.Cod = codigo
            obj.Codmarca = codsubarea
            obj.Codtexam = codexamen
            obj.Numdias = txtdias.Text
            obj.Detalle = txtdetalle.Text
            MensajeBgWk = cn_modelo.Cn_MantenimientoMaestroExamenes(obj)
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
                    If VP_NewRegist Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarAreas()
            ListarTipoExamenes()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            If (VP_NewRegist) Then
                cbxarea.Value = VP_NewSecund
                cbxarea.Enabled = False
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        dtg_Listado.DataSource = cn_modelo.Cn_ConsultarMaestroExamenMedicos()
    End Sub
    Private Sub cbxarea_ValueChanged(sender As Object, e As EventArgs) Handles cbxarea.ValueChanged
        Try
            Consultar_SubAreas(cbxarea.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Consultar_SubAreas(codarea As Integer)
        'Consultamos todas las subareas de acuerdo a la area indicada
        Dim obj As New CoSubAreas
        Dim cn_subareas As New CnSubAreas
        obj.Codarea = codarea
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn_subareas.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione SubÁrea"
        With cbxsubarea
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarAreas()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Área"
        With cbxarea
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarTipoExamenes()
        Dim cn As New CnAreas
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarTiposExamenes().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione el Tipo de Exámen"
        With cbxexamen
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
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
                    .Columns(1).Width = 200
                    .Columns(1).Header.Caption = "Área"
                    .Columns(2).Width = 200
                    .Columns(2).Header.Caption = "SubÁrea"
                    .Columns(3).Width = 180
                    .Columns(3).Header.Caption = "Tipo Examen"

                    .Columns(4).Width = 180
                    .Columns(4).Header.Caption = "N° Días"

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
        If e.KeyData = Keys.Delete Then
            If dtg_Listado.ActiveRow Is Nothing Then
                Return
            End If
            codigo = dtg_Listado.ActiveRow.Cells(0).Value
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

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub


    Private Sub cbxexamen_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxexamen.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        ListarAreas()
        ListarTipoExamenes()
        Consultar()
    End Sub

    Private Sub txtdias_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdias.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Maestro de Examenes Medicos " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class