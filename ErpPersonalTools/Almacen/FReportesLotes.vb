
Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FReportesLotes
    Public producto As String = ""
    Public lote As String = ""
    Public codlote As Integer
    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try
            Dim cn As New CnIncidencia
            e.Result = cn.Cn_Consultar_Reporte_MovimientoLotes(dtfecha1.Value, IIf(rbtingreso.Checked, "I", "S"), txtnrodoc.Text, IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS"))
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            If (dtg_Listado.Rows.Count > 0) Then
                Colorear()
            End If


        End If
    End Sub
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then

            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
                Dim estado_vencido As String = dtg_Listado.Rows(index).Cells(3).Value.ToString
                'Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
                'Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString

                If (estado_vencido = "SALIDA") Then

                    Dim i As Integer = 2
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True


                ElseIf (estado_vencido = "INGRESO") Then

                    Dim i As Integer = 2
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True

                End If

            Next

        End If
    End Sub

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            dtfecha1.Value = Now.Date
            dtfecha1.MaxDate = Now.Date
            basicas.Filtrar_Tabla(dtg_Listado, True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Width = 250
                .Columns(3).Width = 100
                .Columns(4).Width = 100
                .Columns(5).Width = 100
                .Columns(6).Width = 100
                .Columns(7).Width = 100
                .Columns(8).Width = 100
                .Columns(9).Width = 100
                .Columns(10).Width = 100
                .Columns(11).Width = 250
                .Columns(12).Width = 250
                .Columns(13).Hidden = True
                .Columns(14).Width = 250
                .Columns(14).Header.VisiblePosition = 0
                .Columns(15).Header.VisiblePosition = 6
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)

            basicas.SumarTotales_Formato(dtg_Listado, e, 7)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs)
        Consultar()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Movimiento de Lote", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub
End Class