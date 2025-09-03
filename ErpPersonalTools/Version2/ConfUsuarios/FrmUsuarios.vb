
Imports System.Collections.Generic
Imports System.Data
Imports System.IO
Imports System.Linq
Imports System.Net
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid
Imports Stimulsoft.Base.Json.Linq

Public Class FrmUsuarios

    Private cn_usuarios As New CnUsuarios
    Private cn_subareas As New CnSubAreas
    Private cn_cargos As New CnCargos
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Private codcargo As Integer = 0
    Private codsubarea As Integer = 0
    Private vista As New DataView
    Private estado As String = ""
    Private sede As String = ""
    Public tipo As String = "SISTEMA"
    Sub Consultar_SubAreas(codarea As Integer)
        'Consultamos todas las subareas de acuerdo a la area indicada
        Dim obj As New CoSubAreas
        obj.Codarea = codarea
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn_subareas.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione SubÁrea"
        With cbxsubarea
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Sub ListarAreas()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Área"
        With cbxarea
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarCargos()
        'Consultamos todos los cargos
        Dim obj As New CoCargos
        Dim cn As New CnCargos
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Cargo"
        With cbxcargo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub

    Sub limpiar()
        txtdni.Clear()
        txtnombre.Clear()
        txtape_mat.Clear()
        txtape_pat.Clear()
        'txtclave.Clear()
        cbxestado.SelectedIndex = 0
        'cbxarea.Value = 0
        'cbxcargo.Value = 0
        txtdni.Select()
        codcargo = 0
        codsubarea = 0
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub FrmUsuarios_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
                btnpermisos_appescritorio.PerformClick()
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
        'Ocultar y Mostrar Botones'
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False

        'Limpiar Cajas de Texto'
        txtdni.Clear()
        txtnombre.Clear()
        txtape_mat.Clear()
        txtape_pat.Clear()
        'txtclave.Clear()

        'Bloqueamos las Cajas de Texto'
        txtdni.Enabled = False
        'txtclave.Enabled = False
        txtnombre.Enabled = False
        txtape_pat.Enabled = False
        txtape_mat.Enabled = False
    End Sub

    Sub Mantenimiento()
        'Validamos los campos antes de guardar'
        Try
            If cbxarea.Value Is Nothing Then
                msj_advert("Seleccione un Área")
                Return
            End If
            If cbxarea.Value Is Nothing Then
                msj_advert("Seleccione una SubÁrea")
                Return
            End If
            If cbxcargo.Value Is Nothing Then
                msj_advert("Seleccione un Cargo")
                Return
            End If

            If (operacion = 1 OrElse operacion = 2) Then
                If txtdni.Text = "" OrElse txtdni.Text.Length = 0 Then
                    msj_advert("Ingrese Dni")
                    txtdni.Select()
                    Return
                End If
                If txtdni.Text.Length < 8 Then
                    msj_advert("Dni no Válido")
                    txtdni.Select()
                    Return
                End If
            End If
            If (operacion = 0 OrElse operacion = 1) Then

                If txtnombre.Text = "" OrElse txtnombre.Text.Length = 0 Then
                    msj_advert("Ingrese Nombre")
                    txtnombre.Select()
                    Return
                End If
                If txtape_pat.Text = "" OrElse txtape_pat.Text.Length = 0 Then
                    msj_advert("Ingrese Apellido Paterno")
                    txtape_pat.Select()
                    Return
                End If
                If txtape_mat.Text = "" OrElse txtape_mat.Text.Length = 0 Then
                    msj_advert("Ingrese Apellido Materno")
                    txtape_mat.Select()
                    Return
                End If
                If txtabreviatura.Text = "" OrElse txtabreviatura.Text.Length = 0 Then
                    msj_advert("Ingrese la Abreviatura")
                    txtabreviatura.Select()
                    Return
                End If
                'If (tipo <> "COLABORADOR") Then
                '    If txtclave.Text = "" OrElse txtclave.Text.Length = 0 Then
                '        msj_advert("Ingrese Clave")
                '        txtclave.Select()
                '        Return
                '    End If
                'End If
            End If


            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                estado = IIf(cbxestado.SelectedIndex = 0, "A", "I")
                sede = cbxsede.Text
                'codarea = cbxcargo.Value
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub Cambio()
        'Ocultar y Mostrar Botones'
        btnnuevo.Visible = False
        btneditar.Visible = False
        btnguardar.Visible = True
        btncancelar.Visible = True

        'Desbloqueamos las Cajas de Texto'
        txtdni.Enabled = True
        'txtclave.Enabled = True
        txtnombre.Enabled = True
        txtape_pat.Enabled = True
        txtape_mat.Enabled = True
        txtdni.Focus()
    End Sub


    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            'Llenamos el Objeto'
            Dim obj As New CoUsuarios
            obj.Operacion = operacion
            obj.Dni = txtdni.Text
            obj.Codsubarea = cbxsubarea.Value
            obj.Codcargo = cbxcargo.Value
            obj.Nombre = txtnombre.Text
            obj.Ape_pat = txtape_pat.Text
            obj.Ape_mat = txtape_mat.Text
            obj.Abreviatura = txtabreviatura.Text
            obj.Clave = IIf(tipo <> "COLABORADOR", "0000", "000")
            obj.Tipo = tipo
            obj.Estado = estado
            obj.Sede = sede
            obj.Correo = txtcorreo.Text
            'Ejecutamos la funcion'
            MensajeBgWk = cn_usuarios.Cn_Mantenimiento(obj)
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoUsuarios
        'obj.Descripcion = ""
        obj.Nombre = ""
        obj.Ape_pat = ""
        obj.Ape_mat = ""
        obj.Tipo = tipo
        obj.Abreviatura = ""
        dtg_Listado.DataSource = cn_usuarios.Cn_Consultar(obj)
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
                        VP_DniResponsable = txtdni.Text
                        VP_Responsable = txtnombre.Text & " " & txtape_pat.Text & " " & txtape_mat.Text
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                    If (e.Result.ToString = 2) Then
                        Nuevo()
                    End If
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtnombre.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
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
            .ValueMember = tb.Columns(1).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(1)
            End If
        End With
    End Sub
    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos todas las funciones
        Try
            ListarSede()
            Me.WindowState = FormWindowState.Maximized
            ListarAreas()
            ListarCargos()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            cbxestado.SelectedIndex = 0
            Consultar()
            If (tipo = "COLABORADOR") Then
                'lblclave.Visible = False
                'txtclave.Visible = False
                btnpermisos_appescritorio.Visible = False
            End If
            If VP_NewRegist Then
                Nuevo()
            End If
            If (FI_DniUsuario <> "00000000") Then
                btncancelar.Visible = False
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub


    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Le damos el formato a nuestra grilla'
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
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Dni"
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Área"
                .Columns(2).Width = 180
                .Columns(3).Hidden = True
                .Columns(4).Header.Caption = "SubÁrea"
                .Columns(4).Width = 180
                .Columns(5).Hidden = True
                .Columns(6).Header.Caption = "Cargo"
                .Columns(6).Width = 180
                .Columns(7).Header.Caption = "Nombre"
                .Columns(7).Width = 110
                .Columns(8).Header.Caption = "Ape.Paterno"
                .Columns(8).Width = 110
                .Columns(9).Header.Caption = "Ape.Materno"
                .Columns(9).Width = 110
                .Columns(10).Header.Caption = "Estado"
                .Columns(10).Width = 100
                .Columns(11).Header.Caption = "Sede"
                .Columns(11).Width = 100
            End With
        End With
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            txtdni.Text = dtg_Listado.ActiveRow.Cells(0).Value
            Dim desc As String = dtg_Listado.ActiveRow.Cells(7).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(8).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(9).Value.ToString
            If MsgBox("¿Esta Seguro de Eliminar el Usuario : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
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
        'Seleccionamos un registro y obtenemos los datos'
        If dtg_Listado.Rows.Count > 0 Then
            If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                cbxarea.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                cbxsubarea.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                cbxcargo.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(5).Value.ToString
                txtnombre.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString
                txtape_pat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString
                txtape_mat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(9).Value.ToString
                cbxsede.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells("Sede").Value.ToString
                cbxestado.SelectedIndex = IIf(dtg_Listado.DisplayLayout.ActiveRow.Cells(10).Value.ToString = "ACTIVO", 0, 1)
                txtabreviatura.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(13).Value.ToString
                txtcorreo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(14).Value.ToString
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        'Seleccionamos un registro y obtenemos los datos'
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (operacion = 1) Then
                txtdni.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                If (txtdni.Text.ToString.Length <> 0) Then
                    cbxarea.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                    cbxsubarea.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                    cbxcargo.Value = dtg_Listado.DisplayLayout.ActiveRow.Cells(5).Value.ToString
                    txtnombre.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString
                    txtape_pat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString
                    txtape_mat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(9).Value.ToString
                    cbxestado.SelectedIndex = IIf(dtg_Listado.DisplayLayout.ActiveRow.Cells(10).Value.ToString = "ACTIVO", 0, 1)
                    txtabreviatura.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(13).Value.ToString
                    txtcorreo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(14).Value.ToString
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxarea_ValueChanged(sender As Object, e As EventArgs) Handles cbxarea.ValueChanged
        Try
            Consultar_SubAreas(cbxarea.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_area_Click(sender As Object, e As EventArgs) Handles btnnuevo_area.Click
        'Abrimos el formulario de areas
        VP_NewRegist = True
        VP_NewCod = 0
        Dim f As New FrmAreas
        f.ShowDialog()
        If VP_NewCod <> 0 Then
            ListarAreas()
            cbxarea.Value = VP_NewCod
        End If
        VP_NewCod = 0
        VP_NewRegist = False
    End Sub

    Private Sub btnnuevo_subarea_Click(sender As Object, e As EventArgs) Handles btnnuevo_subarea.Click
        'Abrimos el formulario de subareas
        VP_NewRegist = True
        VP_NewCod = 0
        VP_NewSecund = cbxarea.Value
        Dim f As New FrmSubAreas
        f.ShowDialog()
        If VP_NewCod <> 0 Then
            cbxarea.Value = VP_NewSecund
            Consultar_SubAreas(VP_NewSecund)
            cbxsubarea.Value = VP_NewCod
        End If
        VP_NewCod = 0
        VP_NewRegist = False
    End Sub

    Private Sub btnnuevo_cargo_Click(sender As Object, e As EventArgs) Handles btnnuevo_cargo.Click
        'Abrimos el formulario de cargos
        VP_NewRegist = True
        VP_NewCod = 0
        Dim f As New FrmCargos
        f.ShowDialog()
        If VP_NewCod <> 0 Then
            ListarCargos()
            cbxcargo.Value = VP_NewCod
        End If
        VP_NewCod = 0
        VP_NewRegist = False
    End Sub
    Private Sub ObtenerDatosReniec(nrodoc As String)
        'Consultando Datos de Reniec'
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim url = $"https://api.apis.net.pe/v1/dni?numero={nrodoc}"
        Dim request = CType(WebRequest.Create(url), HttpWebRequest)
        request.Method = "GET"
        request.ContentType = "application/json"
        request.Accept = "application/json"

        Try
            Using response As WebResponse = request.GetResponse()
                Using strReader As Stream = response.GetResponseStream()
                    If strReader Is Nothing Then Return

                    Using objReader As StreamReader = New StreamReader(strReader)
                        Dim responseBody As String = objReader.ReadToEnd()
                        Dim ser As JObject = JObject.Parse(responseBody)
                        Dim data As List(Of JToken) = ser.Children().ToList


                        For Each item As JProperty In data
                            item.CreateReader()
                            Select Case item.Name
                                Case "nombres"
                                    txtnombre.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                                Case "apellidoPaterno"
                                    txtape_pat.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                                Case "apellidoMaterno"
                                    txtape_mat.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                            End Select
                        Next
                    End Using
                End Using
            End Using
            obtener_abreviatura()
        Catch ex As WebException
        End Try
    End Sub
    Private Sub txtdni_ValueChanged(sender As Object, e As EventArgs) Handles txtdni.TextChanged

        If (txtdni.Text.Length = 8) Then
            ObtenerDatosReniec(txtdni.Text)
        End If
    End Sub

    Private Sub txtdni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdni.KeyPress
        basicas.ValidarNumeros(e)
    End Sub
    Sub obtener_abreviatura()
        txtabreviatura.Text = txtnombre.Text.Substring(0, 1) & txtape_pat.Text.Substring(0, 1) & txtape_mat.Text.Substring(0, 1)
    End Sub
    Private Sub txtnombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnombre.KeyPress
        basicas.ValidarLetras(e)
        obtener_abreviatura()
    End Sub
    Private Sub txtape_mat_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtape_mat.KeyPress
        basicas.ValidarLetras(e)
        obtener_abreviatura()
    End Sub
    Private Sub txtape_pat_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtape_pat.KeyPress
        basicas.ValidarLetras(e)
        obtener_abreviatura()
    End Sub
    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub btnpermisos_Click(sender As Object, e As EventArgs) Handles btnpermisos_appescritorio.Click
        If (dtg_Listado.Rows.Count > 0) Then
            If (dtg_Listado.ActiveRow.Cells("tipo").Value.ToString = "SISTEMA") Then
                Dim f As New FAsignacionPermisos
                f.tipo_permiso = "APP ESCRITORIO"
                f.dni = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f.ShowDialog()
            Else
                msj_advert("El Colaborador seleccionado no tiene el Tipo : Usuario de Sistema")
            End If
        Else

            msj_advert("Por Favor Seleccione un Usuario")
        End If
    End Sub
    Private Sub txtnombre_MouseEnter(sender As Object, e As EventArgs) Handles txtnombre.GotFocus
        basicas.FormatoCampoActivo(txtnombre)
    End Sub
    Private Sub txtnombre_MouseLeave(sender As Object, e As EventArgs) Handles txtnombre.LostFocus
        basicas.FormatoCampoInactivo(txtnombre)
    End Sub
    Private Sub txtape_mat_MouseEnter(sender As Object, e As EventArgs) Handles txtape_mat.GotFocus
        basicas.FormatoCampoActivo(txtape_mat)
    End Sub
    Private Sub txtape_mat_MouseLeave(sender As Object, e As EventArgs) Handles txtape_mat.LostFocus
        basicas.FormatoCampoInactivo(txtape_mat)
    End Sub
    Private Sub txtape_pat_MouseEnter(sender As Object, e As EventArgs) Handles txtape_pat.GotFocus
        basicas.FormatoCampoActivo(txtape_pat)
    End Sub
    Private Sub txtape_pat_MouseLeave(sender As Object, e As EventArgs) Handles txtape_pat.LostFocus
        basicas.FormatoCampoInactivo(txtape_pat)
    End Sub
    Private Sub txtdni_MouseEnter(sender As Object, e As EventArgs) Handles txtdni.GotFocus
        basicas.FormatoCampoActivo(txtdni)
    End Sub
    Private Sub txtdni_MouseLeave(sender As Object, e As EventArgs) Handles txtdni.LostFocus
        basicas.FormatoCampoInactivo(txtdni)
    End Sub

    Private Sub cbxarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxarea.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxsubarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxsubarea.InitializeLayout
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

    Private Sub cbxcargo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcargo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
                .Columns(2).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnpermiso_appmovil_Click(sender As Object, e As EventArgs) Handles btnpermiso_appmovil.Click
        If (dtg_Listado.Rows.Count > 0) Then
            Dim f As New FAsignacionPermisos
            f.tipo_permiso = "APP MOVIL"
            f.dni = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            f.ShowDialog()
        Else
            msj_advert("Por Favor Seleccione un Usuario")
        End If
    End Sub

    Private Sub btnasignarempresas_Click(sender As Object, e As EventArgs) Handles btnasignarempresas.Click
        If (dtg_Listado.Rows.Count > 0) Then
            Dim f As New v1_FrmAsignacionSucursalesClientes
            f.dniuser = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            f.ShowDialog()
        Else
            msj_advert("Por Favor Seleccione un Usuario")
        End If
    End Sub
End Class