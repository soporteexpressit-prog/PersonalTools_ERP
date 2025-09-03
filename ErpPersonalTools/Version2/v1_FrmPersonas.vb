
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

Public Class v1_FrmPersonas

    Private cn_usuarios As New CnUsuarios
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Private vista As New DataView
    Private estado As String = ""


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
        cbxestado.SelectedIndex = 0
        txtdni.Select()
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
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
            Dim obj As New CoUsuarios With {
                .Operacion = operacion,
                .Dni = txtdni.Text,
                .Nombre = txtnombre.Text,
                .Ape_pat = txtape_pat.Text,
                .Ape_mat = txtape_mat.Text,
                .Correo = txtcorreo.Text.ToString,
                .Telefono = txttelefono.Text.ToString,
                .Estado = estado
            }
            'Ejecutamos la funcion'
            MensajeBgWk = cn_usuarios.Cn_v1_MantenimientoPersona(obj)
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        dtg_Listado.DataSource = cn_usuarios.Cn_v1_ConsultarPersonas()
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

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos todas las funciones
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            cbxestado.SelectedIndex = 0
            Consultar()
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
            If MsgBox("¿Esta Seguro de Eliminar la Persona : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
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
                Seleccion()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub
    Sub Seleccion()
        txtnombre.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
        txtape_pat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
        txtape_mat.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString

        cbxestado.SelectedIndex = IIf(dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString = "ACTIVO", 0, 1)
        txttelefono.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(5).Value.ToString
        txtcorreo.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(6).Value.ToString
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (operacion = 1) Then
                txtdni.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                If (txtdni.Text.ToString.Length <> 0) Then
                    Seleccion()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
                    Using objReader As New StreamReader(strReader)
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

    Private Sub txtnombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnombre.KeyPress
        basicas.ValidarLetras(e)
    End Sub
    Private Sub txtape_mat_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtape_mat.KeyPress
        basicas.ValidarLetras(e)
    End Sub
    Private Sub txtape_pat_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtape_pat.KeyPress
        basicas.ValidarLetras(e)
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

End Class