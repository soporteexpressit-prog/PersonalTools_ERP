Imports System.Data
Imports System.Globalization
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmPptoProyeccion
    Public codigo As Integer = 0
    Public sede As String = ""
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

        For x = 0 To dtg_istado_motupe.Rows.Count - 1
            Dim precio As Decimal = 1
            Dim numeroColumnas As Integer = dtg_istado_motupe.DisplayLayout.Bands(0).Columns.Count
            Dim cant As Decimal = 0
            For i = 6 To numeroColumnas - 3

                cant += IIf(dtg_istado_motupe.Rows(x).Cells(i).Value.ToString.Length = 0, 0, dtg_istado_motupe.Rows(x).Cells(i).Value.ToString)
            Next
            dtg_istado_motupe.Rows(x).Cells("total_cant").Value = cant
            dtg_istado_motupe.Rows(x).Cells("total_valorizado").Value = cant * precio
        Next



        Total()
    End Sub

    Private Sub GuardarCambios(dtg As UltraGrid)
        If dtg.Rows.Count > 0 Then
            dtg.Refresh()
            Dim currentCell As UltraGridCell = dtg.ActiveCell

            'Remover el focus de la celda actual
            If currentCell IsNot Nothing Then
                currentCell.Selected = False
                dtg.ActiveRow.Selected = False
            End If

            Dim tabla As New DataTable()
            tabla.Columns.Add("cantidad", GetType(Decimal))
            tabla.Columns.Add("fecha", GetType(Date))
            tabla.Columns.Add("ProgramaId", GetType(String))
            cn_fundo.Cn_ReiniciarPpto(codigo)

            Dim cantidadCadena As String = "cantidad"
            Dim numeroColumnas As Integer = dtg.DisplayLayout.Bands(0).Columns.Count
            For x = 0 To dtg.Rows.Count - 1
                Dim cellcodigo As String = dtg.Rows(x).Cells(1).Value.ToString
                For i = 6 To numeroColumnas - 3
                    Dim cell As UltraGridCell = dtg.Rows(x).Cells(dtg.DisplayLayout.Bands(0).Columns(i).Key)
                    Dim cellvalue As Decimal = cell.Value
                    If (cellvalue > 0.0) Then
                        Dim fecha As Date = dtg.DisplayLayout.Bands(0).Columns(i).Key.ToString
                        tabla.Rows.Add(cellvalue.ToString, fecha, cellcodigo.ToString)
                    End If
                Next
            Next

            For Each row As DataRow In tabla.Rows
                cn_fundo.Cn_ActualizarPpto(codigo, row(cantidadCadena).ToString, row("fecha").ToString, row("ProgramaId").ToString)
            Next
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            GuardarCambios(dtg_istado_motupe)
            msj_ok("SE GUARDO CORRECTAMENTE")
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub FrmPptoProyeccion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtcampaña.Text = sede
        txtarea.Text = area
        txtpinicio.Text = pinicio
        txtpfin.Text = pfin
        tipo_consulta = 0
        Consultar()
    End Sub


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Dim f As New FrmPptoRegItems
        f.codigo = codigo
        f.ShowDialog()
        If (VP_NewRegist) Then
            tipo_consulta = 1
            Consultar()
        End If
    End Sub


    Private Sub dtg_istado_motupe_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_istado_motupe.InitializeLayout
        Try
            e.Layout.UseFixedHeaders = True
            dtg_istado_motupe.UpdateMode = UpdateMode.OnRowChangeOrLostFocus
            Dim numeroColumnas As Integer = dtg_istado_motupe.DisplayLayout.Bands(0).Columns.Count
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Programa"
                .Columns(2).Width = 130
                .Columns(2).CellClickAction = CellClickAction.RowSelect
                .Columns(2).Header.Fixed = True
                .Columns(3).Header.Caption = "LineaAccion"
                .Columns(3).Width = 130
                .Columns(3).CellClickAction = CellClickAction.RowSelect
                .Columns(3).Header.Fixed = True
                .Columns(4).Header.Caption = "AccionesEstrategicas"
                .Columns(4).Width = 140
                .Columns(4).CellClickAction = CellClickAction.RowSelect
                .Columns(4).Header.Fixed = True
                .Columns(5).Header.Caption = "Indicadores"
                .Columns(5).Width = 260
                .Columns(5).CellClickAction = CellClickAction.RowSelect
                .Columns(5).Header.Fixed = True
                .Columns("total_cant").Header.Caption = "Total Cantidad"
                .Columns("total_cant").CellClickAction = CellClickAction.RowSelect
                .Columns("total_cant").Format = "###,###,##0.00"
                .Columns("total_cant").Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin
                .Columns("total_cant").CellAppearance.TextHAlign = HAlign.Right
                .Columns("total_valorizado").Header.Caption = "Total Valorizado $"
                .Columns("total_valorizado").CellClickAction = CellClickAction.RowSelect
                .Columns("total_valorizado").Format = "###,###,##0.00"
                .Columns("total_valorizado").CellAppearance.TextHAlign = HAlign.Right
                .Columns("total_valorizado").Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin

                Dim x As Integer = 1
                For i = 6 To numeroColumnas - 3
                    .Columns(i).Format = "###,###,##0.00"
                    .Columns(i).Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin
                    .Columns(i).CellAppearance.TextHAlign = HAlign.Right

                    Dim fecha As Date = CDate(.Columns(i).Header.Caption.ToString).ToShortDateString
                    Dim numeroSemana As Integer = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(fecha, CalendarWeekRule.FirstDay, DayOfWeek.Sunday)
                    .Columns(i).Header.Caption = "Sem. " & numeroSemana.ToString
                    .Columns(i).Header.ToolTipText = MonthName(Month(fecha), False).ToString
                    x += 1
                Next
                basicas.Totales_Formato(dtg_istado_motupe, e, 1)
                For i = 6 To numeroColumnas - 1
                    basicas.SumarTotales_Formato(dtg_istado_motupe, e, i)
                Next
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub dtg_istado_motupe_BeforeEnterEditMode(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtg_istado_motupe.BeforeEnterEditMode
        Dim activeCell = dtg_istado_motupe.ActiveCell
        If (activeCell.Column.Key = "Programa" AndAlso activeCell.Row.Index = 0) OrElse (activeCell.Column.Key = "LineaAccion" AndAlso activeCell.Row.Index = 1) OrElse (activeCell.Column.Key = "AccionesEstrategicas" AndAlso activeCell.Row.Index = 2) OrElse (activeCell.Column.Key = "Indicadores" AndAlso activeCell.Row.Index = 3) OrElse (activeCell.Column.Key = "total_cant" AndAlso activeCell.Row.Index = 5) OrElse (activeCell.Column.Key = "total_valorizado" AndAlso activeCell.Row.Index = 6) Then
            ' Anular la entrada en modo de edición
            e.Cancel = True
        End If

    End Sub
    Sub salir_edicion_motupe()
        With dtg_istado_motupe.ActiveRow
            Dim precio As Decimal = 1
            Dim numeroColumnas As Integer = dtg_istado_motupe.DisplayLayout.Bands(0).Columns.Count
            Dim cant As Decimal = 0
            For i = 6 To numeroColumnas - 3
                cant += IIf(.Cells(i).Value.ToString.Length = 0, 0, .Cells(i).Value.ToString)
            Next
            .Cells("total_cant").Value = cant
            .Cells("total_valorizado").Value = cant * precio
        End With
        Total()
    End Sub
    Private Sub dtg_istado_motupe_AfterExitEditMode(sender As Object, e As EventArgs) Handles dtg_istado_motupe.AfterExitEditMode
        Try
            salir_edicion_motupe()
        Catch ex As Exception

        End Try
    End Sub

    Sub Total()
        Try
            Dim tmotupe As Decimal = 0.0
            For i = 0 To dtg_istado_motupe.Rows.Count - 1
                tmotupe += IIf(dtg_istado_motupe.Rows(i).Cells("total_valorizado").Value.ToString.Length = 0, 0, dtg_istado_motupe.Rows(i).Cells("total_valorizado").Value.ToString)
            Next
            txttmotupe.Text = tmotupe.ToString("C").Replace("S/", "")


        Catch ex As Exception

        End Try
    End Sub
    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            ToolStrip2.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim tb_motupe As New DataTable
    Dim tipo_consulta As Integer
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            tb_motupe = cn_fundo.Cn_ConsultarProyeccionPptoxAreas(codigo).Copy


            e.Result = VP_NewCod
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            Ptbx_Cargando.Visible = False
            ToolStrip1.Enabled = True
            ToolStrip2.Enabled = True
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                msj_advert("Error al Cargar los Datos")
                ToolStrip1.Enabled = True
                ToolStrip2.Enabled = True
            Else
                If (tipo_consulta = 0) Then
                    dtg_istado_motupe.DataSource = tb_motupe
                    calular_cant_todos()
                    crear_grupos(dtg_istado_motupe)
                ElseIf tipo_consulta = 1 Then
                    dtg_istado_motupe.DataSource = tb_motupe
                    calular_cant_todos()
                    crear_grupos(dtg_istado_motupe)
                Else
                    calular_cant_todos()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub crear_grupos(tabla As Infragistics.Win.UltraWinGrid.UltraGrid)
        If (tipo <> "DIRECTOS") Then

            If tabla.Rows.Count <= 0 Then
                Return
            End If


            tabla.DisplayLayout.Bands(0).Groups.Clear()
            Dim band As UltraGridBand = tabla.DisplayLayout.Bands(0)
            band.RowLayoutStyle = RowLayoutStyle.GroupLayout
            Dim group1 As UltraGridGroup = band.Groups.Add("", "")

            band.Columns(0).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(2).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(3).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(4).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(5).RowLayoutColumnInfo.ParentGroup = group1
            band.Columns(6).RowLayoutColumnInfo.ParentGroup = group1
            Dim numeroColumnas As Integer = tabla.DisplayLayout.Bands(0).Columns.Count
            Dim primer_año As String = Year(CDate(tabla.DisplayLayout.Bands(0).Columns(6).Key))
            Dim segundo_año As String = Year(CDate(tabla.DisplayLayout.Bands(0).Columns(numeroColumnas - 3).Key))

            Dim group2 As UltraGridGroup = band.Groups.Add(primer_año, primer_año)
            Dim group3 As UltraGridGroup
            If (primer_año <> segundo_año) Then
                group3 = band.Groups.Add(segundo_año, segundo_año)
            End If


            For i = 6 To numeroColumnas - 3
                Dim año As String = Year(CDate(tabla.DisplayLayout.Bands(0).Columns(i).Key)).ToString
                If (año = primer_año) Then
                    band.Columns(i).RowLayoutColumnInfo.ParentGroup = group2
                Else
                    If (Year(CDate(txtpinicio.Text)) <> Year(CDate(txtpfin.Text))) Then
                        band.Columns(i).RowLayoutColumnInfo.ParentGroup = group3
                    End If

                End If


            Next

            Dim group4 As UltraGridGroup = band.Groups.Add("", "")
            band.Columns(numeroColumnas - 2).RowLayoutColumnInfo.ParentGroup = group4
            band.Columns(numeroColumnas - 1).RowLayoutColumnInfo.ParentGroup = group4
        End If
    End Sub


    Private Sub dtg_istado_motupe_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs) Handles dtg_istado_motupe.BeforeCellUpdate
        Dim newvalue As Object = e.NewValue
        If (e.Cell.Column.Key <> "tipo") Then

            If newvalue Is Nothing OrElse IsNumeric(newvalue) Then
                Return
            End If
            msj_advert("El valor deber ser Numérico")
            e.Cancel = True
        End If
    End Sub
    Private Sub dtglistado_olmos_BeforeCellUpdate(sender As Object, e As BeforeCellUpdateEventArgs)
        If (e.Cell.Column.Key <> "tipo") Then
            Dim newvalue As Object = e.NewValue
            If newvalue IsNot Nothing AndAlso Not IsNumeric(newvalue) Then
                msj_advert("El valor deber ser Numérico")
                e.Cancel = True
            End If
        End If
    End Sub
    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click

        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Presupuesto", dtg_istado_motupe)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btneliminar_motupe_Click(sender As Object, e As EventArgs) Handles btneliminar_motupe.Click
        Try
            If (dtg_istado_motupe.Rows.Count > 0) Then
                If (dtg_istado_motupe.ActiveRow.Cells(1).Value.ToString.Length = 0) Then
                    msj_advert("Seleccione un Registro")
                Else
                    Dim msj As String
                    msj = cn_fundo.Cn_EliminarItemPpto(codigo, dtg_istado_motupe.ActiveRow.Cells(1).Value.ToString)
                    msj_ok(msj)
                    tipo_consulta = 1
                    Consultar()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub CheckBoxX1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxX1.CheckedChanged
        If (CheckBoxX1.Checked) Then
            dtg_istado_motupe.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_istado_motupe.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_istado_motupe.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_istado_motupe.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub
End Class