Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FControlMovInventario
    Private _tipo As String
    Private _dtf1 As Date
    Private _dtf2 As Date
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _tipo = cbxtipo.Text
            _dtf1 = dtfecha1.Value
            _dtf2 = dtfecha2.Value
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoMovInventario
            Dim cn As New CnMovInventario
            obj.Proveedor = txtproveedor.Text
            obj.Producto = txtproducto.Text
            obj.TipoMovimiento = _tipo
            obj.F1 = _dtf1
            obj.F2 = _dtf2
            obj.Todos = IIf(cktodos.Checked, 0, 1)
            e.Result = cn.Cn_ConsultarInventario(obj)
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btn_buscar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            Dim set1 As New DataSet
            set1 = CType(e.Result, DataSet)
            Dim relation1 As New DataRelation("tabla_relacion_32", set1.Tables.Item(0).Columns.Item("codmov"), set1.Tables.Item(1).Columns.Item("codmov"), False)

            [set1].Relations.Add(relation1)
            dtg_Listado.DataSource = set1

            Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub



    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            cbxtipo.SelectedIndex = 0
            WindowState = Windows.Forms.FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
            dtfecha1.Value = Now.Date
            dtfecha2.Value = Now.Date
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
            dtg_Listado.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Hidden = True
                '.Columns("Estado").Hidden = True
                '.Columns("kardex").Hidden = True
                '.Columns("Categoría").Hidden = True
                '.Columns("Dni Responsable del Área").Hidden = True
                '.Columns("Responsable del Área").Hidden = True
                '.Columns("Ultimo Dni Responsable").Hidden = True
                .Columns("Estado").Header.VisiblePosition = 0
            End With
            With e.Layout.Bands(1)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
            Dim ColumnContarItems As UltraGridColumn = e.Layout.Bands(0).Columns(1)
            Dim symaryColumnContarItems As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnContarItems", SummaryType.Count, ColumnContarItems)
            'symaryColumnSumarPrecio.DisplayFormat = "{0:N2}"
            'symaryColumnSumarPrecio.Appearance.TextHAlign = HAlign.Right
            symaryColumnContarItems.DisplayFormat = "{0:N2}"
            symaryColumnContarItems.Appearance.TextHAlign = HAlign.Right
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows
            'symaryColumnSumarPrecio.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            symaryColumnContarItems.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Bands(0).SummaryFooterCaption = "Totales : "
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
                Dim estado As String = dtg_Listado.Rows(index).Cells("Estado").Value.ToString

                If (estado = "ANULADO") Then
                    Dim i As Integer = 17
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                ElseIf (estado = "APROBADO") Then
                    Dim i As Integer = 17
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                Else
                    Dim i As Integer = 17
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Orange
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Orange
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Orange
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White

                End If
            Next
        End If
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New v1_FReg_MovimientoInventario
            VP_Consular = False
            f.ShowDialog()
            If (VP_Consular) Then
                ConsultarItems()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Ptbx_Cargando.Visible = True
        btn_buscar.Enabled = False
        ConsultarItems()

    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Movimientos de Inventario", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btn_anular_transferencias_Click(sender As Object, e As EventArgs) Handles btn_anular_transferencias.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow

                    If (.Cells("Motivo").Value <> "TRANSFERENCIAS ENTRE ALMACENES") Then
                        msj_advert("Debe seleccionar una Transferencia")
                        Return
                    End If

                    If (.Cells("Estado").Value = "PENDIENTE") Then
                        If (.Cells(5).Value <> FI_DniUsuario) Then
                            msj_advert("Transferencia no puede ser Anulado por que no le fue Asignado")
                        Else
                            Dim f As New v1_FAprobarTransferencia
                            f.codmov = .Cells(0).Value.ToString
                            f.Text = "ANULAR TRANSFERENCIA"
                            f.aprobar = False
                            VP_Consular = False
                            f.ShowDialog()

                            If VP_Consular Then
                                ConsultarItems()
                            End If
                        End If
                    Else
                        msj_advert("Debe seleccionar una Transferencia Pendiente de Aprobación")
                    End If
                End With
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub ckagrupar_columnas_CheckedChanged(sender As Object, e As EventArgs) Handles ckagrupar_columnas.CheckedChanged
        'Segun el caso seleccionado realizamos el agrupamiento por columnas
        If (ckagrupar_columnas.Checked) Then
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub

    Private Sub btnaprobaciontransferencia_Click(sender As Object, e As EventArgs) Handles btnaprobaciontransferencia.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow

                    If (.Cells("Motivo").Value <> "TRANSFERENCIAS ENTRE ALMACENES") Then
                        msj_advert("Debe seleccionar una Transferencia")
                        Return
                    End If

                    If (.Cells("Estado").Value = "PENDIENTE") Then
                        If (.Cells(5).Value <> FI_DniUsuario) Then
                            msj_advert("Transferencia no puede ser Aprobada por que no le fue Asignado")
                        Else
                            Dim f As New v1_FAprobarTransferencia
                            f.codmov = .Cells(0).Value.ToString
                            f.Text = "APROBAR TRANSFERENCIA"
                            f.aprobar = True
                            VP_Consular = False
                            f.ShowDialog()

                            If VP_Consular Then
                                ConsultarItems()
                            End If
                        End If
                    Else
                        msj_advert("Debe seleccionar una Transferencia Pendiente de Aprobación")
                    End If
                End With
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class