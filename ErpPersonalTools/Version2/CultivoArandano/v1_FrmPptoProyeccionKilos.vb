Imports System.Data
Imports System.Globalization
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class FrmPptoProyeccionKilos
    Public codigo As Integer = 0
    Public codcampaña As String = ""
    Public tipo As String = ""
    Public area As String = ""
    Public pinicio As String = ""
    Public pfin As String = ""
    Dim cn_fundo As New CnFundos
    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Sub calular_cant_todos()
        For x = 0 To dtg_listado.Rows.Count - 1
            Dim numeroColumnas As Integer = Me.dtg_listado.DisplayLayout.Bands(0).Columns.Count
            Dim cant As Decimal = 0
            For i = 5 To numeroColumnas - 2
                cant += IIf(dtg_listado.Rows(x).Cells(i).Value.ToString.Length = 0, 0, dtg_listado.Rows(x).Cells(i).Value.ToString)
            Next
            dtg_listado.Rows(x).Cells("total_cant").Value = cant
        Next
        Total()
    End Sub

    Private Sub GuardarCambios(dtg As UltraGrid)
        If dtg.Rows.Count > 0 Then
            dtg.Refresh()
            Dim currentCell As UltraGridCell = dtg.ActiveCell
            If currentCell IsNot Nothing Then
                currentCell.Selected = False
                dtg.ActiveRow.Selected = False
            End If

            Dim tabla As New DataTable()
            tabla.Columns.Add("cantidad", GetType(Decimal))
            tabla.Columns.Add("fecha", GetType(Date))

            tabla.Columns.Add("codv", GetType(Integer))
            Dim msj As String = ""
            msj = cn_fundo.Cn_ReiniciarKilosProyectados(codigo, FI_DniUsuario)

            Dim cantidadCadena As String = "cantidad"
            Dim numeroColumnas As Integer = dtg.DisplayLayout.Bands(0).Columns.Count
            For x = 0 To dtg.Rows.Count - 1
                Dim cellcodigo As String = dtg.Rows(x).Cells(0).Value.ToString
                For i = 5 To numeroColumnas - 2
                    Dim cell As UltraGridCell = dtg.Rows(x).Cells(dtg.DisplayLayout.Bands(0).Columns(i).Key)
                    Dim cellvalue As Decimal = cell.Value
                    If (cellvalue > 0.0) Then
                        Dim fecha As DateTime = CDate(dtg.DisplayLayout.Bands(0).Columns(i).Key.ToString)
                        tabla.Rows.Add(cellvalue.ToString, fecha, cellcodigo.ToString)
                    End If
                Next
            Next

            For Each row As DataRow In tabla.Rows
                msj = cn_fundo.Cn_ActualizarKilosProyectados(codigo, row(cantidadCadena).ToString, row("fecha").ToString, row("codv").ToString)
            Next
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            GuardarCambios(dtg_listado)
            msj_ok("SE GUARDO CORRECTAMENTE")
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub FrmPptoProyeccion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtcampaña.Text = codcampaña
        txtcultivo.Text = area
        txtpinicio.Text = pinicio
        txtpfin.Text = pfin
        Consultar()
    End Sub
    Sub filtros(tabla As Infragistics.Win.UltraWinGrid.UltraGrid)
        basicas.Filtrar_Tabla(tabla, True)
        Dim numeroColumnas As Integer = tabla.DisplayLayout.Bands(0).Columns.Count
        For i = 0 To numeroColumnas - 1
            tabla.DisplayLayout.Bands(0).Columns(i).AllowRowFiltering = DefaultableBoolean.False
        Next
        tabla.DisplayLayout.Bands(0).Columns(0).AllowRowFiltering = DefaultableBoolean.True
        tabla.DisplayLayout.Bands(0).Columns(1).AllowRowFiltering = DefaultableBoolean.True
        tabla.DisplayLayout.Bands(0).Columns(2).AllowRowFiltering = DefaultableBoolean.True
        tabla.DisplayLayout.Bands(0).Columns(3).AllowRowFiltering = DefaultableBoolean.True
    End Sub

    Private Sub dtg_istado_motupe_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_listado.InitializeLayout
        Try
            ' e.Layout.Bands(0).Summaries.Clear()
            e.Layout.UseFixedHeaders = True
            'dtg_istado_motupe.UpdateMode = Infragistics.Win.UltraWinGrid.UpdateMode.OnCellChangeOrLostFocus

            dtg_listado.UpdateMode = UpdateMode.OnRowChangeOrLostFocus

            Dim numeroColumnas As Integer = Me.dtg_listado.DisplayLayout.Bands(0).Columns.Count
            filtros(dtg_listado)

            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "MÓDULO"
                .Columns(1).Width = 80
                .Columns(1).CellClickAction = CellClickAction.RowSelect
                .Columns(1).Header.Fixed = True
                .Columns(2).Header.Caption = "TURNO"
                .Columns(2).Width = 80
                .Columns(2).CellClickAction = CellClickAction.RowSelect
                .Columns(2).Header.Fixed = True
                .Columns(3).Header.Caption = "LOTE"
                .Columns(3).Width = 80
                .Columns(3).CellClickAction = CellClickAction.RowSelect
                .Columns(3).Header.Fixed = True
                .Columns(4).Header.Caption = "VARIEDAD"
                .Columns(4).Width = 140
                .Columns(4).CellClickAction = CellClickAction.RowSelect
                .Columns(4).Header.Fixed = True

                .Columns("TOTAL_CANT").Header.Caption = "Total Cantidad"
                .Columns("TOTAL_CANT").CellClickAction = CellClickAction.RowSelect
                .Columns("TOTAL_CANT").Format = "###,###,##0.00"
                .Columns("TOTAL_CANT").Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin
                .Columns("TOTAL_CANT").CellAppearance.TextHAlign = HAlign.Right

                Dim x As Integer = 1
                For i = 5 To numeroColumnas - 2
                    .Columns(i).Format = "###,###,##0.00"
                    .Columns(i).Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin
                    .Columns(i).CellAppearance.TextHAlign = HAlign.Right

                    Dim fecha As Date = CDate(.Columns(i).Header.Caption.ToString).ToShortDateString
                    '.Columns(i).Header.Caption = fecha.Year.ToString + "-" + MonthName(Month(fecha), False).ToString
                    If (tipo = "DIRECTOS") Then
                        '.Columns(i).Header.Caption = "Sem. " + x.ToString
                        Dim numeroSemana As Integer = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(fecha, CalendarWeekRule.FirstDay, DayOfWeek.Sunday)

                        .Columns(i).Header.Caption = "Sem. " & numeroSemana.ToString
                    Else
                        .Columns(i).Header.Caption = MonthName(Month(fecha), False).ToString
                    End If
                    x += 1
                Next
                basicas.Totales_Formato(dtg_listado, e, 1)
                For i = 5 To numeroColumnas - 1
                    basicas.SumarTotales_Formato(dtg_listado, e, i)
                Next
            End With

        Catch ex As Exception

        End Try
    End Sub


    Private Sub dtg_istado_motupe_BeforeEnterEditMode(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtg_listado.BeforeEnterEditMode
        Dim activeCell = dtg_listado.ActiveCell
        If (activeCell.Column.Key = "MODULO" AndAlso activeCell.Row.Index = 0) OrElse (activeCell.Column.Key = "TURNO" AndAlso activeCell.Row.Index = 1) OrElse (activeCell.Column.Key = "LOTE" AndAlso activeCell.Row.Index = 2) OrElse (activeCell.Column.Key = "VARIEDAD" AndAlso activeCell.Row.Index = 3) AndAlso (activeCell.Column.Key = "TOTAL_CANT" AndAlso activeCell.Row.Index = 5) Then
            ' Anular la entrada en modo de edición
            e.Cancel = True
        End If

    End Sub
    Sub salir_edicion_motupe()
        With dtg_listado.ActiveRow
            'Dim precio As Decimal = .Cells("precio").Value.ToString
            Dim numeroColumnas As Integer = Me.dtg_listado.DisplayLayout.Bands(0).Columns.Count
            Dim cant As Decimal = 0
            For i = 5 To numeroColumnas - 2
                cant += IIf(.Cells(i).Value.ToString.Length = 0, 0.0, .Cells(i).Value.ToString)
            Next
            .Cells("total_cant").Value = cant
            '.Cells("total_valorizado").Value = cant * precio
        End With
        Total()
    End Sub
    Private Sub dtg_istado_motupe_AfterExitEditMode(sender As Object, e As EventArgs) Handles dtg_listado.AfterExitEditMode
        Try
            salir_edicion_motupe()
        Catch ex As Exception

        End Try
    End Sub

    Sub Total()
        Try
            Dim tmotupe As Decimal = 0.0
            For i = 0 To dtg_listado.Rows.Count - 1
                tmotupe += IIf(dtg_listado.Rows(i).Cells("TOTAL_CANT").Value.ToString.Length = 0, 0, dtg_listado.Rows(i).Cells("TOTAL_CANT").Value.ToString)
            Next


            txttotal.Text = (tmotupe).ToString("#,##0.00")
        Catch ex As Exception

        End Try
    End Sub
    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim tb_motupe As New DataTable
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            tb_motupe = cn_fundo.Cn_ConsultarProyeccionKilosPptoxAreas(codigo).Copy

            e.Result = VP_NewCod
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            Ptbx_Cargando.Visible = False
            ToolStrip1.Enabled = True
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                msj_advert("Error al Cargar los Datos")
                ToolStrip1.Enabled = True
            Else
                dtg_listado.DataSource = tb_motupe
                calular_cant_todos()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtg_istado_motupe_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles dtg_listado.BeforeCellUpdate
        Dim newvalue As Object = e.NewValue
        If (e.Cell.Column.Key <> "tipo") AndAlso newvalue IsNot Nothing AndAlso Not IsNumeric(newvalue) Then
            msj_advert("El valor deber ser Numérico")
            e.Cancel = True
        End If
    End Sub

    Sub CambioChbxTodos(tabla As Infragistics.Win.UltraWinGrid.UltraGrid)
        If (tabla.Rows.Count > 0) Then

            Dim numeroColumnas As Integer = tabla.DisplayLayout.Bands(0).Columns.Count

            With tabla.DisplayLayout
                With .Bands(0)
                    For i = 7 To numeroColumnas - 3
                        .Columns(i).Hidden = ckcantidades.Checked
                    Next
                End With
            End With
        End If
    End Sub


    Private Sub CheckBoxX1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxX1.CheckedChanged
        If (CheckBoxX1.Checked) Then
            dtg_listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_listado.DisplayLayout.GroupByBox.Hidden = False

        Else
            dtg_listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub

    Private Sub CheckBoxX2_CheckedChanged(sender As Object, e As EventArgs) Handles ckcantidades.CheckedChanged
        CambioChbxTodos(dtg_listado)
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        Dim f As New v1_FrmPptoRegLotes
        f.codigo = codigo
        f.cultivo = txtcultivo.Text
        f.producto = True
        f.ShowDialog()
        If (VP_NewRegist) Then
            Consultar()
        End If
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Try
            If (dtg_listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Proyeccion Kilos " & txtcultivo.Text & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Try
            If (dtg_listado.Rows.Count > 0) Then
                If (dtg_listado.ActiveRow.Cells("CODV").Value.ToString.Length = 0) Then
                    msj_advert("Seleccione un Registro")
                Else
                    Dim msj As String
                    msj = cn_fundo.Cn_EliminarItemProyeccionKilos(codigo, dtg_listado.ActiveRow.Cells("codv").Value.ToString)
                    msj_ok(msj)
                    Consultar()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class