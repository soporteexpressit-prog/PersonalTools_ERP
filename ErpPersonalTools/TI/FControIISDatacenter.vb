
Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FControIISDatacenter
    Dim tbtmp As New DataTable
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
            Dim obj As New CoItem
            Dim cn As New CnItem
            'obj.Descripcion = txtnombre.Text
            tbtmp = cn.Cn_ConsultarControlIS(obj).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp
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
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            'Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            dtfecha1.Value = Now.Date
            dtfecha2.Value = Now.Date
            basicas.Formato_Tablas_Grid(dtg_Listado)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            With e.Layout.Bands(0)
                '.Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Doc.Identidad"
                .Columns(2).Header.Caption = "Apellidos y Nombres"
                .Columns(2).Width = 220
                .Columns(3).Header.Caption = "Empresa"
                .Columns(3).Width = 220
                .Columns(4).Header.Caption = "Cargo"
                .Columns(5).Header.Caption = "Motivo"
                .Columns(5).Width = 300
                .Columns(6).Header.Caption = "Fecha Ingreso"
                .Columns(7).Header.Caption = "Hora Ingreso"
                .Columns(8).Header.Caption = "Fecha Salida"
                .Columns(9).Header.Caption = "Hora Salida"
                .Columns(10).Hidden = True
                .Columns(11).Hidden = True
            End With
            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
            Dim ColumnContar As UltraGridColumn = e.Layout.Bands(0).Columns(0)
            Dim symaryColumnSumarPrecio As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnCount", SummaryType.Count, ColumnContar)
            symaryColumnSumarPrecio.DisplayFormat = "{0:N2}"
            symaryColumnSumarPrecio.Appearance.TextHAlign = HAlign.Right
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows
            symaryColumnSumarPrecio.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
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
    'Sub Colorear()
    '    'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
    '    If (dtg_Listado.Rows.Count > 0) Then
    '        For index As Integer = 0 To dtg_Listado.Rows.Count - 1
    '            Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
    '            Dim estado_garantia As String = dtg_Listado.Rows(index).Cells(25).Value.ToString
    '            Dim estado As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
    '            Dim condicion As String = dtg_Listado.Rows(index).Cells(31).Value.ToString
    '            If (estado_garantia = "VENCIDA") Then
    '                Dim i As Integer = 25
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            Else
    '                Dim i As Integer = 25
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            End If
    '            If (estado = "INACTIVO") Then
    '                Dim i As Integer = 22
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            Else
    '                Dim i As Integer = 22

    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            End If
    '            If (condicion = "ROBADO" OrElse condicion = "PERDIDA" OrElse condicion = "MALOGRADO") Then
    '                Dim i As Integer = 31
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            ElseIf (condicion = "NUEVO") Then
    '                Dim i As Integer = 31
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            ElseIf (condicion = "SEMI NUEVO") Then
    '                Dim i As Integer = 31
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(41, 91, 61)
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(41, 91, 61)
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(41, 91, 61)
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            ElseIf (condicion = "SOLO LINEA") Then
    '                Dim i As Integer = 31
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(210, 175, 80)
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(210, 175, 80)
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(210, 175, 80)
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
    '            End If
    '        Next
    '    End If
    'End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Ptbx_Cargando.Visible = True
        btn_buscar.Enabled = False
        Consultar()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click

        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Reporte", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'Configuramos las teclas de accesos directos
        Try
            Select Case e.KeyData
                Case Windows.Forms.Keys.Escape
                    btn_cerrar.PerformClick()
            End Select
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
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub
End Class