
Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FMovimientoLotes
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
            e.Result = cn.Cn_ConsultarMovimientoLotesProductos(codlote)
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

            '    Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
            '    band.RowLayoutStyle = RowLayoutStyle.GroupLayout
            '    band.Groups.Clear()
            '    Dim group1 As UltraGridGroup = band.Groups.Add("MyGroup1", "")
            '    band.Columns(0).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(2).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(3).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(4).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(5).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(6).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(7).RowLayoutColumnInfo.ParentGroup = group1

            '    Dim group2 As UltraGridGroup = band.Groups.Add("MyGroup2", "Motupe")
            '    band.Columns(8).RowLayoutColumnInfo.ParentGroup = group2
            '    band.Columns(9).RowLayoutColumnInfo.ParentGroup = group2
            '    band.Columns(10).RowLayoutColumnInfo.ParentGroup = group2

            '    Dim group3 As UltraGridGroup = band.Groups.Add("MyGroup3", "Olmos")
            '    band.Columns(11).RowLayoutColumnInfo.ParentGroup = group3
            '    band.Columns(12).RowLayoutColumnInfo.ParentGroup = group3
            '    band.Columns(13).RowLayoutColumnInfo.ParentGroup = group3

            '    'band.Columns("agricola").RowLayoutColumnInfo.SpanY = 4
            '    'Colorear()
            '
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

    'Sub Colorear()
    '    'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
    '    If (dtg_Listado.Rows.Count > 0) Then
    '        For index As Integer = 0 To dtg_Listado.Rows.Count - 1
    '            'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
    '            Dim num_dias As Integer = Convert.ToInt32(dtg_Listado.Rows(index).Cells(6).Value.ToString)
    '            'Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
    '            'Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
    '            If (num_dias < 0) Then
    '                Dim i As Integer = 4
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '            ElseIf (num_dias > 90) Then
    '                Dim i As Integer = 4
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Green
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '            ElseIf (num_dias > 0 And num_dias < 90) Then
    '                Dim i As Integer = 4
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Orange
    '                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Orange
    '                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

    '                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
    '                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Orange
    '                dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
    '            End If

    '        Next
    '    End If
    'End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            lbltitulo.Text = "Item : " & producto
            lbllote.Text = "N° Lote : " & lote
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(7).Width = 250
                .Columns(8).Width = 250
                .Columns(9).Hidden = True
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Movimiento de Lote", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

End Class