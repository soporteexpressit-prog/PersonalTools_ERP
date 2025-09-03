Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FControl_Credenciales
    Dim tbcabeceratmp As New DataTable
    Dim tbdetalletmp As New DataTable

    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Sub Baja()
        Try
            Dim MensajeBgWk As String = ""
            Dim obj As New CoCtaCredencial
            Dim cn_item As New CnCtaCredencial
            obj.Operacion = 2
            obj.Codcre = dtg_Listado.ActiveRow.Cells(0).Value
            obj.Dni = ""
            obj.Codgc = 0
            obj.User_dominio = ""
            obj.Clave_dominio = ""
            obj.User_email = ""
            obj.Clave_email = ""
            obj.Fechaapertura = Now.Date
            obj.Fechabaja = Now.Date
            obj.Iduser = FI_DniUsuario
            obj.Nombre = ""
            MensajeBgWk = cn_item.Cn_Mantenimiento(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
                btnconsultar.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoCtaCredencial
            Dim cn As New CnCtaCredencial
            Dim ds As New DataSet
            ds = cn.Cn_Consultar(obj)
            tbcabeceratmp = New DataTable
            tbdetalletmp = New DataTable
            tbcabeceratmp.TableName = "tmp1"
            tbdetalletmp.TableName = "tmp2"
            tbcabeceratmp = ds.Tables(0)
            tbdetalletmp = ds.Tables(1)
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim fecha_baja As String = dtg_Listado.Rows(index).Cells(13).Value.ToString

                If (fecha_baja.Length > 0) Then
                    For i = 2 To 5
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    Next
                Else
                    For i = 2 To 5
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                        dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    Next
                End If
            Next
        End If
    End Sub

    Sub Colorear_detalle()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtgdetalle.Rows.Count > 0) Then
            For index As Integer = 0 To dtgdetalle.Rows.Count - 1
                Dim fecha_baja As String = dtgdetalle.Rows(index).Cells(7).Value.ToString

                If (fecha_baja.Length > 0) Then
                    For i = 2 To 2
                        dtgdetalle.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtgdetalle.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtgdetalle.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(195, 175, 160)
                        dtgdetalle.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    Next
                Else
                    For i = 2 To 2
                        dtgdetalle.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtgdetalle.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).Appearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtgdetalle.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.FromArgb(125, 150, 100)
                        dtgdetalle.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                        dtgdetalle.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    Next
                End If
            Next
        End If
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btnconsultar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtg_Listado.DataSource = tbcabeceratmp
            Colorear()

            ToolStrip1.Enabled = True
            If (dtg_Listado.Rows.Count <> 0) Then
                dtg_Listado.DisplayLayout.Bands(0).Groups.Clear()
                Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
                band.RowLayoutStyle = RowLayoutStyle.GroupLayout

                Dim group_cabecera As UltraGridGroup = band.Groups.Add("0", "")
                band.Columns("nombre_cta").RowLayoutColumnInfo.ParentGroup = group_cabecera
                band.Columns(0).RowLayoutColumnInfo.ParentGroup = group_cabecera
                band.Columns(1).RowLayoutColumnInfo.ParentGroup = group_cabecera

                Dim group_1 As UltraGridGroup = band.Groups.Add("1", "Usuario")
                band.Columns(2).RowLayoutColumnInfo.ParentGroup = group_1
                band.Columns(3).RowLayoutColumnInfo.ParentGroup = group_1
                band.Columns(4).RowLayoutColumnInfo.ParentGroup = group_1
                band.Columns(5).RowLayoutColumnInfo.ParentGroup = group_1

                Dim group_2 As UltraGridGroup = band.Groups.Add("2", "Dominio / Acceso Remoto")
                band.Columns(6).RowLayoutColumnInfo.ParentGroup = group_2
                band.Columns(7).RowLayoutColumnInfo.ParentGroup = group_2
                band.Columns(8).RowLayoutColumnInfo.ParentGroup = group_2

                Dim group_3 As UltraGridGroup = band.Groups.Add("3", "Correo Electrónico")
                band.Columns(9).RowLayoutColumnInfo.ParentGroup = group_3
                band.Columns(10).RowLayoutColumnInfo.ParentGroup = group_3
                band.Columns(11).RowLayoutColumnInfo.ParentGroup = group_3

                Dim group_4 As UltraGridGroup = band.Groups.Add("4", "")
                band.Columns(12).RowLayoutColumnInfo.ParentGroup = group_4
                band.Columns(13).RowLayoutColumnInfo.ParentGroup = group_4
            End If
        End If
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            btnconsultar.PerformClick()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            With e.Layout.Bands(0)
                .Columns(1).Header.Caption = "Grupo"
                .Columns(2).Header.Caption = "Dni"
                .Columns(3).Header.Caption = "Nombre"
                .Columns(3).Width = 120
                .Columns(4).Header.Caption = "Ape.Paterno"
                .Columns(4).Width = 120
                .Columns(5).Header.Caption = "Ape.Materno"
                .Columns(5).Width = 120
                .Columns(6).Header.Caption = "Usuario"
                .Columns(6).Width = 150
                .Columns(7).Header.Caption = "Clave"
                .Columns(7).Hidden = True
                .Columns(8).Header.Caption = ""
                .Columns(8).Width = 50
                .Columns(8).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(8).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(8).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(8).Hidden = True
                .Columns(9).Header.Caption = "Email"
                .Columns(9).Width = 150
                .Columns(9).Width = 130
                .Columns(10).Header.Caption = "Clave"
                .Columns(10).Hidden = True
                .Columns(11).Header.Caption = ""
                .Columns(11).Width = 50
                .Columns(11).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(11).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(11).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(11).Hidden = True
                .Columns(12).Header.Caption = "F.Apertura"
                .Columns(13).Header.Caption = "F.Baja"
                .Columns(12).CellDisplayStyle = CellClickAction.RowSelect
                .Columns(13).CellDisplayStyle = CellClickAction.RowSelect

                .Columns(14).Hidden = True
                .Columns(15).Hidden = True
                .Columns("nombre_cta").Header.VisiblePosition = 3
                .Columns("nombre_cta").Header.Caption = "Nombre Cuenta"
                .Columns("nombre_cta").Width = 150
            End With

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Dim f As New FrmNuevoCtaCredencial
        VP_Consular = False
        f.ShowDialog()
        If (VP_Consular) Then
            btnconsultar.PerformClick()
        End If
    End Sub

    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click

        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Cuentas", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'Configuramos las teclas de accesos directos
        'Try
        '    Select Case e.KeyData
        '        Case Windows.Forms.Keys.F1
        '            btn_nuevo.PerformClick()
        '        Case Windows.Forms.Keys.F2
        '            btn_editar.PerformClick()
        '        Case Windows.Forms.Keys.F3
        '            btn_baja.PerformClick()
        '        Case Windows.Forms.Keys.F4
        '            btnexportar_excel.PerformClick()
        '        Case Windows.Forms.Keys.F5
        '            btnconsultar.PerformClick()
        '        Case Windows.Forms.Keys.Escape
        '            btn_cerrar.PerformClick()
        '    End Select
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub

    Private Sub btn_editar_Click(sender As Object, e As EventArgs) Handles btn_editar.Click
        'Le damos doble click a la celda para poder editar los datos del item
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FrmNuevoCtaCredencial
                f._edit = True
                f._codcr = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f._dni_rp = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                f._datos = dtg_Listado.ActiveRow.Cells(3).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(4).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(5).Value.ToString
                f._grupo = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                f._user1 = dtg_Listado.ActiveRow.Cells(6).Value.ToString
                'f._clave1 = dtg_Listado.ActiveRow.Cells(14).Value.ToString
                f._email = dtg_Listado.ActiveRow.Cells(9).Value.ToString
                'f._clave2 = dtg_Listado.ActiveRow.Cells(15).Value.ToString
                f._fecha = dtg_Listado.ActiveRow.Cells(12).Value.ToString
                f._datos = dtg_Listado.ActiveRow.Cells("nombre_cta").Value.ToString
                VP_Consular = False
                f.ShowDialog()
                If (VP_Consular) Then
                    Consultar()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_baja.Click
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim datos As String = dtg_Listado.ActiveRow.Cells(3).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(4).Value.ToString & " " & dtg_Listado.ActiveRow.Cells(5).Value.ToString
                If MsgBox("¿Esta Seguro de Dar de Baja ha " & datos.ToUpper & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    Baja()
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub btnconsultar_Click(sender As Object, e As EventArgs) Handles btnconsultar.Click
        Ptbx_Cargando.Visible = True
        btnconsultar.Enabled = False
        Consultar()
    End Sub

    Private Sub dtg_Listado_AfterRowActivate(sender As Object, e As EventArgs) Handles dtg_Listado.AfterRowActivate
        Try
            If (dtg_Listado.ActiveRow.Cells(11).Value.ToString.Length <> 0) Then
                Dim v As New DataView
                v.Table = tbdetalletmp
                v.RowFilter = String.Format("codcre={0}", dtg_Listado.ActiveRow.Cells(0).Value.ToString)
                dtgdetalle.DataSource = v
                Colorear_detalle()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Consultar_Detalle()
        Try
            Dim obj As New CoCtaCredencial
            Dim cn As New CnCtaCredencial
            obj.Codcre = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            dtgdetalle.DataSource = cn.Cn_ConsultarDetalle(obj)
            Colorear_detalle()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnnuevo_detalle.Click
        Dim f As New FrmNuevoDetalleCredencial
        f._codcr = dtg_Listado.ActiveRow.Cells(0).Value.ToString
        VP_Consular = False
        f.ShowDialog()
        If (VP_Consular) Then
            btnconsultar.PerformClick()
        End If
    End Sub

    Private Sub dtgdetalle_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgdetalle.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Nombre App"
                .Columns(2).Width = 150
                .Columns(3).Header.Caption = "Usuario"
                .Columns(4).Header.Caption = "Clave"
                .Columns(5).Header.Caption = ""
                .Columns(5).Width = 50
                .Columns(5).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(5).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(5).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(6).Header.Caption = "F.Apertura"
                .Columns(7).Header.Caption = "F.de Baja"
                .Columns(6).CellDisplayStyle = CellClickAction.RowSelect
                .Columns(7).CellDisplayStyle = CellClickAction.RowSelect
                .Columns(8).Hidden = True
                .Columns(9).Header.Caption = "Link"
                .Columns(10).Header.Caption = "Ip"
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_detalle_Click(sender As Object, e As EventArgs) Handles btneditar_detalle.Click
        Dim f As New FrmNuevoDetalleCredencial
        f._codca = dtgdetalle.ActiveRow.Cells(0).Value.ToString
        f._codcr = dtgdetalle.ActiveRow.Cells(1).Value.ToString
        f._nombreapp = dtgdetalle.ActiveRow.Cells(2).Value.ToString
        f._usuario = dtgdetalle.ActiveRow.Cells(3).Value.ToString
        f._clave = dtgdetalle.ActiveRow.Cells(8).Value.ToString
        f._fecha = dtgdetalle.ActiveRow.Cells(6).Value.ToString
        f._link = dtgdetalle.ActiveRow.Cells(9).Value.ToString
        f._ip = dtgdetalle.ActiveRow.Cells(10).Value.ToString
        f._edit = True
        VP_Consular = False
        f.ShowDialog()
        If VP_Consular Then
            Consultar_Detalle()
        End If
    End Sub

    Sub Validar_Session()
        Dim cn_user As New CnUsuarios
        'Ingresamos al sistema
        Try
            Dim msm As String = ""
            Dim obj As New CoUsuarios
            obj.Dni = FI_DniUsuario
            obj.Clave = txtclave_sesion.Text
            msm = cn_user.Cn_Login(obj)
            If (obj.Coderror = 0) Then
                txtclave.UseSystemPasswordChar = False
            Else
                msj_advert(msm)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        If (txtclave_sesion.Text.Length = 0) Then
            msj_advert("Ingrese su Clave de Sesión")
            txtclave_sesion.Focus()
            Return
        End If
        Validar_Session()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        grupo_ver_credencial.Visible = False
        txtclave_sesion.Clear()
    End Sub


    Private Sub dtgdetalle_ClickCellButton(sender As Object, e As CellEventArgs) Handles dtgdetalle.ClickCellButton
        Try
            If (dtgdetalle.ActiveRow.Cells("ver_clave").Value.ToString.Length <> 0) Then
                With dtgdetalle
                    If (e.Cell.Column.Key = "ver_clave") Then
                        Try
                            txtuser.Text = .ActiveRow.Cells(3).Value.ToString
                            txtclave.Text = .ActiveRow.Cells(8).Value.ToString
                            grupo_ver_credencial.Visible = True
                            txtclave.UseSystemPasswordChar = True
                            grupo1.Text = "Aplicación " & .ActiveRow.Cells(2).Value.ToString
                        Catch ex As Exception
                            basicas.controlException(Name, ex)
                        End Try

                    End If
                End With
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtclave_sesion_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles txtclave_sesion.KeyDown
        If (e.KeyData = Windows.Forms.Keys.Enter) Then
            btnok.PerformClick()
        End If
    End Sub

    Private Sub ToolStripButton1_Click_1(sender As Object, e As EventArgs) Handles btneliminar.Click
        Try
            If (dtgdetalle.Rows.Count > 0) Then
                Dim datos As String = dtgdetalle.ActiveRow.Cells(2).Value.ToString
                If MsgBox("¿Esta Seguro de Eliminar ha " & datos.ToUpper & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then

                    Try
                        Dim MensajeBgWk As String = ""
                        Dim obj As New CoCtaCredencial
                        Dim cn_item As New CnCtaCredencial
                        obj.Operacion = 3
                        obj.Codca = dtgdetalle.ActiveRow.Cells(0).Value.ToString
                        obj.Codcre = 0
                        obj.Nombreapp = ""
                        obj.Usuario = txtuser.Text
                        obj.Clave = txtclave.Text
                        obj.Fechaapertura = Now().Date
                        obj.Fechabaja = Now.Date
                        obj.Link = ""
                        obj.Ip = ""
                        MensajeBgWk = cn_item.Cn_Mantenimiento_Detalle(obj)

                        If (obj.Coderror = 1) Then
                            msj_advert(MensajeBgWk)
                        Else
                            msj_ok(MensajeBgWk)
                            btnconsultar.PerformClick()
                        End If
                    Catch ex As Exception
                        basicas.controlException(Name, ex)
                    End Try
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class