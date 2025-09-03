Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FMant_Unidades
    Dim tbtmp As New DataTable

    Private _idcategoria As Integer = 0
    Private _idtipobien As Integer = 0
    Private _idmarca As Integer = 0
    Private _idmodelo As Integer = 0
    Private _sede As String
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            _idtipobien = IIf(ck2.Checked = False, 0, cbxtipobien.Value)
            _idmarca = IIf(ck3.Checked = False, 0, cbxmarca.Value)
            _idmodelo = IIf(ck4.Checked = False, 0, cbxmodelo.Value)
            _sede = cbxsede.Text
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoUnidad
            Dim cn As New CnUnidadMaq
            obj.Codtipobien = _idtipobien
            obj.Codmarca = _idmarca
            obj.Codmodelo = _idmodelo
            obj.Fundo = _sede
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
        With cbxtipobien2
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
            cbxsede.SelectedIndex = 0
            basicas.Formato_Tablas_Grid(dtg_Listado)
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

                '.Columns("Estado Garantia").Hidden = True
                '.Columns("Estado").Hidden = True
                '.Columns("kardex").Hidden = True
                '.Columns("Categoría").Hidden = True
                '.Columns("Dni Responsable del Área").Hidden = True
                '.Columns("Responsable del Área").Hidden = True
                '.Columns("Ultimo Dni Responsable").Hidden = True
            End With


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
            Dim f As New FrmUnidad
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado deUnidades", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_editar_Click(sender As Object, e As EventArgs) Handles btn_editar.Click
        'Le damos doble click a la celda para poder editar los datos del item
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FrmUnidad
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
            Dim obj As New CoUnidad
            Dim cn_item As New CnUnidadMaq
            obj.Operacion = 2
            obj.Codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString

            obj.Codmodelo = 0
            obj.Alias = ""
            obj.Chasis = ""
            obj.Placa = ""
            obj.Motor = ""
            obj.Serie = ""
            obj.Codbarras = ""
            obj.Fundo = ""
            obj.Cultivo = ""
            obj.Horasminimas = 0
            obj.Fechainiciocontrato = Now.Date
            obj.Fechafincontrato = Now.Date
            obj.Numordencompra = ""
            obj.Caracteristia = ""
            obj.Urlfoto = ""
            obj.Tracklink = ""
            obj.Estado = ""
            obj.Codconsumidor = ""
            obj.Categoria = ""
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

    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        ''Al dar doble clik en la celda abrimos otro formulario pasandole el codigo del Item
        'Try
        '    If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
        '        Dim f As New FrmOtrosDatos
        '        f.codigo = 0
        '        f.codigo_item = dtg_Listado.ActiveRow.Cells(0).Value.ToString
        '        VP_Consular = False
        '        f.ShowDialog()
        '        If (VP_Consular = True) Then
        '            ConsultarItems()
        '        End If
        '    End If
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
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

    Private Sub btnvertrazabilidad_Click(sender As Object, e As EventArgs) Handles btnvertrazabilidad.Click

        Try
            If (dtg_Listado.Rows.Count > 0) Then
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    Dim f As New FrmTrazabilidadUnidades
                    f.valias = dtg_Listado.ActiveRow.Cells("alias").Value.ToString
                    f.lblalias.Text = dtg_Listado.ActiveRow.Cells("alias").Value.ToString
                    f.lblplaca.Text = dtg_Listado.ActiveRow.Cells("placa").Value.ToString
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

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click

        Try
            Dim f As New FrmZonificacionLotes
            f.ShowDialog()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            Dim obj As New CoUnidad
            Dim cn As New CnUnidadMaq
            obj.Codtipobien = IIf(ck2.Checked = False, 0, cbxtipobien.Value)
            obj.Codmarca = 0
            obj.Codmodelo = 0
            obj.Fundo = cbxsede.Text
            tbtmp = cn.Cn_Consultar(obj).Copy
            tbtmp.TableName = "tmp"
            If (tbtmp.Rows.Count = 0) Then
                msj_advert("No existen Registros de Unidades para este Tipo Seleccionado")
            Else



                Dim tabla As DataTable = New DataTable()
                Dim column As DataColumn
                Dim row As DataRow
                column = New DataColumn()
                column.DataType = System.Type.[GetType]("System.String")
                column.ColumnName = "Codigo"
                tabla.Columns.Add(column)
                column = New DataColumn()
                column.DataType = System.Type.[GetType]("System.String")
                column.ColumnName = "Placa"
                tabla.Columns.Add(column)
                column = New DataColumn()
                column.DataType = System.Type.[GetType]("System.String")
                column.ColumnName = "Tipo"
                tabla.Columns.Add(column)
                column = New DataColumn()
                column.DataType = System.Type.[GetType]("System.String")
                column.ColumnName = "Modelo"
                tabla.Columns.Add(column)

                For Each row2 As DataRow In tbtmp.Rows
                    row = tabla.NewRow()
                    'cantidad = cantidad + 1
                    row("Codigo") = "transporte" & row2("Placa").ToString()
                    row("Placa") = row2("Placa").ToString()
                    row("Tipo") = cbxtipobien2.Text
                    row("Modelo") = row2("Modelo").ToString()
                    tabla.Rows.Add(row)
                Next

                Dim stiReport1 = New Stimulsoft.Report.StiReport()
                Dim path As String = AppDomain.CurrentDomain.BaseDirectory & "\Reportes\QrCosechaTransporte.mrt"
                stiReport1.Load(path)
                stiReport1.Dictionary.Clear()
                tabla.TableName = "tmp"
                stiReport1.RegData(tabla)
                stiReport1.Dictionary.Synchronize()
                stiReport1.Render()

                'If (ckselecprint.Checked) Then
                stiReport1.Show()
                panel_imprimir.Visible = False

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        panel_imprimir.Visible = False
    End Sub

    Private Sub MASIVOToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MASIVOToolStripMenuItem.Click
        panel_imprimir.Visible = True
    End Sub

    Private Sub UNIDADToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UNIDADToolStripMenuItem.Click
        Try
            Dim tabla As DataTable = New DataTable()
            Dim column As DataColumn
            Dim row As DataRow
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Codigo"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Placa"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Tipo"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Modelo"
            tabla.Columns.Add(column)


            row = tabla.NewRow()
            row("Codigo") = "transporte" & dtg_Listado.ActiveRow.Cells(0).Value.ToString
            row("Placa") = dtg_Listado.ActiveRow.Cells(7).Value.ToString
            row("Tipo") = cbxtipobien2.Text
            row("Modelo") = dtg_Listado.ActiveRow.Cells(4).Value.ToString
            tabla.Rows.Add(row)

            Dim stiReport1 = New Stimulsoft.Report.StiReport()
            Dim path As String = AppDomain.CurrentDomain.BaseDirectory & "\Reportes\QrCosechaTransporte.mrt"
            stiReport1.Load(path)
            stiReport1.Dictionary.Clear()
            tabla.TableName = "tmp"
            stiReport1.RegData(tabla)
            stiReport1.Dictionary.Synchronize()
            stiReport1.Render()
            stiReport1.Show()
            panel_imprimir.Visible = False
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxtipobien2_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipobien2.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

End Class