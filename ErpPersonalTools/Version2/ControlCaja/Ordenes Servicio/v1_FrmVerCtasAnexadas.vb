Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmVerCtasAnexadas
    Public codcta As Integer
    Sub Consultar()
        Try
            Dim obj As New CoMovInventario
            Dim cn As New CnMovInventario
            obj.Codigo = codcta

            Dim set1 As New DataSet
            set1 = cn.Cn_ConsultarCtasAnexadasxCodigo(obj)

            ' Verificar si el DataSet tiene al menos tres tablas
            If set1.Tables.Count >= 3 Then
                ' Crear la relación entre la primera tabla y la segunda
                Dim relation1 As New DataRelation("tabla_relacion_1", set1.Tables(0).Columns(0), set1.Tables(1).Columns(1), False)
                set1.Relations.Add(relation1)

                ' Crear la relación entre la tercera tabla y la segunda
                Dim relation2 As New DataRelation("tabla_relacion_2", set1.Tables(2).Columns(0), set1.Tables(1).Columns(1), False)
                set1.Relations.Add(relation2)

                ' Establecer el origen de datos para los controles de datos
                dtgfacturas.DataSource = set1.Tables(0)
                dtggastos.DataSource = set1.Tables(2)

                ' Colorear las filas de los controles de datos
                Colorear()
                ColorearGastos()

                ' Habilitar los controles después de cargar los datos
                GrupoMasOpcionesBusqueda.Enabled = True
                ToolStrip1.Enabled = True
            Else
                ' Si no hay suficientes tablas en el DataSet, mostrar un mensaje de advertencia
                MsgBox("El DataSet no tiene suficientes tablas para establecer relaciones.", MsgBoxStyle.Exclamation)
            End If
        Catch ex As Exception
            ' Manejar cualquier excepción que ocurra durante la consulta o el procesamiento de datos
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Colorear()

        If (dtgfacturas.Rows.Count > 0) Then
            For index As Integer = 0 To dtgfacturas.Rows.Count - 1
                Dim estado As String = dtgfacturas.Rows(index).Cells(1).Value.ToString
                Dim estado_archivo As String = dtgfacturas.Rows(index).Cells(20).Value.ToString
                Dim estado_archivo1 As String = dtgfacturas.Rows(index).Cells(21).Value.ToString
                Dim estado_archivo2 As String = dtgfacturas.Rows(index).Cells(22).Value.ToString
                basicas.EstiloKhaki(dtgfacturas, index, 15)
                basicas.EstiloKhaki(dtgfacturas, index, 27)
                basicas.EstiloKhaki(dtgfacturas, index, 28)
                If (estado_archivo = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtgfacturas, index, 20)
                Else
                    basicas.EstiloVerde(dtgfacturas, index, 20)
                End If

                If (estado_archivo1 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtgfacturas, index, 21)
                Else
                    basicas.EstiloVerde(dtgfacturas, index, 21)
                End If

                If (estado_archivo2 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtgfacturas, index, 22)
                Else
                    basicas.EstiloVerde(dtgfacturas, index, 22)
                End If


                If (estado = "PENDIENTE") Then
                    basicas.EstiloRojo(dtgfacturas, index, 1)
                ElseIf (estado = "FINALIZADO") Then
                    basicas.EstiloVerde(dtgfacturas, index, 1)
                ElseIf (estado = "EN EJECUCION") Then
                    basicas.EstiloNaranja(dtgfacturas, index, 1)
                Else
                    basicas.EstiloNegro(dtgfacturas, index, 1)
                End If
            Next
        End If
    End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            basicas.Formato_Tablas_Grid(dtgfacturas)
            basicas.Formato_Tablas_Grid(dtggastos)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgfacturas.InitializeLayout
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
            basicas.Totales_Formato(dtgfacturas, e, 1)
            basicas.SumarTotales_Formato(dtgfacturas, e, 15)
            basicas.SumarTotales_Formato(dtgfacturas, e, 27)
            basicas.SumarTotales_Formato(dtgfacturas, e, 28)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Facturas", dtgfacturas)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Dispose()
    End Sub
    Sub ColorearGastos()

        If (dtggastos.Rows.Count > 0) Then
            For index As Integer = 0 To dtggastos.Rows.Count - 1
                Dim estado As String = dtggastos.Rows(index).Cells(1).Value.ToString
                Dim estado_archivo As String = dtggastos.Rows(index).Cells(20).Value.ToString
                Dim estado_archivo1 As String = dtggastos.Rows(index).Cells(21).Value.ToString
                Dim estado_archivo2 As String = dtggastos.Rows(index).Cells(22).Value.ToString
                basicas.EstiloKhaki(dtggastos, index, 15)
                basicas.EstiloKhaki(dtggastos, index, 27)
                basicas.EstiloKhaki(dtggastos, index, 28)
                If (estado_archivo = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtggastos, index, 20)
                Else
                    basicas.EstiloVerde(dtggastos, index, 20)
                End If

                If (estado_archivo1 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtggastos, index, 21)
                Else
                    basicas.EstiloVerde(dtggastos, index, 21)
                End If

                If (estado_archivo2 = "SIN ADJUNTO") Then
                    basicas.EstiloRojo(dtggastos, index, 22)
                Else
                    basicas.EstiloVerde(dtggastos, index, 22)
                End If


                If (estado = "PENDIENTE") Then
                    basicas.EstiloRojo(dtggastos, index, 1)
                ElseIf (estado = "FINALIZADO") Then
                    basicas.EstiloVerde(dtggastos, index, 1)
                ElseIf (estado = "EN EJECUCION") Then
                    basicas.EstiloNaranja(dtggastos, index, 1)
                Else
                    basicas.EstiloNegro(dtggastos, index, 1)
                End If
            Next
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Gastos Emitidos", dtggastos)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Dispose()
    End Sub

    Private Sub dtggastos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtggastos.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            'basicas.TablaAutoTamañoColumna(dtg_Listado)
            With e.Layout.Bands(0)
                .Columns(15).Format = "#,#0.000"
                .Columns(15).CellAppearance.TextHAlign = HAlign.Right
                '.Columns(18).Header.VisiblePosition = 2
                .Columns(0).Hidden = True
                '.Columns(3).Hidden = True
                .Columns(5).Hidden = True
                .Columns(12).Hidden = True
                .Columns(7).Hidden = True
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
                .Columns(27).Format = "#,#0.000"
                .Columns(27).CellAppearance.TextHAlign = HAlign.Right
                .Columns(28).Format = "#,#0.000"
                .Columns(28).CellAppearance.TextHAlign = HAlign.Right
                .Columns(29).Hidden = True
            End With
            With e.Layout.Bands(1)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Hidden = True
                .Columns(2).Hidden = True
                .Columns(1).Hidden = True
                .Columns(8).Header.VisiblePosition = 4
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtggastos, e, 1)
            basicas.SumarTotales_Formato(dtggastos, e, 15)
            basicas.SumarTotales_Formato(dtggastos, e, 27)
            basicas.SumarTotales_Formato(dtggastos, e, 28)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class