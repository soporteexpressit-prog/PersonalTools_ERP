Imports CapaNegocio
Imports CapaObjetos

Public Class FrmNuevoDetalleCredencial
    Public _codcr As Integer = 0
    Public _codca As Integer = 0
    Public _nombreapp, _usuario, _clave, _link, _ip As String
    Public _fecha As Date = Nothing
    Public _edit As Boolean = False

    Sub mostrar_clave()
        txtclave.UseSystemPasswordChar = IIf(ckmostrar.Checked, False, True)
    End Sub
    Private Sub ckmostrar_CheckedChanged(sender As Object, e As EventArgs) Handles ckmostrar.CheckedChanged
        mostrar_clave()
    End Sub

    Public Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dispose()
    End Sub
    Private Sub FrmNuevoCtaCredencial_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dtfecha_apertura.Value = Now.Date
        If (_edit = True) Then
            ckmostrar.Visible = False
            txtnombre.Text = _nombreapp
            txtuser.Text = _usuario
            txtclave.Text = _clave
            txtlink.Text = _link
            txtip.Text = _ip
        End If
        mostrar_clave()
    End Sub



    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        If (txtnombre.Text.Length = 0) Then
            msj_advert("Ingrese el Nombre")
            txtnombre.Focus()
        ElseIf (txtuser.Text.Length = 0) Then
            msj_advert("Ingrese el Usuario")
            txtuser.Focus()
        ElseIf (txtclave.Text.Length = 0) Then
            msj_advert("Ingrese la Clave")
            txtclave.Focus()
        Else
            Guardar()
        End If

    End Sub
    Sub Guardar()
        Try
            Dim MensajeBgWk As String = ""
            Dim obj As New CoCtaCredencial
            Dim cn_item As New CnCtaCredencial
            obj.Operacion = IIf(_edit = True, 1, 0)
            obj.Codca = _codca
            obj.Codcre = _codcr
            obj.Nombreapp = txtnombre.Text
            obj.Usuario = txtuser.Text
            obj.Clave = txtclave.Text
            obj.Fechaapertura = dtfecha_apertura.Value.ToShortDateString
            obj.Fechabaja = Now.Date
            obj.Link = txtlink.Text
            obj.Ip = txtip.Text
            MensajeBgWk = cn_item.Cn_Mantenimiento_Detalle(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
                Dispose()
                VP_Consular = True
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

End Class