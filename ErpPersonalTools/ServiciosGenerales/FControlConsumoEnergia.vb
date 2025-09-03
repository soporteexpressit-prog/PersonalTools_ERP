
Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FControlConsumoEnergia
    Dim tbtmp As New DataTable
    Sub Consultar()
        Try
            Dim obj As New CoIncidencia
            Dim cn As New CnIncidencia
            'obj.Descripcion = txtnombre.Text
            obj.Estado = IIf(ck_verinactivos.Checked, 1, 0)
            obj.Todos = 1
            obj.Fecha_inicio = dtfecha1.Value
            obj.Fecha2 = dtfecha2.Value
            tbtmp = cn.Cn_ConsultarConsumoEnergia(obj).Copy
            tbtmp.TableName = "tmp"
            dtg_Listado.DataSource = tbtmp

            'Colorear()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            dtfecha1.Value = Now.Date
            dtfecha2.Value = Now.Date
            basicas.Formato_Tablas_Grid(dtg_Listado)

            Consultar()
            'If (FI_DniUsuario = "00000000") Then
            '    btn_anular.Visible = True
            '    ck_verinactivos.Visible = True
            'Else
            '    ck_verinactivos.Visible = False
            '    btn_anular.Visible = False
            'End If


        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            'e.Layout.EmptyRowSettings.ShowEmptyRows = True
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Año"
                .Columns(1).Header.Caption = "Mes"
                .Columns(1).Width = 100
                .Columns(2).Header.Caption = "Fecha"

                .Columns(3).Hidden = True
                .Columns(4).Width = 150
                .Columns(4).Header.Caption = "Ubicación"
                .Columns(5).Width = 150
                .Columns(5).Header.Caption = "Fundo"
                .Columns(6).Width = 150
                .Columns(6).Header.Caption = "Suministro"
                .Columns(7).Header.Caption = "N° Recibo"
                .Columns(8).Header.Caption = "KW"
                .Columns(9).Header.Caption = "Importe Total S/"
                .Columns(9).Width = 120
            End With


            e.Layout.Bands(0).Summaries.Clear()
            Dim gridband As UltraGridBand
            gridband = dtg_Listado.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Sum, gridband.Columns(8)).DisplayFormat = "{0:###,###.##}"
            gridband.Summaries.Add(SummaryType.Sum, gridband.Columns(9)).DisplayFormat = "{0:###,###.##}"
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Bands(0).SummaryFooterCaption = ""
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New FRegConsumoEnergía
            f.codigo = 0
            f.ShowDialog()
            'Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click

        If (dtfecha1.Value > dtfecha2.Value) Then
            msj_advert("Seleccione un Rango de Fecha Válido")
            Return
        End If
        Consultar()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click

        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Consumo de Energía", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            Select Case e.KeyData
                Case Windows.Forms.Keys.F1
                    btn_nuevo.PerformClick()
                Case Windows.Forms.Keys.F2
                    'btn_anular.PerformClick()
                Case Windows.Forms.Keys.F3
                    btnexportar_excel.PerformClick()
                Case Windows.Forms.Keys.F5
                    btn_buscar.PerformClick()
                Case Windows.Forms.Keys.Escape
                    btn_cerrar.PerformClick()
            End Select
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Anular()
        Try
            Dim MensajeBgWk As String = ""
            Dim obj As New CoControlLabores
            Dim cn As New CnValvulas
            obj.Cod = dtg_Listado.ActiveRow.Cells("CodCssgg").Value.ToString
            MensajeBgWk = cn.Cn_AnularControlLabor(obj)
            msj_ok(MensajeBgWk)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_anular.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If MsgBox("¿Esta Seguro de Anular ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    Anular()
                    Consultar()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub


    Private Sub ck_verinactivos_CheckedChanged(sender As Object, e As EventArgs) Handles ck_verinactivos.CheckedChanged
        If (ck_verinactivos.Checked) Then
            btn_anular.Enabled = False
        Else
            btn_anular.Enabled = True
        End If
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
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

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If (dtg_Listado.Rows.Count > 0) Then
            Dim f As New FRegConsumoEnergía
            f.codigo = dtg_Listado.ActiveRow.Cells("CodCons").Value.ToString
            f.ubicacion = dtg_Listado.ActiveRow.Cells("Ubicacion").Value.ToString
            f.fundo = dtg_Listado.ActiveRow.Cells("fundo").Value.ToString
            f.suministro = dtg_Listado.ActiveRow.Cells("suministro").Value.ToString
            f.nrecibo = dtg_Listado.ActiveRow.Cells("numero_recibo").Value.ToString
            f.kw = dtg_Listado.ActiveRow.Cells("kq").Value.ToString
            f.importe = dtg_Listado.ActiveRow.Cells("importe").Value.ToString
            f.fecha = dtg_Listado.ActiveRow.Cells("fecha_consumo").Value.ToString
            f.ShowDialog()
            Consultar()
        Else
            msj_advert("Seleccione un Registro")
        End If

    End Sub

End Class