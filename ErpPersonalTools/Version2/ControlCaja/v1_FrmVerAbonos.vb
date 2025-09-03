Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmVerAbonos
    Public codcta As Integer
    Sub Consultar()
        Try
            Dim obj As New CoMovInventario
            Dim cn As New CnMovInventario
            obj.Codigo = codcta
            dtg_Listado.DataSource = cn.Cn_ConsultarAbonos(obj)

            Colorear()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(1).Value.ToString
                basicas.EstiloKhaki(dtg_Listado, index, 15)
                If (estado = "EGRESO") Then
                    basicas.EstiloRojo(dtg_Listado, index, 1)

                Else
                    basicas.EstiloVerde(dtg_Listado, index, 1)

                End If
            Next
        End If
    End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            'basicas.TablaAutoTamañoColumna(dtg_Listado)
            With e.Layout.Bands(0)
                .Columns(17).Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 15)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Abonos", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

End Class