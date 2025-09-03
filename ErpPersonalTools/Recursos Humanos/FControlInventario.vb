
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FControlInventario
    Dim f1 As String = ""
    Dim f2 As String = ""
    Dim tb_tmp As New DataTable
    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            btnactualizar.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Try
            Dim cn As New CnInventario
            e.Result = cn.Cn_Consultar_Kardex()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btnactualizar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            tb_tmp = New DataTable
            tb_tmp.TableName = "tmp"
            tb_tmp = CType(e.Result, DataSet).Tables(0)

            dtg_Listado.DataSource = CType(e.Result, DataSet).Tables(0)
            'If (dtg_Listado.Rows.Count > 0) Then



            '    Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
            '    band.RowLayoutStyle = RowLayoutStyle.GroupLayout
            '    band.Groups.Clear()
            '    Dim group1 As UltraGridGroup = band.Groups.Add("MyGroup1", "")
            '    band.Columns(16).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(0).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(2).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(3).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(4).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(5).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(6).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(7).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(8).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns(9).RowLayoutColumnInfo.ParentGroup = group1
            '    band.Columns("unidad_medida").RowLayoutColumnInfo.ParentGroup = group1

            '    Dim group2 As UltraGridGroup = band.Groups.Add("MyGroup2", "Motupe")
            '    band.Columns(10).RowLayoutColumnInfo.ParentGroup = group2
            '    band.Columns(11).RowLayoutColumnInfo.ParentGroup = group2
            '    band.Columns(12).RowLayoutColumnInfo.ParentGroup = group2

            '    Dim group3 As UltraGridGroup = band.Groups.Add("MyGroup3", "Olmos")
            '    band.Columns(13).RowLayoutColumnInfo.ParentGroup = group3
            '    band.Columns(14).RowLayoutColumnInfo.ParentGroup = group3
            '    band.Columns(15).RowLayoutColumnInfo.ParentGroup = group3

            '    Dim group4 As UltraGridGroup = band.Groups.Add("MyGroup4", "Ultimo Movimiento")
            '    band.Columns(17).RowLayoutColumnInfo.ParentGroup = group4
            '    band.Columns(18).RowLayoutColumnInfo.ParentGroup = group4

            '    'band.Columns("agricola").RowLayoutColumnInfo.SpanY = 4
            '    
            'End If
            Colorear()
        End If
    End Sub
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then

            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim stock As Decimal = dtg_Listado.Rows(index).Cells(7).Value.ToString
                If (stock <= 0) Then
                    Dim i As Integer = 3
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red

                End If


            Next


        End If
    End Sub
    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.WindowState = FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)

            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 200
                .Columns(1).Hidden = True
                .Columns(3).Width = 300

                .Columns(0).Header.Caption = "Categoría"
                .Columns(2).Header.Caption = "Cod NAV"
                .Columns(3).Header.Caption = "Item"
                .Columns(4).Header.Caption = "Presentación"
                .Columns(5).Header.Caption = "Stock Trujillo"
                .Columns(6).Header.Caption = "Stock Olmos"
                .Columns(7).Header.Caption = "Stock Total"
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
            basicas.SumarTotales_Formato(dtg_Listado, e, 4)
            basicas.SumarTotales_Formato(dtg_Listado, e, 5)
            basicas.SumarTotales_Formato(dtg_Listado, e, 6)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Control de Kardex", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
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

    Private Sub btnver_movimiento_Click(sender As Object, e As EventArgs) Handles btnver_movimiento.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Seleccione un Registro")
            Else
                If (dtg_Listado.ActiveRow.Cells(1).Value.ToString.Length <> 0) Then

                    Dim f As New FMovimientoInventario
                    f.producto = "Código : " & dtg_Listado.ActiveRow.Cells(2).Value.ToString & "    -   " & dtg_Listado.ActiveRow.Cells(3).Value.ToString
                    f.codprod = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                    f.ShowDialog()
                Else
                    msj_advert("Seleccione un Registro")
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub

    Private Sub btnregularizar_Click(sender As Object, e As EventArgs) Handles btnregularizar.Click
        Try
            VP_NewRegist = False
            Dim f As New FAjusteInventario
            'f.txtproducto.Text = dtg_Listado.ActiveRow.Cells(2).Value.ToString
            'f.codprod = dtg_Listado.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            If VP_NewRegist Then
                btnactualizar.PerformClick()
            End If


        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btndashboard_Click(sender As Object, e As EventArgs) Handles btndashboard.Click
        Dim f As New FrmMaestroGrupoInventario
        f.ShowDialog()
    End Sub
End Class