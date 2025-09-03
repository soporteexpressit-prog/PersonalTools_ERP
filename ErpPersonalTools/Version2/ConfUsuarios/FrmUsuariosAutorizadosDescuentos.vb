Imports System.Net
Imports System.Net.Mail
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmCompartirConsolidado

    Private cn_data As New CnDescuentos
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Public codigo_descuento As Integer
    Public descuento As String = ""
    Private codapd As Integer

    Dim email_destinatario As String = ""
    Dim clave As String = ""

    Sub Mantenimiento()
        'Validamos los campos antes de guardar'
        Try
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdni.Text = "" OrElse txtdni.Text.Length = 0) Then
                msj_advert("No ha seleccionado ninguna Persona")
                txtdni.Select()
                Return
            End If

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            Dim obj As New Co_Descuentos
            obj.Operacion = 0
            obj.Codapd = codapd
            obj.Codcatitems = codigo_descuento
            obj.Dni = txtdni.Text
            obj.Datos = txtdatos.Text
            MensajeBgWk = cn_data.Cn_MantenimientoPersonalAutorizadoDescuento(obj)
            e.Result = obj.Coderror
            email_destinatario = obj.Email
            clave = obj.Clave
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Sub eliminar()
        Dim obj As New Co_Descuentos
        obj.Operacion = 1
        obj.Codapd = codapd
        obj.Dni = ""
        obj.Datos = ""
        MensajeBgWk = cn_data.Cn_MantenimientoPersonalAutorizadoDescuento(obj)
        msj_ok(MensajeBgWk)
        Consultar()
    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New Co_Descuentos
        obj.Codigo = codigo_descuento
        dtg_Listado.DataSource = cn_data.Cn_ConsultarPersonalAutorizadoDescuento(obj)
    End Sub
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    If (email_destinatario.Length <> 0) Then
                        enviarCorreo("Nuevo Acceso al App Móvil Operaciones", email_destinatario, txtdatos.Text, descuento)
                    End If
                    Consultar()
                Else
                    msj_advert(MensajeBgWk)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub enviarCorreo(asunto As String, destinatario As String, datos_destinatario As String, concepto As String)
        Try
            Dim correos As New MailMessage
            Dim envios As New SmtpClient
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

            Dim html_cabecer As String = "<!DOCTYPE html>
        <head>
          <meta charset=""utf-8"">
          <meta name=""viewport"" content=""width=device-width, initial-scale=1, shrink-to-fit=no"">
          <meta name=""description"" content="""">
          <meta name=""author"" content="""">
          <link rel=""icon"" href=""../../../../favicon.ico"">

          <link rel=""stylesheet"" href=""https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css"" integrity=""sha384-1BmE4kWBq78iYhFldvKuhfTAU6auU8tT94WrHftjDbrCEXSU1oBoqyl2QvZ6jIW3"" crossorigin=""anonymous"">
        </head>

        <body>
         <p class=""lead""> Hola " & datos_destinatario & " .</p>

            <p class=""lead""> Se te autorizo un nuevo concepto de descuento (" & concepto & ") en el App Móvil Operaciones, para registrar al personal correspondiente.</p>
            <p class=""lead""> Tu clave de acceso es : " & clave & "</p>
        </body> 
        </html>
        "
            correos.To.Clear()
            correos.Body = html_cabecer
            correos.Subject = asunto
            correos.IsBodyHtml = True
            envios.EnableSsl = True
            correos.To.Add(destinatario)
            correos.From = New MailAddress(v_correo_automat_usuario)
            envios.Credentials = New NetworkCredential(v_correo_automat_usuario, v_correo_automat_clave)

            'Datos importantes no modificables para tener acceso a las cuentas
            envios.Host = "smtp.office365.com"
            envios.Port = 587
            envios.Send(correos)
            correos.Attachments.Dispose()
            correos.Dispose()
            panel_cargando.Visible = False
            msj_ok("SE NOTIFICÓ POR EMAIL AL USUARIO")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Mensajeria 1.0 vb.net ® ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdatos.Focus()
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
            Consultar()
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
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Dni"
                .Columns(2).Width = 100
                .Columns(3).Header.Caption = "Datos"
                .Columns(3).Width = 300

                .Columns(4).Header.Caption = ""
                .Columns(4).Width = 100
                .Columns(4).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(4).CellButtonAppearance.Image = My.Resources.cancel
                .Columns(4).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
            End With
        End With
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub


    Private Sub txtdni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdni.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtnombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdatos.KeyPress
        basicas.ValidarLetras(e)
    End Sub

    Private Sub txtnombre_MouseEnter(sender As Object, e As EventArgs) Handles txtdatos.GotFocus
        basicas.FormatoCampoActivo(txtdatos)
    End Sub
    Private Sub txtnombre_MouseLeave(sender As Object, e As EventArgs) Handles txtdatos.LostFocus
        basicas.FormatoCampoInactivo(txtdatos)
    End Sub

    Private Sub txtdni_MouseEnter(sender As Object, e As EventArgs) Handles txtdni.GotFocus
        basicas.FormatoCampoActivo(txtdni)
    End Sub
    Private Sub txtdni_MouseLeave(sender As Object, e As EventArgs) Handles txtdni.LostFocus
        basicas.FormatoCampoInactivo(txtdni)
    End Sub

    Function Validar_Personas() As Boolean
        Dim v As Boolean = False
        If (dtg_Listado.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtg_Listado.Rows.Count - 1
                If (VP_DniResponsable = dtg_Listado.Rows(i).Cells(1).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function

    Sub AbrirForm_Personas()
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length <> 0) Then
            If Validar_Personas() Then
                msj_advert("Responsable ya fue Agregado a la Lista")
                VP_DniResponsable = ""
                VP_Responsable = ""
                txtdni.Text = ""
                txtdatos.Text = ""
                AbrirForm_Personas()
            Else
                txtdni.Text = VP_DniResponsable
                txtdatos.Text = VP_Responsable
            End If
        End If
        VP_DniResponsable = ""
    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles btnbuscar_productos.Click
        AbrirForm_Personas()
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
        panel_cargando.Visible = True
    End Sub

    Private Sub dtg_Listado_ClickCellButton(sender As Object, e As CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado
                If (e.Cell.Column.Key = "btneliminar") Then
                    codapd = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                    eliminar()
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class