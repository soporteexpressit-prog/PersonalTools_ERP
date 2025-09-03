Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FKardex
    Public _idprodpres As Integer = 0
    Private idalmacen As Integer
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            idalmacen = cbxalmacen.Value
            GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = _idprodpres
            obj.Codalmacen = idalmacen
            obj.Fechaman1 = dtfecha.Value
            e.Result = cn.Cn_ConsultarKardex(obj)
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

            Colorear()
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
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
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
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

                .Columns("codprodpres").Hidden = True
                '.Columns("kardex").Hidden = True8
                '.Columns("Categoría").Hidden = True
                '.Columns("Dni Responsable del Área").Hidden = True
                '.Columns("Responsable del Área").Hidden = True
                '.Columns("Ultimo Dni Responsable").Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)

            basicas.SumarTotales_Formato(dtg_Listado, e, 9)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim tipo As String = dtg_Listado.Rows(index).Cells("tipo").Value.ToString
                If (tipo = "INGRESO   ") Then
                    Dim i As Integer = 1
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                Else
                    Dim i As Integer = 1
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                End If


            Next
        End If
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

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub


End Class