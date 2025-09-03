
Imports System.Data
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport
Imports OfficeOpenXml

Public Class FControlConsumo_PackingSobrantes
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
            e.Result = cn.Cn_Cons_SobrantesPacking_AvanceConsumo()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            tb_tmp = New DataTable
            tb_tmp.TableName = "tmp"
            tb_tmp = CType(e.Result, DataTable)
            dtg_Listado.DataSource = CType(e.Result, DataTable)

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
                .Columns(1).Width = 110
                .Columns(2).Width = 110
                .Columns(3).Width = 200

                .Columns(4).Width = 90
                .Columns(5).Width = 100
                .Columns(6).Width = 300
                .Columns(7).Width = 90
                .Columns(8).Width = 90
                .Columns(8).CellAppearance.TextHAlign = HAlign.Right
                .Columns(9).Width = 110
                .Columns(9).CellAppearance.TextHAlign = HAlign.Right
                .Columns(10).Width = 110
                .Columns(10).CellAppearance.TextHAlign = HAlign.Right
                .Columns(11).Width = 110
                .Columns(11).CellAppearance.TextHAlign = HAlign.Right
                .Columns(12).Width = 110
                .Columns(12).CellAppearance.TextHAlign = HAlign.Right
                .Columns(13).Width = 110
                .Columns(13).CellAppearance.TextHAlign = HAlign.Right

            End With
            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False

            basicas.Totales_Formato(dtg_Listado, e, 6)

            basicas.SumarTotales_Formato(dtg_Listado, e, 9)
            basicas.SumarTotales_Formato(dtg_Listado, e, 10)
            basicas.SumarTotales_Formato(dtg_Listado, e, 11)
            basicas.SumarTotales_Formato(dtg_Listado, e, 12)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs)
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
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub
    Private Sub Generar_Dashboard()
        Try
            Dim archivo As String = Application.StartupPath & "\DashoardsExcel\SobrantesPackingxCultivo_AvanceConsumo.xlsx"
            Dim ruta_destino As String = ""
            Dim MyComputer = New Devices.Computer

            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    ruta_destino = FolderBrowserDialog1.SelectedPath & "\Dashboard_SobrantesPackingxCultivo_AvanceConsumo " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    MyComputer.FileSystem.CopyFile(archivo, ruta_destino)


                    Dim fila As Integer = 1
                    Using package As ExcelPackage = New ExcelPackage(New FileInfo(ruta_destino))
                        Dim worksheet = package.Workbook.Worksheets("Data")

                        For Each row As DataRow In tb_tmp.Rows

                            fila = fila + 1

                            worksheet.Cells(fila, 1).Value = CStr(row(0).ToString())
                            worksheet.Cells(fila, 2).Value = CStr(row(1).ToString())
                            worksheet.Cells(fila, 3).Value = CStr(row(2).ToString())
                            worksheet.Cells(fila, 4).Value = CStr(row(3).ToString())
                            worksheet.Cells(fila, 5).Value = Date.Parse(row(4).ToString()).ToShortDateString
                            worksheet.Cells(fila, 6).Value = CStr(row(5).ToString())
                            worksheet.Cells(fila, 7).Value = CStr(row(6).ToString())
                            worksheet.Cells(fila, 8).Value = CStr(row(7).ToString())
                            If (row(8).ToString().Length = 0) Then
                                worksheet.Cells(fila, 9).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 9).Value = IIf(row(8).ToString().Length = 0, CDec(0), CDec(row(8).ToString()))
                            End If

                            If (row(9).ToString().Length = 0) Then
                                worksheet.Cells(fila, 10).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 10).Value = IIf(row(9).ToString().Length = 0, CDec(0), CDec(row(9).ToString()))
                            End If

                            If (row(10).ToString().Length = 0) Then
                                worksheet.Cells(fila, 11).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 11).Value = IIf(row(10).ToString().Length = 0, CDec(0), CDec(row(10).ToString()))
                            End If

                            If (row(11).ToString().Length = 0) Then
                                worksheet.Cells(fila, 12).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 12).Value = IIf(row(11).ToString().Length = 0, CDec(0), CDec(row(11).ToString()))
                            End If
                            If (row(12).ToString().Length = 0) Then
                                worksheet.Cells(fila, 13).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 13).Value = IIf(row(12).ToString().Length = 0, CDec(0), CDec(row(12).ToString()))
                            End If

                            If (row(13).ToString().Length = 0) Then
                                worksheet.Cells(fila, 14).Value = CDec(0)
                            Else
                                worksheet.Cells(fila, 14).Value = IIf(row(13).ToString().Length = 0, CDec(0), CDec(row(13).ToString().Replace("%", "")))
                            End If


                        Next

                        'worksheet.Cells("T1").Value = "Ultima Actualización : " + Now.Date.ToShortDateString()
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

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub
End Class