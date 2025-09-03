Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmInventario
    Public codigo As Integer = 0
    Public operacion As Integer = 0


    Sub GenerarIventario()
        Try
            Dim obj As New CoAreas
            Dim cn As New CnAreas
            obj.Idlimite = cbxlimite.Value
            obj.Ruc = FI_RucEmpresa
            obj.Año = cbxaño.Text
            obj.User = FI_DniUsuario
            Dim MensajeBgWk As String = ""
            MensajeBgWk = cn.Cn_MantenimientoInventarioCorporativo(obj)
            VP_NewCod = obj.Codreturn
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                Consultar()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Dim cn_fundo As New CnFundos
    Sub listar_limites(ruc As String)
        Dim tb As New DataTable
        tb = cn_fundo.Cn_ConsultarLimiteV1(ruc)
        tb.TableName = "tmp"
        With cbxlimite
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            .Value = 1
        End With
    End Sub



    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim tb_motupe As New DataTable
    Dim tb_olmos As New DataTable
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try

            e.Result = cn_fundo.Cn_ConsultarInventarioCorporativo(FI_RucEmpresa)
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            Ptbx_Cargando.Visible = False
            ToolStrip1.Enabled = True
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                msj_advert("Error al Cargar los Datos")
                ToolStrip1.Enabled = True
            Else
                dtg_Listado.DataSource = e.Result
                'Colorear()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Al iniciar el formulario cargamos todos los elementos
        Me.WindowState = FormWindowState.Maximized
        cbxaño.SelectedIndex = 0
        listar_limites(FI_RucEmpresa)
        basicas.Formato_Tablas_Grid(dtg_Listado)
        Consultar()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub cbxarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxlimite.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub dtgtmp1_InitializeLayout_1(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).Width = 100
                    .Columns(1).Width = 150
                    .Columns(2).Width = 200
                    .Columns(3).Width = 200
                    .Columns(4).Width = 200

                    .Columns("btnver").Header.Caption = "Ver Detalle"
                    .Columns("btnver").Width = 100
                    .Columns("btnver").Style = UltraWinGrid.ColumnStyle.Button
                    .Columns("btnver").CellButtonAppearance.Image = My.Resources.modificar
                    .Columns("btnver").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                End With
            End With
            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)


        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado
                If (e.Cell.Column.Key = "btnver") Then
                    Dim f As New v1_FrmDetalleInventario
                    With dtg_Listado
                        f.codinvent = .ActiveRow.Cells(0).Value.ToString
                        f.txtaño.Text = .ActiveRow.Cells(1).Value.ToString
                        f.txtsede.Text = .ActiveRow.Cells(2).Value.ToString

                    End With
                    f.ShowDialog()
                    Consultar()
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\Fuentes de Emisión  " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        panel_fuente.Visible = True
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        panel_fuente.Visible = False
    End Sub

    Private Sub UltraButton2_Click(sender As Object, e As EventArgs) Handles UltraButton2.Click
        GenerarIventario()
    End Sub
End Class
