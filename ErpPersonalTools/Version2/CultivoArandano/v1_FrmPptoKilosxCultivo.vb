Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class v1_FrmPptoKilosxCultivo
    Public codigo As Integer = 0
    Public operacion As Integer = 0

    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

    Sub Mantenimiento()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Operacion = operacion
        obj.Cod = codigo
        obj.Codarea = cbxarea.Value
        obj.Codcampaña = cbxcampaña.Value
        obj.Pinicio = dtfecha.Value
        obj.Pfin = dtfecha2.Value
        obj.User = FI_DniUsuario
        Dim MensajeBgWk As String = ""

        MensajeBgWk = cn.Cn_MtoProyeccionKilos(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            Consultar()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub

    Sub Obtenerfecha(fecha As Date)
        'Consultamos todas las areas

        Dim cn As New CnAreas
        dtfecha2.Value = cn.Cn_Obtener_ultima_fecha_52_semanas(fecha)

    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            Mantenimiento()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim cn_fundo As New CnFundos
    Sub listar_areas()
        Dim obj As New CoFundos
        obj.Descripcion = "DIRECTOS"
        Dim tbtmp As New DataTable
        tbtmp = cn_fundo.Cn_ConsultarAreasxUsuario(obj, FI_DniUsuario).Copy
        With cbxarea
            .DataSource = tbtmp
            .DisplayMember = "descripcion"
            .ValueMember = "coda"
            If (tbtmp.Rows.Count > 0) Then
                .Value = tbtmp.Rows(0)(0)
            End If
        End With
    End Sub

    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim stock As String = dtg_Listado.Rows(index).Cells(7).Value.ToString
                If (stock = "ANULADO") Then
                    For i = 0 To 7
                        basicas.EstiloRojo(dtg_Listado, index, i)
                    Next
                End If
            Next
        End If
    End Sub

    Sub Consultar()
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
            e.Result = cn_fundo.Cn_ConsultarProyeccionKilosxCultivoxUsuario(FI_DniUsuario)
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
                Dim set1 As New DataSet
                set1 = CType(e.Result, DataSet)
                Dim relation1 As New DataRelation("tabla_relacion_32", set1.Tables.Item(0).Columns.Item(0), set1.Tables.Item(1).Columns.Item("codpptocultivo"), False)

                [set1].Relations.Add(relation1)
                dtg_Listado.DataSource = set1
                dtg_Listado.DataSource = e.Result
                Colorear()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        ListarCampañas()
        basicas.Formato_Tablas_Grid(dtg_Listado)
        listar_areas()
        Consultar()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Sub ListarCampañas()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Ruc = FI_RucEmpresa
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarCampañasNav(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione la Campaña"
        With cbxcampaña
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Function periodo_seleccionado(mes As Integer) As String
        Try

            Select Case mes
                Case 0
                    Return "DICIEMBRE"
                Case 1
                    Return "ENERO"
                Case 2
                    Return "FEBRERO"
                Case 3
                    Return "MARZO"
                Case 4
                    Return "ABRIL"
                Case 5
                    Return "MAYO"
                Case 6
                    Return "JUNIO"
                Case 7
                    Return "JULIO"
                Case 8
                    Return "AGOSTO"
                Case 9
                    Return "SEPTIEMBRE"
                Case 10
                    Return "OCTUBRE"
                Case 11
                    Return "NOVIEMBRE"

            End Select

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Function


    Private Sub cbxarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxarea.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Header.Caption = "Área"
                .Columns(1).Width = 200
                .Columns(2).Header.Caption = "Tipo"
                .Columns(2).Width = 150
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtfecha_ValueChanged(sender As Object, e As EventArgs) Handles dtfecha.ValueChanged
        Obtenerfecha(dtfecha.Value)
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        nuevo()
    End Sub
    Sub nuevo()
        operacion = 0
        panel.Enabled = True
        btnnuevo.Visible = False
        btneditar.Visible = False
        btnanular.Visible = False
        btncancelar.Visible = True
        btnguardar.Visible = True
    End Sub
    Sub editar()
        operacion = 1
        panel.Enabled = True
        btnnuevo.Visible = False
        btneditar.Visible = False
        btnanular.Visible = False
        btncancelar.Visible = True
        btnguardar.Visible = True
        btnguardar.Visible = True
    End Sub
    Sub cancelar()
        operacion = 0
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnanular.Visible = True
        btncancelar.Visible = False
        btnguardar.Visible = False
        panel.Enabled = False
    End Sub
    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        editar()
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        cancelar()
    End Sub

    Private Sub dtgtmp1_InitializeLayout_1(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(1).Width = 120
                .Columns(2).Width = 150
                .Columns(3).Width = 120
                .Columns(4).Width = 120
                .Columns(5).Width = 200
                .Columns(6).Width = 120
                .Columns(7).Width = 120
                .Columns(9).CellAppearance.TextHAlign = HAlign.Right

                .Columns(12).Header.Caption = "VER DETALLE"
                .Columns(12).Width = 120
                .Columns(12).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(12).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(12).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
            End With
            With e.Layout.Bands(1)
                .Columns("codpptocultivo").Hidden = True
            End With
            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)

            basicas.SumarTotales_Formato(dtg_Listado, e, 9)

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Anular()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Operacion = 2
        obj.Cod = dtg_Listado.ActiveRow.Cells(0).Value
        obj.Codarea = cbxarea.Value
        obj.Pinicio = dtfecha.Value
        obj.Pfin = dtfecha2.Value
        obj.User = FI_DniUsuario
        Dim MensajeBgWk As String = ""

        MensajeBgWk = cn.Cn_MtoProyeccionKilos(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            Consultar()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private Sub btnanular_Click(sender As Object, e As EventArgs) Handles btnanular.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("seleccione un Registro para Poder Anularlo")
            Else
                If dtg_Listado.Rows.Count > 0 Then
                    If dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length = 0 Then
                        Return
                    End If
                    If (dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString = "ANULADO") Then
                        msj_advert("EL REGISTRO ESTA ANULADO")
                        Return
                    Else
                        Anular()
                    End If
                End If

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgtmp1_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 Then
                If dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length = 0 Then
                    Return
                End If
                If (dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString = "ANULADO") Then
                    msj_advert("EL REGISTRO ESTA ANULADO")
                    Return
                Else
                    If (operacion = 1) Then
                        With dtg_Listado
                            codigo = .ActiveRow.Cells(0).Value
                            cbxcampaña.Value = .ActiveRow.Cells(1).Value
                            cbxarea.Text = .ActiveRow.Cells(2).Value
                            dtfecha.Value = .ActiveRow.Cells(4).Value
                            dtfecha2.Value = .ActiveRow.Cells(5).Value
                        End With

                    End If
                End If
            End If
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado

                If (e.Cell.Column.Key = "btnver") Then

                    If (.ActiveRow.Cells(7).Value.ToString = "ANULADO") Then
                        msj_advert("EL REGISTRO ESTA ANULADO")
                        Return
                    Else

                        Dim f As New FrmPptoProyeccionKilos
                        With dtg_Listado
                            f.codigo = .ActiveRow.Cells(0).Value.ToString
                            f.codcampaña = .ActiveRow.Cells(1).Value.ToString
                            f.area = .ActiveRow.Cells(2).Value.ToString
                            f.tipo = .ActiveRow.Cells(3).Value.ToString
                            f.pinicio = CDate(.ActiveRow.Cells(4).Value.ToString).ToShortDateString
                            f.pfin = CDate(.ActiveRow.Cells(5).Value.ToString).ToShortDateString
                        End With

                        f.ShowDialog()
                        Consultar()
                    End If
                End If
            End With
        Catch ex As Exception
            'MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros vuelva a Buscar por Favor")
                Return
            Else
                If FolderBrowserDialog1.ShowDialog() = 1 Then
                    Dim ridToToExcel = New UltraGridExcelExporter()
                    Dim ruta As String = FolderBrowserDialog1.SelectedPath & "\ProyeccionCosecha " & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                    ridToToExcel.Export(dtg_Listado, ruta)
                    msj_ok("Documento Exportado Correctamente")
                    System.Diagnostics.Process.Start(ruta)
                End If
            End If



        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class
