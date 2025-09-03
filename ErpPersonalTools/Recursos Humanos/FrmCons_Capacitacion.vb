Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmCons_Capacitacion
    Dim tb_tmp As New DataTable
    Dim eliminar As Boolean = False
    Private Sub Cons_Dream_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WindowState = Windows.Forms.FormWindowState.Maximized
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date
        basicas.Formato_Tablas_Grid(dtg_Listado)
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
            obj.Todos = IIf(rbt1.Checked, 0, 1)
            obj.Fechainicio = dtfecha1.Value
            obj.Fechafin = dtfecha2.Value
            tb_tmp = cn.Cn_ConsultarCapacitacion(obj).Copy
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
            dtg_Listado.DataSource = CType(e.Result, DataTable)
            Ptbx_Cargando.Visible = False
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
            Colorear()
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Capacitaciones", dtg_Listado)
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
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim existe As Boolean = IIf(dtg_Listado.Rows(index).Cells(2).Value.ToString() = "NO ESTA REGISTRADO", False, True)

                If (existe = False) Then
                    Dim i As Integer = 2

                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red


                End If


            Next
        End If
    End Sub
    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                Dim vl As ValueList = New ValueList()
                vl.ValueListItems.Add(True, "1")
                vl.ValueListItems.Add(False, "0")
                .Columns(0).Hidden = True
                .Columns(0).ValueList = vl
                .Columns(0).Style = ColumnStyle.CheckBox
                .Columns(0).CellClickAction = CellClickAction.Edit
                .Columns(1).Header.Caption = " N° Documento"
                .Columns(2).Header.Caption = "Apellidos y Nombres"
                .Columns(2).Width = 250
                .Columns(3).Header.Caption = "Tipo de Curso"
                .Columns(3).Width = 200
                .Columns(4).Header.Caption = "Centro de Capacitación"
                .Columns(4).Width = 200
                .Columns(5).Header.Caption = "Lugar de Cacitación"
                .Columns(5).Width = 200
                .Columns(6).Header.Caption = "Nombre del Curso"
                .Columns(6).Width = 200
                .Columns(7).Header.Caption = "Detalle del Curso"
                .Columns(7).Width = 200
                .Columns(8).Header.Caption = "Duración"
                .Columns(9).Header.Caption = "Fecha Inicio"
                .Columns(10).Header.Caption = "Fecha Fin"
                .Columns(11).Header.Caption = "Expositor"
                .Columns(11).Width = 200
                .Columns(12).Hidden = True
                .Columns(13).Header.VisiblePosition = 3
                .Columns(13).Header.Caption = "Sexo"
                .Columns(13).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        e.Layout.Bands(0).Summaries.Clear()

        e.Layout.Override.AllowRowSummaries = AllowRowSummaries.False
        Dim Conteo As UltraGridColumn = e.Layout.Bands(0).Columns(1)
        Dim SumaDuracion As UltraGridColumn = e.Layout.Bands(0).Columns(8)
        Dim symeryConteo As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarCantidad", SummaryType.Count, Conteo)
        Dim symerySumaDuracion As SummarySettings = e.Layout.Bands(0).Summaries.Add("symaryColumnSumarSutotal", SummaryType.Sum, SumaDuracion)
        symeryConteo.DisplayFormat = "{0:N2}"
        symeryConteo.Appearance.TextHAlign = HAlign.Right

        symerySumaDuracion.DisplayFormat = "{0:N2}"
        symerySumaDuracion.Appearance.TextHAlign = HAlign.Right

        e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed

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
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Dim f As New FrmRegCapacitacion
        VP_NewRegist = False
        f.ShowDialog()
        If VP_NewRegist Then
            Consultar()
        End If
    End Sub
    Sub opcion_eliminar()
        btneliminar.Visible = True
        btncancelar.Visible = True
        btnopcion_eliminar.Visible = False
        btnnuevo.Visible = False
        btnexportar_excel.Visible = False
        eliminar = True
    End Sub
    Sub cancelar_eliminar()
        btneliminar.Visible = False
        btncancelar.Visible = False
        btnopcion_eliminar.Visible = True
        btnnuevo.Visible = True
        btnexportar_excel.Visible = True
        eliminar = False
    End Sub
    Private Sub btnopcion_eliminar_Click(sender As Object, e As EventArgs) Handles btnopcion_eliminar.Click
        opcion_eliminar()
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        cancelar_eliminar()
    End Sub
    Sub Selecionar(codprod As Integer)
        Try
            For Each row As DataRow In tb_tmp.Rows
                If (row("cod") = codprod And row("seleccion") = 0) Then
                    row("seleccion") = 1
                ElseIf (row("cod") = codprod And row("seleccion") = 1) Then
                    row("seleccion") = 0
                End If
            Next
            Pintar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Pintar()
        For i = 0 To dtg_Listado.Rows.Count - 1
            If (dtg_Listado.Rows(i).Cells("seleccion").Value = 1) Then

                For ii = 1 To 1
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor2 = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor2 = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.ForeColor = Drawing.Color.Black
                    dtg_Listado.Rows(i).Cells(ii).Appearance.ForeColor = Drawing.Color.Black
                Next

            Else
                For ii = 1 To 1
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor2 = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor2 = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.ForeColor = Drawing.Color.White
                Next
            End If
        Next
    End Sub
    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If (eliminar) Then
                With dtg_Listado.ActiveRow
                    Selecionar(CInt(.Cells(0).Value.ToString))
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        Dim v As New DataView
        tb_tmp.TableName = "tmp"
        v.Table = tb_tmp.Copy
        v.RowFilter = "seleccion=1"
        If (v.ToTable.Rows.Count > 0) Then
            If MsgBox("¿Esta Seguro de Eliminar los Registros Seleccionados ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                Eliminar_Registros()
            End If
            msj_ok("Registros Eliminados Correctamente")
        Else
            msj_advert("No ha seleccionado ningún Producto")
        End If
    End Sub
    Sub Eliminar_Todos_Registros()
        Dim cn As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        CreacionArrayCapacitaciones_Todos()
        obj.Array = array_items
        Dim MensajeBgWk As String = ""
        MensajeBgWk = cn.Cn_EliminarCapacitaciones(obj)
        If (obj.Coderror <> 0) Then
            msj_error(MensajeBgWk)
        Else
            VP_NewCod = obj.Codreturn
            VP_NewRegist = True
            cancelar_eliminar()
            Consultar()
        End If
    End Sub
    Sub Eliminar_Registros()
        Dim cn As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        CreacionArrayCapacitaciones()
        obj.Array = array_items
        Dim MensajeBgWk As String = ""
        MensajeBgWk = cn.Cn_EliminarCapacitaciones(obj)
        If (obj.Coderror <> 0) Then
            msj_error(MensajeBgWk)
        Else
            VP_NewCod = obj.Codreturn
            VP_NewRegist = True
            cancelar_eliminar()
            Consultar()
        End If
    End Sub
    Dim array_items As String = ""

    Sub CreacionArrayCapacitaciones_Todos()
        Dim v As New DataView
        tb_tmp.TableName = "tmp"
        v.Table = tb_tmp.Copy
        array_items = ""
        If (v.ToTable.Rows.Count = 1) Then
            For Each row As DataRow In v.ToTable.Rows
                array_items = array_items & row(0).ToString & ","
            Next
            array_items = array_items & ","
            array_items = array_items.Substring(0, array_items.Length - 1)
            array_items = array_items & ","
        Else
            For Each row As DataRow In v.ToTable.Rows
                array_items = array_items & row(0).ToString & ","
            Next
        End If
        array_items = array_items.Substring(0, array_items.Length - 1)

    End Sub
    Sub CreacionArrayCapacitaciones()
        Dim v As New DataView
        tb_tmp.TableName = "tmp"
        v.Table = tb_tmp.Copy
        v.RowFilter = "seleccion=1"
        array_items = ""
        If (v.ToTable.Rows.Count = 1) Then
            For Each row As DataRow In v.ToTable.Rows
                array_items = array_items & row(0).ToString & ","
            Next
            array_items = array_items & ","
            array_items = array_items.Substring(0, array_items.Length - 1)
            array_items = array_items & ","
        Else
            For Each row As DataRow In v.ToTable.Rows
                array_items = array_items & row(0).ToString & ","
            Next
        End If
        array_items = array_items.Substring(0, array_items.Length - 1)
    End Sub

    Private Sub dtg_Listado_BeforeSelectChange(sender As Object, e As BeforeSelectChangeEventArgs) Handles dtg_Listado.BeforeSelectChange
        Try
            If (eliminar) Then
                With dtg_Listado.ActiveRow
                    Selecionar(CInt(.Cells(0).Value.ToString))
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Dim v As New DataView
        tb_tmp.TableName = "tmp"
        v.Table = tb_tmp.Copy
        If (v.ToTable.Rows.Count > 0) Then
            If MsgBox("¿Esta Seguro de Eliminar todos los Registro que se Muestran en la Tabla ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                Eliminar_Todos_Registros()
            End If
            msj_ok("Registros Eliminados Correctamente")
        Else
            msj_advert("No ha seleccionado ningún Producto")
        End If
    End Sub
End Class