Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmCuentasxCobrar
    Private _dtf1 As Date
    Private _dtf2 As Date
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _dtf1 = dtfecha1.Value
            _dtf2 = dtfecha2.Value
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoMovInventario
            Dim cn As New CnMovInventario
            obj.Proyecto = txtproyecto.Text
            obj.Proveedor = txtproveedor.Text
            obj.Concepto = txtconcepto.Text
            obj.F1 = _dtf1
            obj.F2 = _dtf2
            obj.Todos = IIf(cktodos.Checked, 0, 1)
            obj.Tipocta = VP_TipoCta
            e.Result = cn.Cn_ConsultarCtasxCobrar(obj)
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert(e.Error.Message)
        Else
            Dim set1 As New DataSet
            set1 = CType(e.Result, DataSet)
            Dim relation1 As New DataRelation("tabla_relacion_32", set1.Tables.Item(0).Columns.Item(0), set1.Tables.Item(1).Columns.Item(1), False)

            [set1].Relations.Add(relation1)
            dtg_Listado.DataSource = set1

            Colorear()

        End If
    End Sub



    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            VP_TipoCta = "POR COBRAR"
            WindowState = Windows.Forms.FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
            dtfecha1.Value = Now.Date
            dtfecha2.Value = Now.Date
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado

                If (e.Cell.Column.Key = "btnverdocumento") Then

                    If (.ActiveRow.Cells(18).Value.ToString = "SIN ADJUNTO") Then
                        msj_advert("EL REGISTRO NO TIENE DOCUMENTO EN ADJUNTO")
                        Return
                    Else
                        Dim pdfData As Byte() = DirectCast(.ActiveRow.Cells(19).Value, Byte())
                        If pdfData IsNot Nothing AndAlso pdfData.Length > 0 Then
                            Dim tempFilePath As String = "documento.pdf" ' Cambia esto al nombre y ruta temporal deseada

                            File.WriteAllBytes(tempFilePath, pdfData)
                            Process.Start(tempFilePath) ' Abre el archivo PDF con la aplicación predeterminada
                        Else
                            MessageBox.Show("No se encontró el archivo PDF en la base de datos.")
                        End If
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            'basicas.TablaAutoTamañoColumna(dtg_Listado)
            With e.Layout.Bands(0)
                .Columns(15).Format = "#,#0.000"
                .Columns(15).CellAppearance.TextHAlign = HAlign.Right
                '.Columns(18).Header.VisiblePosition = 2
                .Columns(0).Hidden = True
                .Columns(7).Hidden = True
                '.Columns(3).Hidden = True
                .Columns(5).Hidden = True
                .Columns(12).Hidden = True
                .Columns(17).Hidden = True
                .Columns(19).Hidden = True
                .Columns(23).Hidden = True
                '.Columns(24).Header.VisiblePosition = 1
                .Columns(24).Width = 90
                .Columns("codsede").Hidden = True
                .Columns("codmoneda").Hidden = True

                .Columns(15).Header.VisiblePosition = 13
                .Columns(27).Header.VisiblePosition = 14
                .Columns(28).Header.VisiblePosition = 15
                .Columns(29).Header.VisiblePosition = 16
                .Columns(27).Format = "#,#0.000"
                .Columns(27).CellAppearance.TextHAlign = HAlign.Right
                .Columns(28).Format = "#,#0.000"
                .Columns(28).CellAppearance.TextHAlign = HAlign.Right
                .Columns(29).Format = "#,#0.000"
                .Columns(29).CellAppearance.TextHAlign = HAlign.Right
            End With
            With e.Layout.Bands(1)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Hidden = True
                .Columns(2).Hidden = True
                .Columns(1).Hidden = True
                .Columns(8).Header.VisiblePosition = 4
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 15)
            basicas.SumarTotales_Formato(dtg_Listado, e, 27)
            basicas.SumarTotales_Formato(dtg_Listado, e, 28)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(1).Value.ToString
                Dim estado_archivo As String = dtg_Listado.Rows(index).Cells(20).Value.ToString
                Dim estado_archivo1 As String = dtg_Listado.Rows(index).Cells(21).Value.ToString
                Dim estado_archivo2 As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
                basicas.EstiloKhaki(dtg_Listado, index, 15)
                basicas.EstiloKhaki(dtg_Listado, index, 27)
                basicas.EstiloKhaki(dtg_Listado, index, 28)
                If (estado_archivo = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtg_Listado, index, 20)
                Else
                    basicas.EstiloVerde(dtg_Listado, index, 20)
                End If

                If (estado_archivo1 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtg_Listado, index, 21)
                Else
                    basicas.EstiloVerde(dtg_Listado, index, 21)
                End If

                If (estado_archivo2 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtg_Listado, index, 22)
                Else
                    basicas.EstiloVerde(dtg_Listado, index, 22)
                End If


                If (estado = "PENDIENTE") Then
                    basicas.EstiloRojo(dtg_Listado, index, 1)
                ElseIf (estado = "FINALIZADO") Then
                    basicas.EstiloVerde(dtg_Listado, index, 1)
                ElseIf (estado = "EN EJECUCION") Then
                    basicas.EstiloNaranja(dtg_Listado, index, 1)
                Else
                    basicas.EstiloNegro(dtg_Listado, index, 1)
                End If
            Next
        End If
    End Sub


    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click


        ConsultarItems()

    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        'Validamos sin existen registros, si es asi exportamos a excel toda la lista de la grilla
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Listado de Movimientos de Cuentas " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub




    Private Sub btn_anular_transferencias_Click(sender As Object, e As EventArgs) Handles btn_anular.Click
        'Try
        '    If (dtg_Listado.Rows.Count > 0) Then
        '        With dtg_Listado.ActiveRow

        '            If (.Cells("Motivo").Value <> "TRANSFERENCIAS ENTRE ALMACENES") Then
        '                msj_advert("Debe seleccionar una Transferencia")
        '                Return
        '            End If

        '            If (.Cells("Estado").Value = "EN EJECUCION" And .Cells("Estado").Value = "FINALIZADO" And .Cells("Estado").Value = "ANULADO") Then
        '                msj_advert("Debe seleccionar una Orden de Servicio Pendiente de Ejecución")
        '            Else

        '                If (.Cells(17).Value <> FI_DniUsuario) Then
        '                    msj_advert("Orden de Servicio no puede ser Anulado por que le pertence a otro Usuario")
        '                Else
        '                    'Dim f As New v1_FAprobarTransferencia
        '                    'f.codmov = .Cells(0).Value.ToString
        '                    'f.Text = "ANULAR ORDEN DE SERVICIO"
        '                    'f.aprobar = False
        '                    'VP_Consular = False
        '                    'f.ShowDialog()

        '                    'If (VP_Consular = True) Then
        '                    '    ConsultarItems()
        '                    'End If
        '                End If
        '            End If
        '        End With
        '    End If

        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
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



    Private Sub btn_nuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New v1_FrmRegMovCta(0)
            f.codigo = 0
            f.tipocta = "PC"
            f.codcta_ingreso_referencia = 0
            f.ShowDialog()
            ConsultarItems()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow
                    If (.Cells(1).Value.ToString.Length > 0) Then
                        If (.Cells(1).Value.ToString = "PENDIENTE") Then
                            If (.Cells(19).Value.ToString <> FI_DniUsuario) Then
                                msj_advert("Orden de Servicio no puede ser Editado por que le pertence a otro Usuario")
                            Else
                                Dim f As New v1_FrmRegMovCta(0)
                                f.codigo = .Cells(0).Value
                                f.tipocta = "PC"
                                f.codcta_ingreso_referencia = 0
                                f.ShowDialog()
                                ConsultarItems()
                            End If
                        Else
                            msj_advert("La Orden de Servicio no puede ser Editada")
                        End If
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length > 0) Then
                    Dim f As New v1_FrmRegMovCta(0)
                    f.codigo = 0
                    f.tipocta = "PP"
                    f.codcta_ingreso_referencia = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                    f.ShowDialog()
                    ConsultarItems()
                Else
                    msj_advert("Seleccione una Cuenta por Cobrar")
                End If
            Else
                msj_advert("Seleccione una Cuenta por Cobrar")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow
                    If (.Cells(24).Value.ToString = "NO") Then

                        Dim f As New v1_FrmRegAbonos
                        f.codcta = .Cells(0).Value
                        f.tdeuda = .Cells(28).Value
                        f.codsede = .Cells("codsede").Value
                        f.codmoneda = .Cells("codmoneda").Value
                        f.tipocta = "PC"
                        f.ShowDialog()
                        ConsultarItems()
                    Else
                        msj_advert("La Cuenta ya fue LIQUIDADA")
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnverarchivos_Click(sender As Object, e As EventArgs) Handles btnverarchivos.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow
                    If (.Cells(1).Value.ToString.Length > 0) Then
                        Dim f As New v1_FrmVerArchivosMovCta
                        f.codigo = .Cells(0).Value
                        f.ShowDialog()
                        ConsultarItems()
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnverabonos_Click(sender As Object, e As EventArgs) Handles btnverabonos.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                With dtg_Listado.ActiveRow
                    If (.Cells(1).Value.ToString.Length > 0) Then
                        Dim f As New v1_FrmVerAbonos
                        f.codcta = .Cells(0).Value
                        f.ShowDialog()
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class