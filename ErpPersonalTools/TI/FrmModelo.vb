
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmModelo
    Dim cn_modelo As New CnModelos
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codmarca As Integer = 0
    Dim codmodelo As Integer = 0
    Dim vista As New DataView

    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub

    Sub limpiar()
        txtcodigo.Text = ""
        txtdescripcion.Text = ""
        txtdescripcion.Select()
        codmodelo = 0
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub FrmModelo_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F1
                btnnuevo.PerformClick()
            Case Keys.F2
                btneditar.PerformClick()
            Case Keys.F3
                btncancelar.PerformClick()
            Case Keys.F4
                btnactualizar.PerformClick()
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtcodigo.Clear()
        txtdescripcion.Clear()
        txtdescripcion.Enabled = False
        codmodelo = 0
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdescripcion.Text = "" OrElse txtdescripcion.Text.Length = 0) Then
                msj_advert("Descripción no Valida")
                Return
            End If
            If (cbxmarca.Value = Nothing) Then
                msj_advert("Seleccione una Marca")
                Return
            End If
            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                codmarca = cbxmarca.Value
                codmodelo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub Cambio()
        btnnuevo.Visible = False
        btneditar.Visible = False
        btnguardar.Visible = True
        btncancelar.Visible = True
        txtdescripcion.Enabled = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoModelo
            obj.Operacion = operacion
            obj.Cod = codmodelo
            obj.Codmarca = codmarca
            obj.Descripcion = txtdescripcion.Text
            MensajeBgWk = cn_modelo.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            VP_NewSecund = codmarca
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    If VP_NewRegist Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
                txtdescripcion.Focus()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txtdescripcion.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarTipoBien()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            If VP_NewRegist Then
                cbxtipobien.Value = VP_NewSecund
                cbxtipobien.Enabled = False
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoModelo
        obj.Descripcion = ""
        obj.Codmarca = 0
        obj.Clasificacion = v_clasificacion
        dtg_Listado.DataSource = cn_modelo.Cn_Consultar(obj)
    End Sub

    Sub ListarTipoBien()
        Dim obj As New CoTipoBien
        Dim cn As New CnTipoBien
        obj.Descripcion = ""
        obj.Clasificacion = v_clasificacion
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione el Tipo de Bien"
        With cbxtipobien
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarMarcas(codtipobien As Integer)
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
    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
                    .Columns(0).Width = 80
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 200
                    .Columns(1).Header.Caption = "Modelo"
                    .Columns(2).Hidden = True
                    .Columns(3).Width = 180
                    .Columns(3).Header.Caption = "Marca"
                    .Columns(4).Hidden = True
                    .Columns(5).Width = 180
                    .Columns(5).Header.Caption = "Tipo Bien"

                    .Columns(5).Header.VisiblePosition = 0
                    .Columns(3).Header.VisiblePosition = 1
                    .Columns(0).Header.VisiblePosition = 2
                    .Columns(1).Header.VisiblePosition = 3
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Lnk_Close_Click(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            codmodelo = dtg_Listado.ActiveRow.Cells(0).Value
            Dim desc As String = dtg_Listado.ActiveRow.Cells(1).Value
            If MsgBox("¿Esta Seguro de Eliminar el Modelo : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                operacion = 2
                If Not BackgroundWorker2.IsBusy Then
                    Ptbx_Cargando.Visible = True
                    BackgroundWorker2.RunWorkerAsync()
                End If
            End If
        End If
    End Sub


    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        If (dtg_Listado.Rows.Count > 0) Then
            If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                codmodelo = txtcodigo.Text
                txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                cbxtipobien.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString
                codmarca = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                cbxmarca.Value = codmarca
                txtdescripcion.Focus()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If

    End Sub



    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (operacion = 1) Then
                txtcodigo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                If (txtcodigo.Text.ToString.Length <> 0) Then
                    codmodelo = txtcodigo.Text
                    txtdescripcion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                    cbxtipobien.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString
                    codmarca = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                    cbxmarca.Value = codmarca
                Else
                    codmodelo = 0
                End If
            End If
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

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtdescripcion.GotFocus
        basicas.FormatoCampoActivo(txtdescripcion)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtdescripcion.LostFocus
        basicas.FormatoCampoInactivo(txtdescripcion)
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

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        ListarTipoBien()
        Consultar()
    End Sub

    Private Sub btnnuevo_tipobien_Click(sender As Object, e As EventArgs) Handles btnnuevo_tipobien.Click
        Dim f As New FrmTipoBien
        f.ShowDialog()
        ListarTipoBien()
    End Sub

    Private Sub btnnueva_marca_Click(sender As Object, e As EventArgs) Handles btnnueva_marca.Click
        Dim f As New FrmMarcas
        f.ShowDialog()
        ListarMarcas(cbxtipobien.Value)
    End Sub
End Class