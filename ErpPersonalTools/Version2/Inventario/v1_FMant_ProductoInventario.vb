Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FMant_ProductoInventario
    Dim tbtmp As New DataTable

    Private _idcategoria As Integer = 0
    Private _idtipobien As Integer = 0
    Private _idmarca As Integer = 0
    Private _idmodelo As Integer = 0
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _idcategoria = IIf(ck1.Checked, cbxcategoria.Value, 0)
            _idtipobien = IIf(ck2.Checked, cbxtipobien.Value, 0)
            _idmarca = IIf(ck3.Checked, cbxmarca.Value, 0)
            _idmodelo = IIf(ck4.Checked, cbxmodelo.Value, 0)
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Descripcion = txtnombre.Text
            obj.Codcategorias = _idcategoria
            obj.Codtipbien = _idtipobien
            obj.Codmarca = _idmarca
            obj.Codmodelo = _idmodelo
            obj.Estado = IIf(ck_verinactivos.Checked, "S", "N")
            obj.Garantia_vencidad = "N"
            obj.Licantivirus_vencido = "N"
            obj.Fechaman1 = Now.Date
            obj.Fechaman2 = Now.Date
            obj.Filttodos = 0
            tbtmp = cn.Cn_ConsultarProductos(obj).Tables(0).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp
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
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            'Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub
    Sub ListarTipoBien()
        'Listamos todos los tipos de bienes'
        Dim obj As New CoTipoBien
        Dim cn As New CnTipoBien
        obj.Descripcion = ""
        obj.Clasificacion = v_clasificacion
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        With cbxtipobien
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarCategorias()
        'Listamos todas las categorias'
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Categoría"
        With cbxcategoria
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarMarcas(codtipobien As Integer)
        'Listamos todos las marcas'
        Dim obj As New CoMarcas
        Dim cn As New CnMarcas
        obj.Descripcion = ""
        obj.Codtipobien = codtipobien
        obj.Clasificacion = v_clasificacion
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione la Marca"
        With cbxmarca
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarModelos(idmarca As Integer)
        'Listamos todos los modelos'
        Dim obj As New CoModelo
        Dim cn As New CnModelos
        obj.Descripcion = ""
        obj.Codmarca = idmarca
        obj.Clasificacion = v_clasificacion
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione el Modelo"
        With cbxmodelo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
            ListarCategorias()
            ListarTipoBien()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
            dtg_Listado.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)

                '.Columns("Estado Garantia").Hidden = True
                '.Columns("Estado").Hidden = True
                '.Columns("kardex").Hidden = True
                '.Columns("Categoría").Hidden = True
                '.Columns("Dni Responsable del Área").Hidden = True
                '.Columns("Responsable del Área").Hidden = True
                '.Columns("Ultimo Dni Responsable").Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
            Dim ColumnContarItems As UltraGridColumn = e.Layout.Bands(0).Columns(1)
            Dim symaryColumnContarItems As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnContarItems", SummaryType.Count, ColumnContarItems)
            'symaryColumnSumarPrecio.DisplayFormat = "{0:N2}"
            'symaryColumnSumarPrecio.Appearance.TextHAlign = HAlign.Right
            symaryColumnContarItems.DisplayFormat = "{0:N2}"
            symaryColumnContarItems.Appearance.TextHAlign = HAlign.Right
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows
            'symaryColumnSumarPrecio.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            symaryColumnContarItems.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Bands(0).SummaryFooterCaption = "Totales : "
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Colorear()

        'If (dtg_Listado.Rows.Count > 0) Then
        '    For index As Integer = 0 To dtg_Listado.Rows.Count - 1
        '        'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
        '        Dim estado_garantia As String = dtg_Listado.Rows(index).Cells(29).Value.ToString
        '        Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
        '        Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
        '        If (estado_garantia = "VENCIDA") Then
        '            Dim i As Integer = 29
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        Else
        '            Dim i As Integer = 29
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '        If (estado = "INACTIVO") Then
        '            Dim i As Integer = 30
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        Else
        '            Dim i As Integer = 30

        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '        If (condicion = "ROBADO" OrElse condicion = "PERDIDA" OrElse condicion = "MALOGRADO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "NUEVO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "SEMI NUEVO") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(41, 91, 61)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        ElseIf (condicion = "SOLO LINEA") Then
        '            Dim i As Integer = 22
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(210, 175, 80)
        '            dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
        '            dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
        '        End If
        '    Next
        'End If
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New v1_FItem_Inventario
            f.codigo = 0
            VP_Consular = False
            f.ShowDialog()
            If (VP_Consular) Then
                ConsultarItems()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxtipobien_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipobien.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxtipobien_SelectedValueChanged(sender As Object, e As EventArgs) Handles cbxtipobien.RowSelected
        Try
            ListarMarcas(cbxtipobien.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxmarca_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxmarca.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
                .Columns(2).Hidden = True
                .Columns(3).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxmodelo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxmodelo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
                .Columns(2).Hidden = True
                .Columns(3).Hidden = True
                .Columns(4).Hidden = True
                .Columns(5).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxmarca_SelectedValueChanged(sender As Object, e As EventArgs) Handles cbxmarca.RowSelected
        Try
            ListarModelos(cbxmarca.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Ptbx_Cargando.Visible = True
        btn_buscar.Enabled = False
        ConsultarItems()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        'Validamos sin existen registros, si es asi exportamos a excel toda la lista de la grilla
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Listado de Productos " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_editar_Click(sender As Object, e As EventArgs) Handles btn_editar.Click
        'Le damos doble click a la celda para poder editar los datos del item
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New v1_FItem_Inventario
                f.codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString

                VP_Consular = False
                f.ShowDialog()
                If VP_Consular Then
                    ConsultarItems()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub EliminarItem()
        'Eliminamos el Item seleccionado
        Try
            Dim MensajeBgWk As String = ""
            Dim obj As New CoItem
            Dim cn_item As New CnItem
            obj.Operacion = 2
            obj.Codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            obj.Codcategorias = 0
            obj.Codmodelo = VP_Idmodelo
            obj.Descripcion = ""
            obj.Caracteristia = ""
            obj.Color = ""
            obj.Serie = ""
            obj.Codigobarra_fabrica = ""
            obj.Codigobarra_inventario = ""
            obj.Fechaadquisicion = Now().Date
            obj.Fechagarantia = Now().Date
            obj.Fecharegistro = Now().Date
            obj.Urlfoto = ""
            obj.Numordencompra = ""
            obj.Observacion = ""
            obj.Estado = ""
            obj.Costocompradolar = 0
            obj.Dni_usuario = FI_DniUsuario

            MensajeBgWk = cn_item.Cn_Mantenimiento(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If MsgBox("¿Esta Seguro de Eliminar el Item ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    EliminarItem()
                    ConsultarItems()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub


    Sub ImprimirListado()
        'Generamos el Reporte de Inventario
        Try
            Dim ds As New DataSet("bd")
            ds.Tables.Add(tbtmp.Copy)
            StiReport1.Load(basicas.Ruta_Reporte("Rpt_Inventario.mrt"))
            StiReport1.Compile()
            StiReport1.Dictionary.Clear()
            StiReport1.RegData(ds)
            StiReport1.Dictionary.Synchronize()
            StiReport1.Show()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ckagrupar_columnas_CheckedChanged(sender As Object, e As EventArgs) Handles ckagrupar_columnas.CheckedChanged
        'Segun el caso seleccionado realizamos el agrupamiento por columnas
        If (ckagrupar_columnas.Checked) Then
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub


End Class