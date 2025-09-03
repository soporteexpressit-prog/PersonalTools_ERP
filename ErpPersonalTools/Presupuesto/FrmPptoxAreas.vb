Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmPptoxAreas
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
    Sub ListarSede()
        Dim cn_areas As New CnAreas
        ToolStrip1.Enabled = True
        Dim obj As New CoAreas
        obj.Ruc = FI_RucEmpresa

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarSedes(obj)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Sede"
        With cbxsede
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Sub Mantenimiento()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Operacion = operacion
        obj.Cod = codigo
        obj.Codarea = cbxarea.Value
        obj.Codsede = cbxsede.Value
        obj.Pinicio = dtfecha.Value
        obj.Pfin = dtfecha2.Value
        obj.User = FI_DniUsuario
        Dim MensajeBgWk As String = ""

        MensajeBgWk = cn.Cn_v1_MantenimientPptoxarea(obj)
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
            If (dtfecha2.Value < dtfecha.Value) Then
                msj_advert("La Fecha de Termino no puede ser menor a la Fecha Inicial")
            Else
                Mantenimiento()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim cn_fundo As New CnFundos
    Sub listar_areas()
        With cbxarea
            .DataSource = cn_fundo.Cn_v1_ConsultarPptoxAreasxUsuario(FI_DniUsuario)
            .DisplayMember = "descripcion"
            .ValueMember = "coda"
            .Value = 1
        End With
    End Sub

    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim stock As String = dtg_Listado.Rows(index).Cells(7).Value.ToString

                If (stock = "ANULADO") Then
                    For i = 0 To 7


                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.White
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Red
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.White
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Red
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                        dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.White
                        dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Red
                    Next
                End If


            Next


        End If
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

            e.Result = cn_fundo.Cn_v1_ConsultarPptoxAreasxUsuario(FI_DniUsuario)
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
                Colorear()

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Al iniciar el formulario cargamos todos los elementos
        Me.WindowState = FormWindowState.Maximized
        ListarSede()
        basicas.Formato_Tablas_Grid(dtg_Listado)
        listar_areas()
        Consultar()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub cbxarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxarea.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Header.Caption = "Área"
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtfecha_ValueChanged(sender As Object, e As EventArgs) Handles dtfecha.ValueChanged
        'Dim fechaOriginal As Date = dtfecha.Value
        'Dim semanas As Integer = 52
        'Dim fechaNueva As Date = fechaOriginal.AddDays(semanas * 7)
        'dtfecha2.Value = fechaNueva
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
        Seleccionar()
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
            'With e.Layout.Override
            '    '.AllowAddNew = AllowAddNew.No
            '    '.AllowDelete = Infragistics.Win.DefaultableBoolean.False
            '    '.AllowUpdate = Infragistics.Win.DefaultableBoolean.False
            '    '.ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
            '    .CellClickAction =CellClickAction.CellSelect
            'End With
            With e.Layout.Bands(0)
                .Columns(1).Width = 120
                .Columns(2).Width = 150
                .Columns(3).Width = 120
                .Columns(4).Width = 120
                .Columns(5).Width = 200
                .Columns(6).Width = 120
                .Columns(7).Width = 120
                .Columns(8).CellAppearance.TextHAlign = HAlign.Right
                .Columns(8).Format = "#,#,0.00"

                .Columns(9).Header.Caption = "VER DETALLE"
                .Columns(9).Width = 120
                .Columns(9).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(9).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(9).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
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
        obj.Codsede = cbxsede.Value
        obj.Pinicio = dtfecha.Value
        obj.Pfin = dtfecha2.Value
        obj.User = FI_DniUsuario
        Dim MensajeBgWk As String = ""

        MensajeBgWk = cn.Cn_v1_MantenimientPptoxarea(obj)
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
                If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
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
    Sub Seleccionar()
        With dtg_Listado
            codigo = .ActiveRow.Cells(0).Value
            cbxsede.Text = .ActiveRow.Cells(1).Value
            cbxarea.Text = .ActiveRow.Cells(2).Value
            dtfecha.Value = .ActiveRow.Cells(3).Value
            dtfecha2.Value = .ActiveRow.Cells(4).Value
        End With
    End Sub

    Private Sub dtgtmp1_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                If (dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString = "ANULADO") Then
                    msj_advert("EL REGISTRO ESTA ANULADO")
                    Return
                Else
                    If (operacion = 1) Then
                        Seleccionar()
                    End If
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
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

                        Dim f As New FrmPptoProyeccion
                        With dtg_Listado
                            f.codigo = .ActiveRow.Cells(0).Value.ToString
                            f.sede = .ActiveRow.Cells(1).Value.ToString
                            f.area = .ActiveRow.Cells(2).Value.ToString
                            f.pinicio = CDate(.ActiveRow.Cells(3).Value.ToString).ToShortDateString
                            f.pfin = CDate(.ActiveRow.Cells(4).Value.ToString).ToShortDateString
                        End With

                        f.ShowDialog()
                        Consultar()
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class
