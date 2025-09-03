Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmControlProgramacionPersonal
    Dim ds_tmp As New DataSet
    Dim eliminar As Boolean = False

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
            Dim obj As New Co_Vale
            Dim cn As New CnVale
            obj.Todos = 1
            obj.Fecha1 = dtfecha1.Value
            obj.Fecha2 = dtfecha2.Value
            obj.Cultivo = VG_Cultivo
            ds_tmp = cn.Cn_Consultar_ControllProgramacionCultivo(obj).Copy
            e.Result = ds_tmp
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

            Dim set1 As New DataSet
            set1 = CType(e.Result, DataSet)
            dtglistado.DataSource = set1
            Ptbx_Cargando.Visible = False
            GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub
    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtglistado, ckactbusqueda.Checked)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtglistado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\ProgramacionPersonal " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtglistado, ruta)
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
            dtglistado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtglistado.DisplayLayout.GroupByBox.Hidden = False


        Else
            dtglistado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtglistado.DisplayLayout.GroupByBox.Hidden = True

        End If
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 100
                .Columns(2).Width = 250
                .Columns(3).Hidden = True
                .Columns(4).Width = 100
                .Columns(5).Width = 100
                .Columns(6).Width = 100
                .Columns(7).Width = 100
                .Columns(8).Width = 250
                .Columns(9).Width = 100
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        e.Layout.Bands(0).Summaries.Clear()
        basicas.Totales_Formato(dtglistado, e, 1)
    End Sub

    Sub EliminarProg(Codigo As Integer)
        Dim la As New CnVale
        Dim obj As New Co_Pallet
        obj.Codigo = Codigo
        Dim MensajeBgWk As String = la.Cn_EliminarProgramacionLote(obj)
        msj_advert(MensajeBgWk)
    End Sub
    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        Try
            If (dtglistado.Rows.Count > 0) Then
                If (dtglistado.ActiveRow.Cells(0).Value.ToString <> "") AndAlso MsgBox("¿Esta Seguro de Eliminar la Programación ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    EliminarProg(dtglistado.ActiveRow.Cells(0).Value.ToString)
                    btn_buscar.PerformClick()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            msj_advert("Seleccione un Registro")
        End Try
    End Sub


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Dim f As New v1_FrmRegProgramacionPersonal
        f.ShowDialog()
        btn_buscar.PerformClick()
    End Sub



    Private Sub FrmControlPacking_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WindowState = Windows.Forms.FormWindowState.Maximized
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date.AddDays(5)
        basicas.Formato_Tablas_Grid(dtglistado)
    End Sub
End Class