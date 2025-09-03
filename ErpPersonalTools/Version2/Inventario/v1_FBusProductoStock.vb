Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FBusProductoStock
    Dim tbtmp As New DataTable
    Public codalmacen As Integer
    Public salida As Boolean
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True

            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Descripcion = txtnombre.Text
            obj.Codcategorias = 0
            obj.Codtipbien = 0
            obj.Codmarca = 0
            obj.Codmodelo = 0
            obj.Codalmacen = codalmacen
            tbtmp = cn.Cn_ConsultarProductosStock(obj).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btnbuscar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            ToolStrip1.Enabled = True
        End If
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            ConsultarItems()

            basicas.Formato_Tablas_Grid(dtg_Listado)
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

        'If (dtg_Listado.Rows.Count > 0) Then
        '    For index As Integer = 0 To dtg_Listado.Rows.Count - 1
        '        'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
        '        Dim estado_garantia As String = dtg_Listado.Rows(index).Cells(29).Value.ToString
        '        Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
        '        Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
        '        If (estado_garantia = "VENCIDA") Then
        '            Dim i As Integer = 29
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        Else
        '            Dim i As Integer = 29
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '        If (estado = "INACTIVO") Then
        '            Dim i As Integer = 30
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        Else
        '            Dim i As Integer = 30

        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '        If (condicion = "ROBADO" OrElse condicion = "PERDIDA" OrElse condicion = "MALOGRADO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "NUEVO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "SEMI NUEVO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "SOLO LINEA") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '    Next
        'End If
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New v1_FItem_Inventario
            f.codigo = 0
            VP_Consular = False
            f.ShowDialog()
            If VP_Consular Then
                ConsultarItems()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click

        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Productos", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_editar_Click(sender As Object, e As EventArgs) Handles btn_editar.Click
        'Le damos doble click a la celda para poder editar los datos del item
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New v1_FItem_Inventario
                f.codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString

                VP_Consular = False
                f.ShowDialog()
                If VP_Consular Then
                    ConsultarItems()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        'Al dar doble clik en la celda abrimos otro formulario pasandole el codigo del Item
        Try
            If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_CodProdPres = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_CodProd = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                VP_Producto = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                VP_StockProducto = dtg_Listado.ActiveRow.Cells(3).Value.ToString
                Dispose()
                If (salida) Then
                    If (VP_StockProducto = 0) Then
                        VP_CodProdPres = 0
                        VP_CodProd = 0
                        VP_Producto = ""
                        VP_StockProducto = 0
                        msj_advert("Debe seleccionar un Producto con Stock")
                    Else
                        Dispose()
                    End If
                Else
                    Dispose()
                End If

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btnbuscar_Click(sender As Object, e As EventArgs) Handles btnbuscar.Click
        ConsultarItems()
    End Sub
End Class