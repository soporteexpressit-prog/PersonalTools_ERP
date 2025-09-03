Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FMant_Producto
    Dim tbtmp As New DataTable

    Private _idcategoria As Integer = 0
    Private _idtipobien As Integer = 0
    Private _idmarca As Integer = 0
    Private _idmodelo As Integer = 0
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _idcategoria = IIf(ck1.Checked = False, 0, cbxcategoria.Value)
            _idtipobien = IIf(ck2.Checked = False, 0, cbxtipobien.Value)
            _idmarca = IIf(ck3.Checked = False, 0, cbxmarca.Value)
            _idmodelo = IIf(ck4.Checked = False, 0, cbxmodelo.Value)
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Sub Reporte(codigo_item As Integer, nombre_reporte As String)
        'Generamos el Reporte indicado
        Dim obj As New CoItem
        Dim cn As New CnItem
        obj.Descripcion = ""
        obj.Codigo = codigo_item
        Dim set1 As New DataSet
        set1 = cn.Cn_ReporteAsignacion(obj).Copy
        set1.Tables(0).TableName = "tmp"
        StiReport1.Load(basicas.Ruta_Reporte(nombre_reporte & ".mrt"))
        StiReport1.Dictionary.Clear()
        StiReport1.RegData(set1)
        StiReport1.Dictionary.Synchronize()
        StiReport1.Render()
        StiReport1.Show()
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
            obj.Garantia_vencidad = IIf(ck_garantia_vencida.Checked, "S", "N")
            obj.Licantivirus_vencido = IIf(ck_lic_antivirus_vencido.Checked, "S", "N")
            obj.Fechaman1 = dtfecha1.Value
            obj.Fechaman2 = dtfecha2.Value
            obj.Filttodos = IIf(ckfiltro_mantenimiento.Checked, 1, 0)
            tbtmp = cn.Cn_Consultar(obj).Copy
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
            dtfecha1.Value = Now.Date
            dtfecha2.Value = Now.Date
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
            e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)

                .Columns("Estado Garantia").Hidden = True
                .Columns("Estado").Hidden = True
                .Columns("kardex").Hidden = True
                .Columns("Categoría").Hidden = True
                .Columns("Dni Responsable del Área").Hidden = True
                .Columns("Responsable del Área").Hidden = True
                .Columns("Ultimo Dni Responsable").Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
            'Dim ColumnSumarPrecio As UltraGridColumn = e.Layout.Bands(0).Columns(28)
            Dim ColumnContarItems As UltraGridColumn = e.Layout.Bands(0).Columns(1)
            Dim ColumnCostoplan As UltraGridColumn = e.Layout.Bands(0).Columns(16)
            'Dim symaryColumnSumarPrecio As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarPrecio", SummaryType.Sum, ColumnSumarPrecio)
            Dim symaryColumnContarItems As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnContarItems", SummaryType.Count, ColumnContarItems)
            Dim symaryColumnCostoplan As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnCostoplan", SummaryType.Sum, ColumnCostoplan)
            'symaryColumnSumarPrecio.DisplayFormat = "{0:N2}"
            'symaryColumnSumarPrecio.Appearance.TextHAlign = HAlign.Right
            symaryColumnContarItems.DisplayFormat = "{0:N2}"
            symaryColumnContarItems.Appearance.TextHAlign = HAlign.Right
            symaryColumnCostoplan.DisplayFormat = "{0:N2}"
            symaryColumnCostoplan.Appearance.TextHAlign = HAlign.Right
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.GroupByRowsFooter
            e.Layout.Override.SummaryDisplayArea = e.Layout.Override.SummaryDisplayArea OrElse SummaryDisplayAreas.InGroupByRows
            'symaryColumnSumarPrecio.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            symaryColumnContarItems.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
            symaryColumnCostoplan.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed OrElse SummaryDisplayAreas.GroupByRowsFooter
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
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                'Dim dias_expiracion As Integer = dtg_Listado.Rows(index).Cells(23).Value.ToString
                Dim estado_garantia As String = dtg_Listado.Rows(index).Cells(29).Value.ToString
                Dim estado As String = dtg_Listado.Rows(index).Cells(30).Value.ToString
                Dim condicion As String = dtg_Listado.Rows(index).Cells(22).Value.ToString
                If (estado_garantia = "VENCIDA") Then
                    Dim i As Integer = 29
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                Else
                    Dim i As Integer = 29
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                End If
                If (estado = "INACTIVO") Then
                    Dim i As Integer = 30
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                Else
                    Dim i As Integer = 30

                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                End If
                If (condicion = "ROBADO" OrElse condicion = "PERDIDA" OrElse condicion = "MALOGRADO") Then
                    Dim i As Integer = 22
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                ElseIf (condicion = "NUEVO") Then
                    Dim i As Integer = 22
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                ElseIf (condicion = "SEMI NUEVO") Then
                    Dim i As Integer = 22
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(41, 91, 61)
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(41, 91, 61)
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(41, 91, 61)
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                ElseIf (condicion = "SOLO LINEA") Then
                    Dim i As Integer = 22
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(210, 175, 80)
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(210, 175, 80)
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(210, 175, 80)
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                End If
            Next
        End If
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New FrmItem
            f.codigo = 0
            VP_Consular = False
            f.ShowDialog()
            If VP_Consular Then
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
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Items", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'Configuramos las teclas de accesos directos
        Try
            Select Case e.KeyData
                Case Windows.Forms.Keys.F1
                    btn_nuevo.PerformClick()
                Case Windows.Forms.Keys.F2
                    btn_editar.PerformClick()
                Case Windows.Forms.Keys.F3
                    btn_eliminar.PerformClick()
                Case Windows.Forms.Keys.F4
                    btnexportar_excel.PerformClick()
                Case Windows.Forms.Keys.F5
                    btn_buscar.PerformClick()
                Case Windows.Forms.Keys.F6
                    btningreso.PerformClick()
                Case Windows.Forms.Keys.F7
                    btnsalida.PerformClick()
                Case Windows.Forms.Keys.Escape
                    btn_cerrar.PerformClick()
                Case Windows.Forms.Keys.F10
                    btnmantenimiento.PerformClick()
            End Select
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_editar_Click(sender As Object, e As EventArgs) Handles btn_editar.Click
        'Le damos doble click a la celda para poder editar los datos del item
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FrmItem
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
            obj.Fecha_facturacion = Now().Date
            obj.FechaOrden = Now().Date
            obj.Urlfoto = ""
            obj.Numordencompra = ""
            obj.Observacion = ""
            obj.Estado = ""
            obj.Costocompradolar = 0
            obj.Dni_usuario = FI_DniUsuario
            obj.Numfactura = ""
            obj.Rucproveedor_facturacion = ""
            obj.Proveedor_facturacion = ""
            MensajeBgWk = cn_item.Cn_Mantenimiento(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
                ConsultarItems()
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

                End If
            Else
                msj_advert("Seleccione un Registro")
            End If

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
    Private Sub btnnueva_trazabilidad_Click(sender As Object, e As EventArgs) Handles btnsalida.Click
        'Realizamos una nueva trazabilidad al Item seleccionado
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    If (dtg_Listado.ActiveRow.Cells(12).Value.ToString = "ROBADO") Then
                        msj_advert("El Item se Encuentra Robado no se le Puede Generar ningun Movimiento")
                        Return
                    End If
                    If (dtg_Listado.ActiveRow.Cells(12).Value.ToString = "SALIDA") Then
                        msj_advert("El Item ya tiene una Salida a " & dtg_Listado.ActiveRow.Cells(4).Value.ToString)
                    Else
                        Dim f As New FrmAsignacionItem
                        f.codigo_item = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                        f._kardex = "SALIDA"
                        f.txtmotivo.Text = "" ' dtg_Listado.ActiveRow.Cells("motivo").Value.ToString
                        f.cbxtipo.Items.Clear()
                        f.cbxtipo.Items.Add("ASIGNACION")
                        f.cbxtipo.Items.Add("VENTA")
                        f.cbxtipo.Items.Add("MANTENIMIENTO")
                        f.cbxtipo.Items.Add("PERDIDA")
                        f.cbxtipo.SelectedIndex = 0
                        f.txtresp_area.Text = ""
                        f.txtresponsable.Text = ""
                        f._dni_rp = ""
                        f._dni_rpa = ""
                        VP_Consular = False
                        f.ShowDialog()
                        If VP_Consular Then
                            ConsultarItems()
                        End If
                        VP_Consular = False
                        If VP_Imprimir Then
                            ReporteAsignacion(dtg_Listado.ActiveRow.Cells(0).Value.ToString)
                        End If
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

    Private Sub btnretornar_Click(sender As Object, e As EventArgs) Handles btningreso.Click
        'Realizamos la operacion de retorno a inventario segun el Item seleccionado
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    If (dtg_Listado.ActiveRow.Cells(12).Value.ToString = "ROBADO") Then
                        msj_advert("El Item se Encuentra Robado no se le Puede Generar ningun Movimiento")
                        Return
                    End If
                    If (dtg_Listado.ActiveRow.Cells(31).Value.ToString = "SALIDA") Then
                        Dim f As New FrmAsignacionItem
                        f._kardex = "INGRESO"
                        f.cbxtipo.Items.Clear()
                        'INGRESO'
                        f.cbxtipo.Items.Add("COMPRA")
                        f.cbxtipo.Items.Add("DEVOLUCIÓN")
                        f.cbxtipo.Items.Add("MANTENIMIENTO")
                        f.cbxtipo.Items.Add("PERDIDA")
                        f.cbxtipo.SelectedIndex = 0
                        f.codigo_item = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                        f._dni_rpa = dtg_Listado.ActiveRow.Cells(33).Value.ToString
                        f.txtresp_area.Text = dtg_Listado.ActiveRow.Cells(34).Value.ToString
                        f._dni_rp = dtg_Listado.ActiveRow.Cells(35).Value.ToString
                        f.txtresponsable.Text = dtg_Listado.ActiveRow.Cells(4).Value.ToString
                        f.txtmotivo.Text = dtg_Listado.ActiveRow.Cells(10).Value.ToString
                        f.btn1.Visible = False
                        f.btn2.Visible = False
                        VP_Consular = False
                        f.ShowDialog()
                        If VP_Consular Then
                            ConsultarItems()
                        End If
                        VP_Consular = False
                        If VP_Imprimir Then
                            ReporteAsignacion(dtg_Listado.ActiveRow.Cells(0).Value.ToString)
                        End If
                    Else
                        msj_advert("El Item no puede ser Ingresado, antes Tiene que tener una Salida Primero")
                    End If

                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnvertrazabilidad_Click(sender As Object, e As EventArgs) Handles btnvertrazabilidad.Click
        'Cargamos el Formulario para poder Vizualizar la Trazabilidad o Historico de Movimentos segun Item seleccionado
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    Dim f As New FrmVerTrazabilidad
                    f.cod_item = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                    f.lblitem.Text = "Item : " & dtg_Listado.ActiveRow.Cells(14).Value.ToString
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
    Sub ReporteAsignacion(codigo As Integer)
        'Generamos el Reporte Segun el ultimo movimiento que haya tenido
        Dim obj As New CoItem
        Dim cn As New CnItem
        obj.Descripcion = ""
        obj.Codigo = codigo
        Dim set1 As New DataSet
        set1 = cn.Cn_ReporteAsignacion(obj)
        set1.Tables(0).TableName = "tmp"
        If (set1.Tables(0).Rows.Count = 0) Then
            msj_advert("No Existen Registros")
        Else
            Dim CodTipBien As Integer
            Dim kardex As String = ""
            For Each row As DataRow In set1.Tables(0).Rows
                CodTipBien = CInt(row("CodTipBien"))
                kardex = (row("kardex"))
            Next
            StiReport1.Load(basicas.Ruta_Reporte(IIf(kardex = "SALIDA", IIf(CodTipBien = 1, "RptSalida_Celular.mrt", "RptSalida.mrt"), IIf(CodTipBien = 1, "RptIngreso_Celular.mrt", "RptIngreso.mrt")))) 'Validamos (si el tipo de bien es Celular entonces seleccionamos el tipo de reporte para celulares)
            'StiReport1.Dictionary.Clear()

            StiReport1.RegData(set1)
            StiReport1.Dictionary.Synchronize()
            StiReport1.Render()
            StiReport1.Show()
        End If

    End Sub

    Private Sub ImprimirUltAsignaciónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImprimirUltAsignaciónToolStripMenuItem.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    ReporteAsignacion(dtg_Listado.ActiveRow.Cells(0).Value.ToString)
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

    Private Sub ImprimirListaDeInventarioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImprimirListaDeInventarioToolStripMenuItem.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                ImprimirListado()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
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

    Private Sub btnmantenimiento_Click(sender As Object, e As EventArgs) Handles btnmantenimiento.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    Dim f As New FrmMantenimientoEquipo
                    f.coditem = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                    f.lblproducto.Text = dtg_Listado.ActiveRow.Cells(14).Value.ToString
                    f.estado_item = dtg_Listado.ActiveRow.Cells(12).Value.ToString
                    VP_NewRegist = False
                    f.ShowDialog()
                    If VP_NewRegist Then
                        Close()
                    Else
                        btn_buscar.PerformClick()
                    End If
                    VP_NewRegist = False
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class