
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmIncidencia
    Dim cn_incid As New CnIncidencia
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer = 0
    Dim codtipbien As Integer = 0
    Public codigo As Integer = 0
    Dim vista As New DataView

    Private Sub FrmMarcas_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) Then
                If (cbxcampaña.Value Is Nothing) Then
                    msj_advert("Seleccione una Campaña")
                    Return
                End If
                If (VP_Idtipo_incidente = 0) Then
                    msj_advert("Seleccione un Tipo de Incidente")
                    Return
                End If
                If (VP_IdLugar = 0) Then
                    msj_advert("Seleccione una Lugar")
                    Return
                End If
                If (VP_RucEmpresa.Length = 0) Then
                    msj_advert("Seleccione una Empresa")
                    Return
                End If
                If (txtitem.Text.Length = 0) Then
                    txtitem.Focus()
                    msj_advert("Item no Válido")
                    Return
                End If
                If (txtdescripcion.Text.Length = 0) Then
                    txtdescripcion.Focus()
                    msj_advert("Descripción no Válida")
                    Return
                End If
                If (txtcantidad.Text.Length = 0) Then
                    txtcantidad.Focus()
                    msj_advert("Cantidad no Válido")
                    Return
                End If

            End If

            If (rbtempresa.Checked) Then
                If (VP_RucEmpresa.Length = 0) Then
                    msj_advert("Selecione una Empresa")
                    Return
                End If
            Else
                If (txtdni.Text <> "NINGUNO") AndAlso (txtdni.Text.Length < 8) Then
                    msj_advert("Dni no Válido")
                    Return
                End If

                If (txtdatos.Text.Length = 0) Then
                    msj_advert("Ingrese los Datos")
                    txtdatos.Focus()
                    Return
                End If
            End If
            If Not BackgroundWorker2.IsBusy Then
                'estado = IIf(cbxestado.SelectedIndex = 0, "S", "N")
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                cod_ubi = cbxubicacion.Value
                cod_campaña = cbxcampaña.Value
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim estado As String = ""

    Dim cod_ubi As Integer = 0
    Dim cod_campaña As Integer = 0


    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoIncidencia
            obj.Operacion = operacion
            obj.Codigo = codigo
            obj.Codtipo = VP_Idtipo_incidente
            obj.Codlugar = VP_IdLugar
            obj.Codcampaña = cod_campaña
            obj.Ruc_emmpresa = IIf(rbtempresa.Checked, VP_RucEmpresa, "00000000000")
            obj.Item = txtitem.Text
            obj.Cantidad = txtcantidad.Text
            obj.Costounitdolar = txtcosto.Text
            obj.Descripcion = txtdescripcion.Text
            obj.Accionadoptada = txtaccionadoptada.Text
            obj.Fecha_inicio = dtfecha.Value
            obj.Hora_inicio = dthora.Value.ToString("yy/MM/dd HH:mm:ss")
            obj.Urlfoto = ""
            obj.Dniusuario = FI_DniUsuario
            obj.Dni_responsable = _dni_rp
            obj.Dni_reportar = _dni_rpa
            obj.Codubicacion = cod_ubi
            obj.Dni = IIf(rbtnatural.Checked, txtdni.Text, "NINGUNO")
            obj.Datos = IIf(rbtnatural.Checked, txtdatos.Text, "NINGUNO")
            MensajeBgWk = cn_incid.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Coderror
            VP_NewSecund = codtipbien
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    VP_Consular = True
                    If (operacion = 0) Then
                        If MsgBox("¿Desea Continuar Registrando el Incidente ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                            txtitem.Clear()
                            txtcantidad.Text = "1"
                            txtcosto.Clear()
                            txtitem.Focus()
                        Else
                            VP_Idtipo_incidente = 0
                            VP_IdLugar = 0
                            VP_RucEmpresa = "00000000000"
                            VP_Empresa = "VARIOS"
                            Close()
                        End If
                    Else
                        VP_Idtipo_incidente = 0
                        VP_IdLugar = 0
                        VP_RucEmpresa = "00000000000"
                        VP_Empresa = "VARIOS"
                        Close()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txttipo.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txttipo.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Dim ruta_foto_editar As String = ""
    Sub ConsultarDatos()
        Dim obj As New CoIncidencia
        Dim cn As New CnIncidencia
        obj.Codigo = codigo
        Dim tb As New DataTable
        tb = cn.Cn_Consultar_x_codigo(obj).Copy
        tb.TableName = "tmp"
        txtcodigo.Text = codigo
        VP_Idtipo_incidente = tb.Rows(0)("CodTipIn").ToString()
        VP_IdLugar = tb.Rows(0)("CodLugar").ToString()
        cod_campaña = tb.Rows(0)("CodCamp").ToString()
        VP_RucEmpresa = tb.Rows(0)("Ruc").ToString()
        _dni_rp = tb.Rows(0)("dni_responsable").ToString()
        _dni_rpa = tb.Rows(0)("dni_reporta").ToString()
        cod_ubi = tb.Rows(0)("codubicacion").ToString()


        cbxcampaña.Value = cod_campaña
        cbxubicacion.Value = cod_ubi
        txtresponsable.Text = tb.Rows(0)("responsable").ToString()
        txtreportar.Text = tb.Rows(0)("reporta").ToString()
        txttipo.Text = tb.Rows(0)("tipo_incidente").ToString()
        txtlugar.Text = tb.Rows(0)("Lugar").ToString()

        txtempresa.Text = tb.Rows(0)("empresa").ToString()
        txtitem.Text = tb.Rows(0)("Item").ToString()
        txtcantidad.Text = tb.Rows(0)("Cantidad").ToString()
        txtcosto.Text = tb.Rows(0)("CostoUnitDolar").ToString()
        txtdescripcion.Text = tb.Rows(0)("descripcion_incidente").ToString()
        txtaccionadoptada.Text = tb.Rows(0)("AccionAdoptada").ToString()
        dtfecha.Value = tb.Rows(0)("FechaInci").ToString()
        dthora.Value = tb.Rows(0)("HoraInci").ToString()

        If (tb.Rows(0)("empresa").ToString() = "NINGUNO") Then
            rbtempresa.Checked = False
            rbtnatural.Checked = True
        Else
            rbtempresa.Checked = True
            rbtnatural.Checked = False
        End If
        txtdni.Text = tb.Rows(0)("dni_pnatural").ToString()
        txtdatos.Text = tb.Rows(0)("datos_pnatural").ToString()


    End Sub
    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _dni_rp = "11111111"
            VP_RucEmpresa = "00000000000"
            txtempresa.Text = "VARIOS"
            ListarUbicacion()
            ListarCampañas()
            dtfecha.Value = Now.Date
            If (codigo <> 0) Then
                operacion = 1
                ConsultarDatos()
            Else
                'cbxestado.SelectedIndex = 0
                'cbxestado.Enabled = False
            End If


        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Sub ListarUbicacion()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarUbicacion(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Ubicación"
        With cbxubicacion
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ListarCampañas()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarCampaña(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Campaña"
        With cbxcampaña
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Dim imagen As Boolean = False
    Dim ruta_origen As String = ""

    Private Sub cbxcampaña_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcampaña.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 150
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxubicacion_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxubicacion.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 150
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub txtcosto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcosto.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub txtcolor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcantidad.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub
    Public _dni_rp As String = ""
    Public _dni_rpa As String = ""
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            If (_dni_rp = VP_DniResponsable) Then
                msj_advert("Seleccione otro Responsable del Área")
                txtresponsable.Text = ""
                _dni_rpa = ""
            Else
                txtresponsable.Text = VP_Responsable
                _dni_rp = VP_DniResponsable
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            If (_dni_rpa = VP_DniResponsable) Then
                msj_advert("Seleccione otro Responsable")
                txtreportar.Text = ""
                _dni_rpa = ""
            Else
                txtreportar.Text = VP_Responsable
                _dni_rpa = VP_DniResponsable
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim f As New FrmBusquedaTipoIncidente
        f.ShowDialog()
        If (VP_tipo_incidente.Length = 0) Then
            msj_advert("Seleccione un Tipo de Incidente")
        Else
            txttipo.Text = VP_tipo_incidente
        End If
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim f As New FrmBuscarEmpresas
        f.ShowDialog()
        If (VP_Empresa.Length = 0) Then
            msj_advert("Seleccione una Empresa")
        Else
            txtempresa.Text = VP_Empresa
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        'Dim f As New FrmBusquedaLugaresTrabajo
        'f.ShowDialog()
        'If (VP_LugarTrabajo.Length = 0) Then
        '    msj_advert("Seleccione un Lugar")
        'Else
        '    txtlugar.Text = VP_LugarTrabajo
        'End If
    End Sub

    Sub cambio()
        If (rbtempresa.Checked) Then
            panel_natural.Visible = False
            txtdni.Text = _dni_rp
            txtdatos.Text = txtresponsable.Text
        Else
            panel_natural.Visible = True
            txtempresa.Text = "NINGUNO"
            VP_RucEmpresa = "00000000000"
        End If
    End Sub
    Private Sub rbtempresa_CheckedChanged(sender As Object, e As EventArgs) Handles rbtempresa.CheckedChanged
        cambio()
    End Sub

    Private Sub rbtnatural_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnatural.CheckedChanged
        cambio()
    End Sub

    Private Sub btnnuevo_tipobien_Click(sender As Object, e As EventArgs) Handles btnnuevo_tipobien.Click
        Dim f As New FrmCampaña
        f.ShowDialog()
        ListarCampañas()
    End Sub
End Class