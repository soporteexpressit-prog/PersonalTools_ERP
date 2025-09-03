
Imports System.Data
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class FMovimientoInventario
    Public producto As String = ""
    Public codprod As String = ""
    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try
            Dim cn As New CnInventario
            e.Result = cn.Cn_ConsultarKardex_x_producto(codprod)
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
                Dim tipo As String = dtg_Listado.Rows(index).Cells(1).Value.ToString

                If (tipo = "SALIDA") Then

                    Dim i As Integer = 2
                    basicas.EstiloRojo(dtg_Listado, index, i)

                ElseIf (tipo = "INGRESO") Then

                    Dim i As Integer = 2
                    basicas.EstiloVerde(dtg_Listado, index, i)

                End If

            Next

        End If
    End Sub

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            lbltitulo.Text = producto
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 150
                .Columns(1).Width = 100
                .Columns(2).Width = 80
                .Columns(3).Width = 100

                .Columns(4).Width = 100
                .Columns(5).Width = 150
                .Columns(6).Width = 150
                .Columns(7).Width = 100
                .Columns(8).Width = 100
                .Columns(9).Width = 100
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)

            basicas.SumarTotales_Formato(dtg_Listado, e, 2)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Kardex Inventario", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

End Class