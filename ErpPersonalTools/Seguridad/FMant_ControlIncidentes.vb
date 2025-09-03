Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FMant_ControlIncidentes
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
            tbtmp = cn.Cn_Consultar(obj).Copy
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
            If (FI_DniUsuario = "00000000") Then
                btn_anular.Visible = True
                ck_verinactivos.Visible = True
            Else
                ck_verinactivos.Visible = False
                btn_anular.Visible = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            'e.Layout.EmptyRowSettings.ShowEmptyRows = True
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Header.Caption = "Mes"
                .Columns(2).Header.Caption = "Año"
                .Columns(3).Header.Caption = "Fecha"
                .Columns(4).Header.Caption = "Hora"
                .Columns(4).Width = 70
                .Columns(5).Header.Caption = "Fundo"
                .Columns(5).Width = 150
                .Columns(6).Header.Caption = "Lugar"
                .Columns(6).Width = 200
                .Columns(7).Header.Caption = "Sede"
                .Columns(8).Header.Caption = "Responsable"
                .Columns(8).Width = 200
                .Columns(9).Header.Caption = "Dni"
                .Columns(10).Header.Caption = "Cargo"
                .Columns(11).Header.Caption = "Empresa"
                .Columns(11).Width = 200
                .Columns(12).Header.Caption = "Área Trabajo"
                .Columns(12).Width = 200
                .Columns(13).Header.Caption = "Categoría"
                .Columns(13).Width = 200
                .Columns(14).Header.Caption = "Campaña"
                .Columns(15).Header.Caption = "Tipo Incidente"
                .Columns(15).Width = 250
                .Columns(16).Header.Caption = "Cantidad"
                .Columns(17).Header.Caption = "CostoUnit$"
                .Columns(18).Header.Caption = "SubTotal$"
                .Columns(19).Header.Caption = "Descripción"
                .Columns(19).Width = 250
                .Columns(20).Header.Caption = "Accion Adoptada"
                .Columns(20).Width = 250
                .Columns(21).Header.Caption = "Reportar"
                .Columns(22).Width = 200
                .Columns(22).Header.Caption = "Dni Reporta"
                .Columns(23).Header.Caption = "Cargo Reporta"
                .Columns(22).Hidden = True
                .Columns(23).Hidden = True
                .Columns(24).Header.Caption = "Estado"
                .Columns(25).Hidden = True
                .Columns(27).Header.Caption = "Usuario Agente"
                .Columns(27).Header.ToolTipText = "Es la persona quien registro el Incidente"
                .Columns(27).Width = 200
            End With

            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 18)

            e.Layout.Bands(0).Summaries.Clear()
            Dim gridband As UltraGridBand
            gridband = dtg_Listado.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Count, gridband.Columns(1)).DisplayFormat = "{0:###,###.##}"
            gridband.Summaries.Add(SummaryType.Sum, gridband.Columns(18)).DisplayFormat = "{0:###,###.##}"
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Bands(0).SummaryFooterCaption = "N° Registros y Totales $ :"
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
            Dim f As New FrmIncidencia
            f.codigo = 0
            f.ShowDialog()
            If VP_Consular Then
                Consultar()
            End If
            VP_Consular = False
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Incidentes", dtg_Listado)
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
                    btnEditar.PerformClick()
                Case Windows.Forms.Keys.F3
                    'btn_anular.PerformClick()
                Case Windows.Forms.Keys.F4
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
            Dim obj As New CoIncidencia
            Dim cn_item As New CnIncidencia
            obj.Codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            MensajeBgWk = cn_item.Cn_Anular(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
            End If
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
    Private Sub btnnueva_trazabilidad_Click(sender As Object, e As EventArgs)
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    If (dtg_Listado.ActiveRow.Cells(26).Value.ToString = "ASIGNADO") Then
                        msj_advert("El Item ya se encuentra Asignado a " & dtg_Listado.ActiveRow.Cells(30).Value.ToString)
                    Else
                        Dim f As New FrmAsignacionItem
                        f.codigo_item = dtg_Listado.ActiveRow.Cells(8).Value.ToString
                        f.cbxtipo.SelectedIndex = 0
                        f.cbxtipo.Enabled = False
                        f.txtresp_area.Text = ""
                        f.txtresponsable.Text = ""
                        f._dni_rp = ""
                        f._dni_rpa = ""
                        f.ShowDialog()
                    End If

                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub ImprimirListado()
        Try
            Dim ds As New DataSet("bd")
            ds.Tables.Add(tbtmp.Copy)
            StiReport1.Load(basicas.Ruta_Reporte("Rpt_Inventario.mrt"))
            StiReport1.Dictionary.Clear()
            StiReport1.RegData(ds)
            StiReport1.Dictionary.Synchronize()
            StiReport1.Render()
            StiReport1.Show()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnvertrazabilidad_Click(sender As Object, e As EventArgs)
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    Dim f As New FrmVerTrazabilidad
                    f.cod_item = dtg_Listado.ActiveRow.Cells(8).Value.ToString
                    f.lblitem.Text = "Item : " & dtg_Listado.ActiveRow.Cells(9).Value.ToString
                    f.ShowDialog()
                Else
                    msj_advert("Seleccione un Registro")
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ImprimirListaDeInventarioToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                ImprimirListado()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
        Try
            If (dtg_Listado.Rows.Count > 0) Then

                Dim f As New FrmIncidencia
                f.codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f.ShowDialog()
                If VP_Consular Then
                    Consultar()
                End If
                VP_Consular = False
            Else
                msj_advert("Seleccione un Registro")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class