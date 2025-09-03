Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FControlStockMovInventario
    Dim DtPresentacion As New DataTable("TempPresentacion")
    Dim DtStockxAlm As New DataTable("TempProdxAlm")
    Dim DvPrs As New DataView
    Dim dvsxa As New DataView

    Private _idcategoria As Integer = 0
    Private _idtipobien As Integer = 0
    Private _idmarca As Integer = 0
    Private _idmodelo As Integer = 0
    Private _codalmacen As Integer = 0
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _idcategoria = IIf(ck1.Checked = False, 0, cbxcategoria.Value)
            _idtipobien = IIf(ck2.Checked = False, 0, cbxtipobien.Value)
            _idmarca = IIf(ck3.Checked = False, 0, cbxmarca.Value)
            _idmodelo = IIf(ck4.Checked = False, 0, cbxmodelo.Value)
            _codalmacen = IIf(ck5.Checked = True, 0, cbxalmacen.Value)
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
            obj.Codalmacen = _codalmacen

            e.Result = cn.Cn_ConsultarProductos(obj)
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
            Dim ds As New DataSet
            ds = CType(e.Result, DataSet)
            ds.DataSetName = "tmpds"
            dtg_Listado.DataSource = ds.Tables(0)

            DtStockxAlm = ds.Tables(1).Copy
            DtStockxAlm.TableName = "TempProdxAlm"

            DtPresentacion = ds.Tables(2).Copy
            DtPresentacion.TableName = "TempPresentacion"

            DvPrs = New DataView
            DvPrs.Table = DtPresentacion
            dvsxa = New DataView
            dvsxa.Table = DtStockxAlm
            Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub
    Private Sub Dtg_ListaProducto_AfterRowActivate(sender As Object, e As EventArgs) Handles dtg_Listado.AfterRowActivate
        Try
            With dtg_Listado.ActiveRow
                'Chbx_IGV.Checked = CBool(.Cells(9).Value)
                'Chbx_Seriado.Checked = .Cells(10).Value
                'Chbx_Lote.Checked = CBool(.Cells(11).Value)
                Dim coditem As Integer = .Cells(0).Value
                Dim codprodpres As Integer = .Cells("codprodpres").Value
                dvsxa.RowFilter = String.Format("codprodpres={0}", codprodpres)
                dtgalmacenes.DataSource = dvsxa

                DvPrs.RowFilter = String.Format("coditem={0}", coditem)
                dtgpresentaciones.DataSource = DvPrs
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
    Sub ListarAlmaceness()

        Dim cn_areas As New CnAreas
        Dim obj As New CoAreas
        obj.Ruc = FI_RucEmpresa

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarAlmacenes(obj).Copy
        tb.TableName = "tmp"
        With cbxalmacen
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
            ListarAlmaceness()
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
                .Columns(8).Format = "#,#,0.00"
                .Columns(8).CellAppearance.TextHAlign = HAlign.Right
                .Columns("codprodpres").Hidden = True
                '.Columns("kardex").Hidden = True8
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

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim stock As Decimal = dtg_Listado.Rows(index).Cells("Stock").Value.ToString
                If (stock = 0) Then
                    Dim i As Integer = 8
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red
                Else
                    Dim i As Integer = 8
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Khaki
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Black
                End If


            Next
        End If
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
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Stock de Productos", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        'Al dar doble clik en la celda abrimos otro formulario pasandole el codigo del Item
        Try
            If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                Dim f As New FrmOtrosDatos
                f.codigo = 0
                f.codigo_item = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Consular = False
                f.ShowDialog()
                If VP_Consular Then
                    ConsultarItems()
                End If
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




    Private Sub ckagrupar_columnas_CheckedChanged(sender As Object, e As EventArgs) Handles ckagrupar_columnas.CheckedChanged
        If (ckagrupar_columnas.Checked) Then
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub

    Private Sub dtgalmacenes_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgalmacenes.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Almacen"
                .Columns(2).Header.Caption = "Stock"
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgpresentaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgpresentaciones.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Presentación"
                .Columns(2).Header.Caption = "Equivalencia"
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New v1_FKardex
                f._idprodpres = dtg_Listado.ActiveRow.Cells("codprodpres").Value.ToString
                f.lblproducto.Text = dtg_Listado.ActiveRow.Cells(5).Value.ToString & "   -   " & dtg_Listado.ActiveRow.Cells(6).Value.ToString

                f.ShowDialog()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class