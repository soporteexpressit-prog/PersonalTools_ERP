Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class Cons_ConsumoFertilizanteAgroquimicos
    Private Sub Cons_Dream_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WindowState = Windows.Forms.FormWindowState.Maximized
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date
        basicas.Formato_Tablas_Grid(dtg_Listado)
    End Sub
    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoIncidencia
            Dim cn As New CnIncidencia
            'obj.Descripcion = txtnombre.Text
            obj.Todos = 1
            obj.Fecha_inicio = dtfecha1.Value
            obj.Fecha2 = dtfecha2.Value
            Dim tb As New DataTable
            tb = cn.Cn_ConsultarConsumofertilizantes_agroquimicos(obj).Copy
            'dtg_Listado.DataSource = tb
            e.Result = tb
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
            Dim set1 As New DataTable
            set1 = CType(e.Result, DataTable)

            For Each fila As DataRow In set1.Rows

                fila("Location Code") = fila("Location Code").ToString.Replace("MOTUPE", "TRUJILLO")
            Next
            dtg_Listado.DataSource = set1
            Ptbx_Cargando.Visible = False
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub
    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Listado de Consumo de FertilizanteAgroquimicos " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub CheckBoxX1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxX1.CheckedChanged
        If (CheckBoxX1.Checked) Then
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        e.Layout.Bands(0).Summaries.Clear()

        'With e.Layout.Bands(0)
        '    .Columns(0).Header.Caption = "Cod.Prod"
        '    .Columns(1).Header.Caption = "Tipo Movimiento"
        '    .Columns(2).Header.Caption = "N°Documento"
        '    .Columns(3).Header.Caption = "Ubicación"
        '    .Columns(4).Header.Caption = "Dimención 1"
        '    .Columns(5).Header.Caption = "Dimención 2"
        '    .Columns(6).Header.Caption = "Cod.Consumidor"
        '    '.Columns(6).Format = "##, ###, ###, ####. 00"
        '    '.Columns(6).CellAppearance.FontData.Bold = DefaultableBoolean.True
        '    '.Columns(6).CellAppearance.FontData.SizeInPoints = 8
        '    .Columns(7).Header.Caption = "Consumidor"
        '    '.Columns(7).Format = "##, ###, ###, ####. 00"
        '    '.Columns(7).CellAppearance.FontData.Bold = DefaultableBoolean.True
        '    '.Columns(7).CellAppearance.FontData.SizeInPoints = 8
        '    .Columns(0).Header.VisiblePosition = 8
        '    .Columns(8).Header.Caption = "Job No"
        '    .Columns(9).Header.Caption = "Fecha Documento"
        '    .Columns(10).Header.Caption = "Producto"
        '    .Columns(11).Header.Caption = "UnidadMedida"
        '    .Columns(12).Header.Caption = "Precio $"
        '    .Columns(13).Header.Caption = "Cantidad"
        '    .Columns(14).Header.Caption = "Subtotal $"
        '    .Columns(15).Header.Caption = "Año"
        '    .Columns(16).Header.Caption = "Mes"
        '    .Columns(15).Header.VisiblePosition = 0
        '    .Columns(16).Header.VisiblePosition = 1
        'End With

        e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
        Dim ColumnSumarV1 As UltraGridColumn = e.Layout.Bands(0).Columns(10)
        'Dim ColumnSumarV2 As UltraGridColumn = e.Layout.Bands(0).Columns(14)
        Dim symaryColumnSumarPrecio1 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarCantidad", SummaryType.Sum, ColumnSumarV1)
        'Dim symaryColumnSumarPrecio2 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarSutotal", SummaryType.Sum, ColumnSumarV2)
        symaryColumnSumarPrecio1.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio1.Appearance.TextHAlign = HAlign.Right

        'symaryColumnSumarPrecio2.DisplayFormat = "{0:N2}"
        'symaryColumnSumarPrecio2.Appearance.TextHAlign = HAlign.Right


        e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
        e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
        e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows

        symaryColumnSumarPrecio1.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        'symaryColumnSumarPrecio2.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter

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
    End Sub
End Class