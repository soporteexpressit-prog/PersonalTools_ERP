
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport
Imports OfficeOpenXml

Public Class FControlLotesProductos
    Dim f1 As String = ""
    Dim f2 As String = ""
    Dim tb_tmp As New DataTable
    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            btnactualizar.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try
            Dim cn As New CnIncidencia
            e.Result = cn.Cn_ConsultarLotesProductos()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btnactualizar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            tb_tmp = New DataTable
            tb_tmp.TableName = "tmp"
            tb_tmp = CType(e.Result, DataSet).Tables(0)

            dtg_Listado.DataSource = CType(e.Result, DataSet).Tables(0)
            If (dtg_Listado.Rows.Count > 0) Then


                For Each row As DataRow In CType(e.Result, DataSet).Tables(1).Rows
                    If (row(1) = "VENCIDO") Then
                        lbl3_items.Text = row(0).ToString
                    End If
                    If (row(1) = "MAYOR A 3 MESES") Then
                        lbl1_items.Text = row(0).ToString
                    End If
                    If (row(1) = "MENOR A 3 MESES") Then
                        lbl2_item.Text = row(0).ToString
                    End If
                Next

                Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
                band.RowLayoutStyle = RowLayoutStyle.GroupLayout
                band.Groups.Clear()
                Dim group1 As UltraGridGroup = band.Groups.Add("MyGroup1", "")
                band.Columns(16).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(0).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(2).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(3).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(4).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(5).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(6).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(7).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(8).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns(9).RowLayoutColumnInfo.ParentGroup = group1
                band.Columns("unidad_medida").RowLayoutColumnInfo.ParentGroup = group1

                Dim group2 As UltraGridGroup = band.Groups.Add("MyGroup2", "Trujillo")
                band.Columns(10).RowLayoutColumnInfo.ParentGroup = group2
                band.Columns(11).RowLayoutColumnInfo.ParentGroup = group2
                band.Columns(12).RowLayoutColumnInfo.ParentGroup = group2

                Dim group3 As UltraGridGroup = band.Groups.Add("MyGroup3", "Olmos")
                band.Columns(13).RowLayoutColumnInfo.ParentGroup = group3
                band.Columns(14).RowLayoutColumnInfo.ParentGroup = group3
                band.Columns(15).RowLayoutColumnInfo.ParentGroup = group3

                Dim group4 As UltraGridGroup = band.Groups.Add("MyGroup4", "Ultimo Movimiento")
                band.Columns(17).RowLayoutColumnInfo.ParentGroup = group4
                band.Columns(18).RowLayoutColumnInfo.ParentGroup = group4

                'band.Columns("agricola").RowLayoutColumnInfo.SpanY = 4
                Colorear()
            End If
        End If
    End Sub
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            Dim cant1 = 0
            Dim cant2 = 0
            Dim cant3 = 0
            Dim v1 As Decimal = 0.0
            Dim v2 As Decimal = 0.0
            Dim v3 As Decimal = 0.0
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
                Dim estado_vencido As String = dtg_Listado.Rows(index).Cells(16).Value.ToString
                Dim stock As Decimal = dtg_Listado.Rows(index).Cells(8).Value.ToString
                'Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
                'Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
                If (stock = 0) Then
                    Dim i As Integer = 4
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red

                End If

                If (estado_vencido = "VENCIDO") Then
                    cant1 = cant1 + 1
                    Dim i As Integer = 16
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True

                    v1 = v1 + CDec(dtg_Listado.Rows(index).Cells(9).Value.ToString)
                ElseIf (estado_vencido = "MAYOR A 3 MESES") Then
                    cant2 = cant2 + 1
                    Dim i As Integer = 16
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    v2 = v2 + CDec(dtg_Listado.Rows(index).Cells(9).Value.ToString)
                ElseIf (estado_vencido = "MENOR A 3 MESES") Then
                    cant3 = cant3 + 1
                    Dim i As Integer = 16
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    v3 = v3 + CDec(dtg_Listado.Rows(index).Cells(9).Value.ToString)
                End If

            Next
            lbl1.Text = cant2.ToString
            lbl2.Text = cant3.ToString
            lbl3.Text = cant1.ToString

            lbl1_v.Text = "$ " & v2.ToString("###,###,##0")
            lbl2_v.Text = "$ " & v3.ToString("###,###,##0")
            lbl3_v.Text = "$ " & v1.ToString("###,###,##0")

        End If
    End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.WindowState = FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(2).Width = 240
                .Columns(4).Width = 260
                .Columns(3).Hidden = True
                '.Columns(6).Width = 250
                '.Columns(8).Width = 250
                '.Columns(11).Header.VisiblePosition = 0
                '.Columns(12).Header.VisiblePosition = 1
                '.Columns(13).Header.VisiblePosition = 2
                .Columns("fult_movimiento").Hidden = True
                .Columns("unidad_medida").Header.Caption = "Und.Medida"
                .Columns("unidad_medida").Header.VisiblePosition = 4
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 8)
            basicas.SumarTotales_Formato(dtg_Listado, e, 9)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Control de Lotes " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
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

    Private Sub btnver_movimiento_Click(sender As Object, e As EventArgs) Handles btnver_movimiento.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Seleccione un Registro")
            Else
                If (dtg_Listado.ActiveRow.Cells(3).Value.ToString.Length <> 0) Then

                    Dim f As New FMovimientoLotes
                    f.producto = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                    f.lote = dtg_Listado.ActiveRow.Cells(4).Value.ToString
                    f.codlote = dtg_Listado.ActiveRow.Cells(3).Value.ToString
                    f.ShowDialog()
                Else
                    msj_advert("Seleccione un Registro")
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        panel_imprimir.Visible = False
    End Sub

    Private Sub btnimprimir_sticker_Click(sender As Object, e As EventArgs) Handles btnimprimir_sticker.Click

        Try

            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Seleccione un Registro")
            Else
                If (dtg_Listado.ActiveRow.Cells(3).Value.ToString.Length <> 0) Then
                    producto = dtg_Listado.ActiveRow.Cells(1).Value.ToString & "  -  " & dtg_Listado.ActiveRow.Cells(2).Value.ToString
                    lote = dtg_Listado.ActiveRow.Cells(4).Value.ToString
                    fecha_vencimiento = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                    panel_imprimir.Visible = True
                Else
                    msj_advert("Seleccione un Registro")
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim lote As String = ""
    Dim producto As String = ""
    Dim fecha_vencimiento As String = ""
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            Dim tabla As DataTable = New DataTable()
            Dim column As DataColumn
            Dim row As DataRow
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Lote"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "Producto"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "FechaVencimiento"
            tabla.Columns.Add(column)

            For x = 1 To CInt(NumericUpDown1.Value)
                row = tabla.NewRow()
                row("Lote") = lote
                row("Producto") = producto
                row("FechaVencimiento") = fecha_vencimiento
                tabla.Rows.Add(row)
            Next

            Dim stiReport1 = New Stimulsoft.Report.StiReport()
            Dim path As String = AppDomain.CurrentDomain.BaseDirectory & "\Reportes\Zebra.mrt"
            stiReport1.Load(path)
            stiReport1.Dictionary.Clear()
            tabla.TableName = "tmp"
            stiReport1.RegData(tabla)
            stiReport1.Dictionary.Synchronize()
            stiReport1.Render()

            If (ckselecprint.Checked) Then
                stiReport1.Show()
            Else
                Dim printersetiings1 As PrinterSettings = New PrinterSettings()
                If (FI_Sede = "MOTUPE") Then
                    printersetiings1.PrinterName = "Godex Almacen"
                Else
                    printersetiings1.PrinterName = "Godex Almacen Olmos"
                End If

                'printersetiings1.PrinterName = nombre_impresora
                stiReport1.Print(False, printersetiings1)
            End If


            panel_imprimir.Visible = False
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub

    Private Sub btnregularizar_Click(sender As Object, e As EventArgs) Handles btnregularizar.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FAjusteLote
                f.txtproducto.Text = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                f.txtlote.Text = dtg_Listado.ActiveRow.Cells(4).Value.ToString
                f.categoria = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f.undmedida = dtg_Listado.ActiveRow.Cells(20).Value.ToString
                f.codlote = dtg_Listado.ActiveRow.Cells(3).Value.ToString
                f.codprod = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                f.dtfecha_vencimiento.Value = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                f.ShowDialog()
                btnactualizar.PerformClick()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click_1(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Try
            Dim f As New FReportesLotes
            f.ShowDialog()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub Generar_Dashboard()
        Try
            Dim archivo As String = Application.StartupPath & "\DashoardsExcel\ControlLotes.xlsx"
            Dim ruta_destino As String = ""
            Dim MyComputer = New Microsoft.VisualBasic.Devices.Computer

            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    ruta_destino = FolderBrowserDialog1.SelectedPath & "\Dashboard_ControlLotes" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    MyComputer.FileSystem.CopyFile(archivo, ruta_destino)


                    Dim fila As Integer = 1
                    Using package As ExcelPackage = New ExcelPackage(New FileInfo(ruta_destino))
                        Dim worksheet = package.Workbook.Worksheets("Data")

                        For Each row As DataRow In tb_tmp.Rows
                            If (CDec(CStr(row(9).ToString())) > 0) Then

                                fila = fila + 1

                                worksheet.Cells(fila, 1).Value = CStr(row(0).ToString())
                                worksheet.Cells(fila, 2).Value = CStr(row(1).ToString())
                                worksheet.Cells(fila, 3).Value = CStr(row(2).ToString())
                                worksheet.Cells(fila, 4).Value = CStr(row(3).ToString())
                                worksheet.Cells(fila, 5).Value = CStr(row(4).ToString())
                                worksheet.Cells(fila, 6).Value = CStr(row(5).ToString())

                                If (row(7).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 7).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 7).Value = IIf(row(7).ToString().Length = 0, CDec(0), CDec(row(7).ToString()))
                                End If

                                If (row(8).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 8).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 8).Value = IIf(row(8).ToString().Length = 0, CDec(0), CDec(row(8).ToString()))
                                End If

                                If (row(9).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 9).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 9).Value = IIf(row(9).ToString().Length = 0, CDec(0), CDec(row(9).ToString()))
                                End If
                                worksheet.Cells(fila, 10).Value = CStr(row(10).ToString())
                            End If
                        Next

                        package.Save()
                    End Using

                    'msj_ok("Se Generó Corretamente")
                    System.Diagnostics.Process.Start(ruta_destino)
                End If
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btndashboard_Click(sender As Object, e As EventArgs) Handles btndashboard.Click
        Generar_Dashboard()
    End Sub
End Class