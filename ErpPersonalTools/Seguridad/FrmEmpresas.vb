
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

Public Class FrmEmpresas
    Dim cn_empresa As New CnEmpresas
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim ruc As String = 0
    Dim vista As New DataView

    Sub Nuevo()
        operacion = 0
        Cambio()
        limpiar()
    End Sub
    Sub limpiar()
        txtruc.Clear()
        txtrazonsocial.Clear()
        txttelefono.Clear()
        txtdireccion.Clear()
        txtruc.Enabled = True
        txtruc.Select()
        ruc = 0
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub
    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btneditar.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtruc.Clear()
        txtrazonsocial.Clear()
        txtdireccion.Clear()
        txttelefono.Clear()
        txtruc.Enabled = False
        txtdireccion.Enabled = False
        txttelefono.Enabled = False
        txtrazonsocial.Enabled = False
    End Sub
    Private Sub FrmAreas_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F1
                btnnuevo.PerformClick()
            Case Keys.F2
                btneditar.PerformClick()
            Case Keys.F3
                btncancelar.PerformClick()
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtruc.Text = "" OrElse txtruc.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) Then
                If txtrazonsocial.Text = "" OrElse txtrazonsocial.Text.Length = 0 Then
                    msj_advert("Razon Social no Válida")
                    Return
                End If
                If txtdireccion.Text = "" OrElse txtdireccion.Text.Length = 0 Then
                    msj_advert("Dirección no Válida")
                    Return
                End If
                If txttelefono.Text = "" OrElse txttelefono.Text.Length = 0 Then
                    msj_advert("Telefono no Válido")
                    Return
                End If
            End If

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                ruc = IIf(txtruc.Text.Length = 0, 0, txtruc.Text)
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
        txtrazonsocial.Enabled = True
        txttelefono.Enabled = True
        txtdireccion.Enabled = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoEmpresas With {
                .Operacion = operacion,
                .Ruc = ruc,
                .Razon_social = txtrazonsocial.Text,
                .Telefono = txttelefono.Text,
                .Direccion = txtdireccion.Text
            }
            MensajeBgWk = cn_empresa.Cn_Mantenimiento(obj)
            'VP_NewCod = obj.Codreturn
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
                    If (VP_NewRegist) Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
                txtrazonsocial.Focus()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txtrazonsocial.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtrazonsocial.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            If (VP_NewRegist) Then
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        Dim cn_empresa As New CnEmpresas
        ToolStrip1.Enabled = True
        Dim obj As New CoEmpresas
        obj.Razon_social = ""
        dtg_Listado.DataSource = cn_empresa.Cn_Consultar(obj)
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        With e.Layout
            '.EmptyRowSettings.ShowEmptyRows = True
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
                .Columns(0).Header.Caption = "Ruc"
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 280
                .Columns(1).Header.Caption = "Razon Social"
                .Columns(2).CellClickAction = CellClickAction.CellSelect
                .Columns(2).Width = 100
                .Columns(2).Header.Caption = "Telefono"
                .Columns(2).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(3).Width = 280
                .Columns(3).Header.Caption = "Dirección"
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub
    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            ruc = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            Dim desc As String = dtg_Listado.ActiveRow.Cells(1).Value.ToString
            If MsgBox("¿Esta Seguro de Eliminar la Empresa : " & desc & " ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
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
            If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                operacion = 1
                Cambio()
                txtdireccion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                txttelefono.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                txtrazonsocial.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtruc.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                ruc = txtruc.Text
                txtrazonsocial.Focus()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) AndAlso (operacion = 1) Then
                txtdireccion.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                txttelefono.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                txtrazonsocial.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                txtruc.Text = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                ruc = txtruc.Text
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtdescripcion_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtrazonsocial.KeyPress
        basicas.ValidarLetrasyNumeros(e)
    End Sub
    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtrazonsocial.GotFocus
        basicas.FormatoCampoActivo(txtrazonsocial)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtrazonsocial.LostFocus
        basicas.FormatoCampoInactivo(txtrazonsocial)
    End Sub

    Private Sub txttelefono_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txttelefono.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtruc_ValueChanged(sender As Object, e As EventArgs) Handles txtruc.ValueChanged
        If (txtruc.Text.Length = 11) Then
            ObtenerDatosReniec(txtruc.Text)
        End If
    End Sub
    Private Sub ObtenerDatosReniec(nrodoc As String)
        'Consultando Datos de Reniec'
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim url = $"https://dni.optimizeperu.com/api/company/{nrodoc}"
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
                                Case "razon_social"
                                    txtrazonsocial.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                                Case "domicilio_fiscal"
                                    txtdireccion.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                                    'Case "last_name"
                                    '    txtape_mat.Text = (item.Value.ToString.Replace("{", "")).Replace("}", "")
                            End Select
                        Next
                    End Using
                End Using
            End Using
        Catch ex As WebException
        End Try
    End Sub

    Private Sub txtruc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtruc.KeyPress
        basicas.ValidarNumeros(e)
    End Sub
End Class