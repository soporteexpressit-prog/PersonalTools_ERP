Imports System.Data
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FrmAprobacionDocumento
    Public codigo As Integer = 0
    Public operacion As Integer = 0
    Public Dttmp_testigos As New DataTable("Dttmp_testigos")
    Private codreturn As Integer = 0

    Public exstension As String
    Public archivo As Byte()
    Dim tempFilePath As String
    Public correo As String
    Public tipodocumento As String
    Public codigointerno As String
    Sub Mantenimiento()
        'Consultamos todas las areas
        Dim obj As New CoDocumentos
        Dim cn As New CnAreas
        obj.Operacion = operacion
        obj.Id = codigo
        obj.DniResponsable = FI_DniUsuario
        obj.Descripcion = txtcomentario.Text
        obj.Estado = cbxestado.Text
        Dim MensajeBgWk As String = cn.Cn_MantenimientoAprobaciones(obj)
        VP_NewCod = obj.CodigoRetorno
        codreturn = VP_NewCod
        If (obj.CodigoError = 0) Then
            EnviarCorreo_Requerimiento(v_correo_automat_usuario, v_correo_automat_clave)
            msj_ok(MensajeBgWk)
            Dispose()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (txtcomentario.Text.Length = 0) Then
                msj_advert("Ingrese un Comentario")
                Return
            Else
                Mantenimiento()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbxestado.SelectedIndex = 0

        If archivo IsNot Nothing AndAlso archivo.Length > 0 Then
            Dim appDirectory As String = Application.StartupPath
            tempFilePath = Path.Combine(appDirectory, "documento" & exstension)
            File.WriteAllBytes(tempFilePath, archivo)

            WebBrowser1.Navigate(New Uri(tempFilePath))
        Else
            MessageBox.Show("No se encontró el archivo PDF en la base de datos.")
        End If


    End Sub



    Sub EnviarCorreo_Requerimiento(emisor As String, password As String)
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

  <title>" & IIf(cbxestado.SelectedIndex = 0, "Documento " & codigointerno & " Aprobado", "Documento " & codigointerno & " Rechazado") & "</title>

  <link rel=""stylesheet"" href=""https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css"" integrity=""sha384-1BmE4kWBq78iYhFldvKuhfTAU6auU8tT94WrHftjDbrCEXSU1oBoqyl2QvZ6jIW3"" crossorigin=""anonymous"">

  <style>
    /* Space out content a bit */
    body {
      padding-top: 20px;
      padding-bottom: 20px;
    }

    /* Everything but the jumbotron gets side spacing for mobile first views */
    .header,
    .marketing,
    .footer {
      padding-right: 15px;
      padding-left: 15px;
    }

    /* Custom page header */
    .header {
      padding-bottom: 20px;
      border-bottom: 1px solid #e5e5e5;
    }

    /* Make the masthead heading the same height as the navigation */
    .header h3 {
      margin-top: 0;
      margin-bottom: 0;
      line-height: 40px;
    }

    /* Custom page footer */
    .footer {
      padding-top: 19px;
      color: #777;
      border-top: 1px solid #e5e5e5;
    }

    /* Customize container */
    @media (min-width: 768px) {
      .container {
        /*max-width: 730px;*/
      }
    }

    .container-narrow>hr {
      margin: 30px 0;
    }

    /* Main marketing message and sign up button */
    .jumbotron {
      text-align: center;
      border-bottom: 1px solid #e5e5e5;
    }

    .jumbotron .btn {
      padding: 14px 24px;
      font-size: 21px;
    }

    /* Supporting marketing content */
    .marketing {
      margin: 40px 0;
    }

    .marketing p+h4 {
      margin-top: 28px;
    }

    /* Responsive: Portrait tablets and up */
    @media screen and (min-width: 768px) {

      /* Remove the padding we set earlier */
      .header,
      .marketing,
      .footer {
        padding-right: 0;
        padding-left: 0;
      }

      /* Space out the masthead */
      .header {
        margin-bottom: 30px;
      }

      /* Remove the bottom border on the jumbotron for visual effect */
      .jumbotron {
        border-bottom: 0;
      }
    }

    /* RD: making vertical align great again */
    .table>tbody>tr>td {
      vertical-align: middle;
    }
  </style>
</head>

<body>
 <p class=""lead"">Se informa que el tipo de documento " & tipodocumento & " - " & codigointerno & IIf(cbxestado.SelectedIndex = 0, " Fue Aprobado", " Fue Rechazado") & " por el Usuario : " & FI_Usuario & ".</p>

</body>
</html>
"
            correos.To.Clear()
            correos.Body = html_cabecer
            correos.Subject = IIf(cbxestado.SelectedIndex = 0, "Documento " & codigointerno & " Aprobado", "Documento " & codigointerno & " Rechazado")
            correos.IsBodyHtml = True
            envios.EnableSsl = True
            correos.To.Add(Trim("irq@inglebyfarms.com"))
            envios.UseDefaultCredentials = False
            correos.From = New MailAddress(emisor)
            envios.Credentials = New NetworkCredential(emisor, password)
            envios.Host = "smtp.office365.com"
            envios.Port = 587
            envios.Send(correos)
            correos.Attachments.Dispose()
            correos.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Mensajeria 1.0 vb.net ® ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Dispose()
    End Sub

End Class
