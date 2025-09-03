
Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport
Imports OfficeOpenXml

Public Class FControlConsumo_vs_Programado
    Dim f1 As String = ""
    Dim f2 As String = ""
    Dim tb_tmp As New DataTable
    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try
            Dim cn As New CnIncidencia
            e.Result = cn.Cn_Cons_SinRotacion_ConsumovsProgramado()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btn_buscar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            tb_tmp = New DataTable
            tb_tmp.TableName = "tmp"
            tb_tmp = CType(e.Result, DataTable)
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            If (dtg_Listado.Rows.Count > 0) Then

                'Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
                'band.RowLayoutStyle = RowLayoutStyle.GroupLayout
                'band.Groups.Clear()
                'Dim group1 As UltraGridGroup = band.Groups.Add("MyGroup1", "")
                'band.Columns(0).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(2).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(3).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(4).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(5).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(6).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(7).RowLayoutColumnInfo.ParentGroup = group1
                'band.Columns(8).RowLayoutColumnInfo.ParentGroup = group1

                'Dim group2 As UltraGridGroup = band.Groups.Add("MyGroup2", "Programado")
                'band.Columns(8).RowLayoutColumnInfo.ParentGroup = group2
                'band.Columns(9).RowLayoutColumnInfo.ParentGroup = group2
                'band.Columns(10).RowLayoutColumnInfo.ParentGroup = group2
                'band.Columns(11).RowLayoutColumnInfo.ParentGroup = group2
                'band.Columns(12).RowLayoutColumnInfo.ParentGroup = group2
                'band.Columns(13).RowLayoutColumnInfo.ParentGroup = group2

                'Dim group3 As UltraGridGroup = band.Groups.Add("MyGroup3", "")
                'band.Columns(14).RowLayoutColumnInfo.ParentGroup = group3

                'band.Columns("agricola").RowLayoutColumnInfo.SpanY = 4
                Colorear()
                Conteo()
            End If
        End If
    End Sub
    Sub Conteo()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            Dim num_sin_programacion As Integer = 0
            Dim num_con_programacion As Integer = 0
            Dim num_con_consumo As Integer = 0
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1

                Dim fecha_programacion_consumo As String = dtg_Listado.Rows(index).Cells(12).Value.ToString

                Dim ejecutado As String = dtg_Listado.Rows(index).Cells(17).Value.ToString
                'Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
                'Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString

                If (fecha_programacion_consumo.Length = 0) Then
                    num_sin_programacion += 1
                Else
                    num_con_programacion += 1
                End If
                If (ejecutado.Length > 0) AndAlso (CDec(ejecutado) > 0) Then
                    num_con_consumo += 1
                End If
            Next
            lblsin_programacion.Text = num_sin_programacion.ToString
            lblcon_programacion.Text = num_con_programacion.ToString
            lblcon_consumo.Text = num_con_consumo.ToString
        End If
    End Sub
    Sub Colorear()
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim porcentaje As Integer = Convert.ToInt32(dtg_Listado.Rows(index).Cells(19).Value.ToString.Replace("%", ""))

                If (porcentaje = 100) Then
                    Dim i As Integer = 19
                    basicas.EstiloVerde(dtg_Listado, index, i)
                ElseIf (porcentaje = 0) Then
                    Dim i As Integer = 19
                    basicas.EstiloRojo(dtg_Listado, index, i)

                Else
                    Dim i As Integer = 5


                    i = 19
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Coral
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Coral
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Coral
                End If

            Next
        End If
    End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 80
                .Columns(3).Width = 60
                .Columns(5).Width = 260

                .Columns(1).Header.Fixed = True
                .Columns(2).Header.Fixed = True
                .Columns(3).Header.Fixed = True
                .Columns(4).Header.Fixed = True
                .Columns(5).Header.Fixed = True
                .Columns(6).Header.Fixed = True
                .Columns(7).Header.Fixed = True
                .Columns(8).Header.Fixed = True
                .Columns(9).Header.Fixed = True
                .Columns(10).Hidden = True
                .Columns(11).Hidden = True
                .Columns(12).Hidden = True
                .Columns(13).Hidden = True
                .Columns(9).Hidden = True
                .Columns(9).Header.ToolTipText = "Fecha Corte"
                .Columns(12).Header.ToolTipText = "Fecha Inicio Consumo Programado"
                .Columns(13).Header.ToolTipText = "Fecha Fin Consumo Programado"
                .Columns(14).Header.ToolTipText = "Cantidad Consumo Programado"
                .Columns(15).Header.ToolTipText = "Valorizado $ Consumo Programado"
                .Columns(16).Header.ToolTipText = "Valorizado $ Ejecutado"
            End With
            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False

            basicas.Totales_Formato(dtg_Listado, e, 2)
            basicas.SumarTotales_Formato(dtg_Listado, e, 7)
            basicas.SumarTotales_Formato(dtg_Listado, e, 8)

            basicas.SumarTotales_Formato(dtg_Listado, e, 14)
            basicas.SumarTotales_Formato(dtg_Listado, e, 15)

            basicas.SumarTotales_Formato(dtg_Listado, e, 17)
            basicas.SumarTotales_Formato(dtg_Listado, e, 18)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Control SinRotacion ConsumovsProgramado " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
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
    Private Sub Generar_Dashboard()
        Try
            Dim archivo As String = Application.StartupPath & "\DashoardsExcel\SinRotacionCosumovsProgramado.xlsx"
            Dim ruta_destino As String = ""
            Dim MyComputer = New Microsoft.VisualBasic.Devices.Computer

            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    ruta_destino = FolderBrowserDialog1.SelectedPath & "\Dashboard_ConsumoSinRotacion " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    MyComputer.FileSystem.CopyFile(archivo, ruta_destino)


                    Dim fila As Integer = 1
                    Using package As ExcelPackage = New ExcelPackage(New FileInfo(ruta_destino))
                        Dim worksheet = package.Workbook.Worksheets("Data")

                        For Each row As DataRow In tb_tmp.Rows
                            If (CDec(CStr(row(7).ToString())) > 0) Then
                                fila = fila + 1

                                worksheet.Cells(fila, 1).Value = CStr(row(1).ToString())
                                worksheet.Cells(fila, 2).Value = CStr(row(2).ToString())
                                worksheet.Cells(fila, 3).Value = CStr(row(3).ToString())
                                worksheet.Cells(fila, 4).Value = CStr(row(4).ToString())
                                worksheet.Cells(fila, 5).Value = CStr(row(5).ToString())
                                If (row(6).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 6).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 6).Value = IIf(row(6).ToString().Length = 0, CDec(0), CDec(row(6).ToString()))
                                End If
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
                                worksheet.Cells(fila, 9).Value = CStr(row(9).ToString())
                                worksheet.Cells(fila, 10).Value = CStr(row(0).ToString())
                                worksheet.Cells(fila, 11).Value = CStr(row(10).ToString()) 'TIPO SIN ROTACION
                                worksheet.Cells(fila, 12).Value = CStr(row(12).ToString())
                                worksheet.Cells(fila, 13).Value = CStr(row(13).ToString())
                                If (row(14).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 14).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 14).Value = IIf(row(14).ToString().Length = 0, CDec(0), CDec(row(14).ToString()))
                                End If
                                If (row(15).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 15).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 15).Value = IIf(row(15).ToString().Length = 0, CDec(0), CDec(row(15).ToString()))
                                End If

                                If (row(16).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 16).Value = "NO ASIGNADO"
                                Else
                                    worksheet.Cells(fila, 16).Value = CStr(row(16).ToString())
                                End If

                                If (row(17).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 17).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 17).Value = IIf(row(17).ToString().Length = 0, CDec(0), CDec(row(17).ToString()))
                                End If
                                If (row(18).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 18).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 18).Value = IIf(row(18).ToString().Length = 0, CDec(0), CDec(row(18).ToString()))
                                End If
                                worksheet.Cells(fila, 19).Value = CStr(row(19).ToString()).Replace("%", "")

                                If (row(12).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 20).Value = "NO"
                                Else
                                    worksheet.Cells(fila, 20).Value = "SI"
                                End If

                                If (row(20).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 21).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 21).Value = IIf(row(20).ToString().Length = 0, CDec(0), CDec(row(20).ToString()))
                                End If
                                If (row(21).ToString().Length = 0) Then
                                    worksheet.Cells(fila, 22).Value = CDec(0)
                                Else
                                    worksheet.Cells(fila, 22).Value = IIf(row(21).ToString().Length = 0, CDec(0), CDec(row(21).ToString()))
                                End If

                            End If
                        Next

                        package.Save()
                    End Using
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