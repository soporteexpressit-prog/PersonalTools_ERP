Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class Cons_Dream
    Private Sub Cons_Dream_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date
        basicas.Formato_Tablas_Grid(dtg_Listado)
    End Sub
    Sub Consultar()
        Try
            Dim obj As New CoIncidencia
            Dim cn As New CnIncidencia
            'obj.Descripcion = txtnombre.Text
            obj.Todos = 1
            obj.Fecha_inicio = dtfecha1.Value
            obj.Fecha2 = dtfecha2.Value
            Dim tb As New DataTable
            tb = cn.Cn_ConsultarControlDream(obj).Copy
            dtg_Listado.DataSource = tb
            'Colorear()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Reporte de Dream", dtg_Listado)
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

        With e.Layout.Bands(0)
            .Columns(3).Hidden = True
            .Columns("fundo").Header.Caption = "Fundo"
            .Columns("fundo").Header.VisiblePosition = 0
            .Columns("cultivo").Header.Caption = "Cultivo"
            .Columns("cultivo").Header.VisiblePosition = 1
            .Columns("turno").Header.VisiblePosition = 4
            .Columns("nombre_archivo").Hidden = True
            .Columns("dream").Hidden = True
            .Columns("line").Hidden = True
        End With

        e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
        Dim ColumnSumarV1 As UltraGridColumn = e.Layout.Bands(0).Columns(6)
        Dim ColumnSumarV2 As UltraGridColumn = e.Layout.Bands(0).Columns(7)
        Dim ColumnSumarV3 As UltraGridColumn = e.Layout.Bands(0).Columns(8)
        Dim ColumnSumarV4 As UltraGridColumn = e.Layout.Bands(0).Columns(9)
        Dim ColumnSumarV5 As UltraGridColumn = e.Layout.Bands(0).Columns(10)
        Dim ColumnSumarV6 As UltraGridColumn = e.Layout.Bands(0).Columns(11)
        Dim ColumnSumarV7 As UltraGridColumn = e.Layout.Bands(0).Columns(12)
        Dim ColumnSumarV8 As UltraGridColumn = e.Layout.Bands(0).Columns(13)
        Dim ColumnSumarV9 As UltraGridColumn = e.Layout.Bands(0).Columns(14)
        Dim ColumnSumarV10 As UltraGridColumn = e.Layout.Bands(0).Columns(15)
        Dim ColumnSumarV11 As UltraGridColumn = e.Layout.Bands(0).Columns(16)
        Dim ColumnSumarV12 As UltraGridColumn = e.Layout.Bands(0).Columns(17)
        Dim ColumnSumarV13 As UltraGridColumn = e.Layout.Bands(0).Columns(18)
        Dim ColumnSumarV14 As UltraGridColumn = e.Layout.Bands(0).Columns(19)
        Dim ColumnContarItems As UltraGridColumn = e.Layout.Bands(0).Columns(20)
        Dim ColumnSumarArea As UltraGridColumn = e.Layout.Bands(0).Columns("area")

        Dim symaryColumnSumarPrecio1 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio1", SummaryType.Sum, ColumnSumarV1)
        Dim symaryColumnSumarPrecio2 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio2", SummaryType.Sum, ColumnSumarV2)
        Dim symaryColumnSumarPrecio3 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio3", SummaryType.Sum, ColumnSumarV3)
        Dim symaryColumnSumarPrecio4 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio4", SummaryType.Sum, ColumnSumarV4)
        Dim symaryColumnSumarPrecio5 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio5", SummaryType.Sum, ColumnSumarV5)
        Dim symaryColumnSumarPrecio6 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio6", SummaryType.Sum, ColumnSumarV6)
        Dim symaryColumnSumarPrecio7 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio7", SummaryType.Sum, ColumnSumarV7)
        Dim symaryColumnSumarPrecio8 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio8", SummaryType.Sum, ColumnSumarV8)
        Dim symaryColumnSumarPrecio9 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio9", SummaryType.Sum, ColumnSumarV9)
        Dim symaryColumnSumarPrecio10 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio10", SummaryType.Sum, ColumnSumarV10)
        Dim symaryColumnSumarPrecio11 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio11", SummaryType.Sum, ColumnSumarV11)
        Dim symaryColumnSumarPrecio12 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio12", SummaryType.Sum, ColumnSumarV12)
        Dim symaryColumnSumarPrecio13 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio13", SummaryType.Sum, ColumnSumarV13)
        Dim symaryColumnSumarPrecio14 As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio14", SummaryType.Sum, ColumnSumarV14)

        Dim symaryColumnContarItems As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnContarItems", SummaryType.Count, ColumnContarItems)
        Dim symaryColumnSumarArea As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarArea", SummaryType.Sum, ColumnSumarArea)

        symaryColumnSumarPrecio1.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio1.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio2.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio2.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio3.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio3.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio4.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio4.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio5.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio5.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio6.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio6.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio7.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio7.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio8.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio8.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio9.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio9.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio10.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio10.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio11.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio11.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio12.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio12.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio13.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio13.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarPrecio14.DisplayFormat = "{0:N2}"
        symaryColumnSumarPrecio14.Appearance.TextHAlign = HAlign.Right

        symaryColumnContarItems.DisplayFormat = "{0:N2}"
        symaryColumnContarItems.Appearance.TextHAlign = HAlign.Right

        symaryColumnSumarArea.DisplayFormat = "{0:N2}"
        symaryColumnSumarArea.Appearance.TextHAlign = HAlign.Right

        e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
        e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
        e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows

        symaryColumnSumarPrecio1.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio2.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio3.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio4.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio5.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio6.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio7.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio8.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio9.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio10.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio11.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio12.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio13.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarPrecio14.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
        symaryColumnSumarArea.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter

        symaryColumnContarItems.SummaryDisplayArea = SummaryDisplayAreas.TopFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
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