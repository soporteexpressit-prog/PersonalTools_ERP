Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmReporteAbonos

    Private _dtf1 As Date
    Private _dtf2 As Date
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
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
            obj.F1 = _dtf1
            obj.F2 = _dtf2
            obj.Todos = IIf(cktodos.Checked, 0, 1)
            e.Result = cn.Cn_ReporteCaja(obj)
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

            dtg_Listado.DataSource = set1
            Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub

    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(1).Value.ToString
                'basicas.EstiloKhaki(dtg_Listado, index, 16)
                If (estado = "EGRESO") Then
                    basicas.EstiloRojo(dtg_Listado, index, 1)
                    basicas.EstiloRojo(dtg_Listado, index, 16)
                Else
                    basicas.EstiloVerde(dtg_Listado, index, 1)
                    basicas.EstiloVerde(dtg_Listado, index, 16)
                End If
            Next
        End If
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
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
            'dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            'dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
            'dtg_Listado.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            'e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "TIPO"
                .Columns(18).Hidden = True
                .Columns(11).Hidden = True
                .Columns(16).CellAppearance.TextHAlign = HAlign.Right
                .Columns(16).Format = "#,#0.00"
                .Columns(16).Width = 150
                '.Columns(0).Header.Caption = "Código"
                '.Columns(0).Hidden = True
                '.Columns("Estado").Header.VisiblePosition = 0
            End With
            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 16)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Ptbx_Cargando.Visible = True
        btn_buscar.Enabled = False
        ConsultarItems()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        'Validamos sin existen registros, si es asi exportamos a excel toda la lista de la grilla
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Lista de Movimientos de Caja", dtg_Listado)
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

    Private Sub btnverdetalle_Click(sender As Object, e As EventArgs) Handles btnverdetalle.Click
        'Try
        '    If (dtg_Listado.Rows.Count > 0) Then
        '        With dtg_Listado.ActiveRow
        '            If (.Cells(1).Value.ToString.Length > 0) Then

        '                Dim f As New v1_FrmRegMovCta(0)
        '                f.codigo = .Cells(0).Value
        '                f.visualizar = True
        '                f.ShowDialog()
        '                ConsultarItems()

        '            End If
        '        End With
        '    End If
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub
End Class