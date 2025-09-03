Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmCons_Quejas
    Dim tb_tmp As New DataSet
    Dim eliminar As Boolean = False


    Private Sub Cons_Dream_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date
        basicas.Formato_Tablas_Grid(dtg_Listado)
        Consultar()
    End Sub
    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New Co_Capacitacion
            Dim cn As New CnCapacitacion
            obj.Todos = 0
            obj.Fechainicio = dtfecha1.Value
            obj.Fechafin = dtfecha2.Value
            obj.Rucempresa = FI_RucEmpresa
            tb_tmp = cn.Cn_v1_ConsultarQuejas(obj).Copy
            e.Result = tb_tmp
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btn_buscar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtg_Listado.DataSource = tb_tmp.Tables(0)
            Ptbx_Cargando.Visible = False
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
            Pintar()
        End If
    End Sub
    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Reporte de Quejas " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            'With e.Layout.Bands(0)
            '    Dim vl As ValueList = New ValueList()
            '    vl.ValueListItems.Add(True, "1")
            '    vl.ValueListItems.Add(False, "0")



            '    .Columns(0).Hidden = True

            '    .Columns(1).Header.Caption = "Fecha de Inicio"
            '    .Columns(2).Header.Caption = "Apellidos y Nombres"
            '    .Columns(2).Width = 250
            '    .Columns(3).Header.Caption = "Dni"
            '    .Columns(3).Width = 100
            '    .Columns(4).Header.Caption = "Sede"
            '    .Columns(4).Width = 100
            '    .Columns(5).Header.Caption = "Área"
            '    .Columns(5).Width = 200
            '    .Columns(6).Header.Caption = "SubÁrea"
            '    .Columns(6).Width = 200
            '    .Columns(7).Header.Caption = "Tipo Exámen"
            '    .Columns(7).Width = 200
            '    .Columns(8).Header.Caption = "Tipo Perfil"
            '    .Columns(8).Width = 150
            '    .Columns(9).Header.Caption = "P.S/ con Igv"
            '    .Columns(10).Header.Caption = "Usuario"

            '    .Columns(11).ValueList = vl
            '    .Columns(11).Style = UltraWinGrid.ColumnStyle.CheckBox
            '    .Columns(11).CellClickAction = CellClickAction.Edit
            '    .Columns(11).Header.VisiblePosition = 0
            '    .Columns(17).Header.VisiblePosition = 1

            '    .Columns(20).Header.VisiblePosition = 2


            '    .Columns(18).Header.VisiblePosition = 4
            '    .Columns(19).Header.VisiblePosition = 5

            'End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        'e.Layout.Bands(0).Summaries.Clear()

        'e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
        'Dim Conteo As UltraGridColumn = e.Layout.Bands(0).Columns(1)
        'Dim SumaDuracion As UltraGridColumn = e.Layout.Bands(0).Columns(8)
        'Dim symeryConteo As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarCantidad", SummaryType.Count, Conteo)
        'Dim symerySumaDuracion As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarSutotal", SummaryType.Sum, SumaDuracion)
        'symeryConteo.DisplayFormat = "{0:N2}"
        'symeryConteo.Appearance.TextHAlign = HAlign.Right

        'symerySumaDuracion.DisplayFormat = "{0:N2}"
        'symerySumaDuracion.Appearance.TextHAlign = HAlign.Right

        'e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed

        'e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
        'e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
        'e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
        'e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
        'e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
        'e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
        'e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
        'e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
        'e.Layout.Bands(0).SummaryFooterCaption = "Totales : "
        'e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
        'e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
        'e.Layout.Override.SummaryFooterSpacingAfter = 5
        'e.Layout.Override.SummaryFooterSpacingBefore = 5
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Dim f As New v1_FrmRegQuejas
        VP_NewRegist = False
        f.ShowDialog()
        If (VP_NewRegist) Then
            Consultar()
        End If
    End Sub


    Sub Pintar()

        For i = 0 To dtg_Listado.Rows.Count - 1
            If (dtg_Listado.Rows(i).Cells("Estado").Value = "ATENDIDO") Then

                'For ii = 1 To 1
                With dtg_Listado.Rows(i).Cells("estado")
                    .ActiveAppearance.BackColor = VP_Color_verde
                    .ActiveAppearance.BackColor2 = VP_Color_verde
                    .SelectedAppearance.BackColor = VP_Color_verde
                    .SelectedAppearance.BackColor2 = VP_Color_verde
                    .Appearance.BackColor = VP_Color_verde
                    .Appearance.BackColor2 = VP_Color_verde
                    .ActiveAppearance.ForeColor = Color.White
                    .Appearance.ForeColor = Color.White
                    .SelectedAppearance.ForeColor = Color.White
                End With

                'Next
            Else
                With dtg_Listado.Rows(i).Cells("estado")
                    .SelectedAppearance.BackColor = VP_Color_rojo
                    .SelectedAppearance.BackColor2 = VP_Color_rojo
                    .ActiveAppearance.BackColor = VP_Color_rojo
                    .ActiveAppearance.BackColor2 = VP_Color_rojo
                    .Appearance.BackColor = VP_Color_rojo
                    .Appearance.BackColor2 = VP_Color_rojo
                    .ActiveAppearance.ForeColor = Color.White
                    .SelectedAppearance.ForeColor = Color.White
                    .Appearance.ForeColor = Color.White
                End With

                'Next
            End If
        Next
    End Sub
    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 Then
                If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then

                    With dtg_Listado
                        Dim f As New v1_FrmRegQuejas
                        f.codigo = .ActiveRow.Cells(0).Value.ToString
                        f.ShowDialog()
                    End With

                End If
            Else
                msj_advert("Seleccionar Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnopcion_eliminar_Click(sender As Object, e As EventArgs) Handles btnopcion_eliminar.Click
        seleccionar()
    End Sub
End Class