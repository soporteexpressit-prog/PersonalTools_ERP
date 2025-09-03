Imports CapaNegocio
Imports CapaObjetos

Public Class FrmActualizarEncuesta
    'Formulario para la Actualización de la encuesta seleccionada previamente
    Public codigo As Integer = 0
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub txtproblema_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtsolucion.KeyPress, txtproblema.KeyPress
        basicas.ValidarLetras_sincoma(e)
    End Sub

    Private Sub txtcant_buzon_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtcant_encuesta.KeyPress, txtcant_buzon.KeyPress, txt_cant_comite.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        Dim MensajeBgWk As String = la.Cn_ActualizarEncuesta(codigo, txtcant_encuesta.Text, txt_cant_comite.Text, txtcant_buzon.Text, txtproblema.Text, txtsolucion.Text, fecha.Value, txtresponsable.Text, txtcant_personas.Text)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            Close()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private Sub btnagregar_labores_Click(sender As Object, e As EventArgs) Handles btnagregar_labores.Click
        If (txtcant_encuesta.Text.Length = 0) Then
            msj_advert("No ha ingresado la cantidad de encuesta")
            txtcant_encuesta.Focus()
            Return
        End If
        If (txt_cant_comite.Text.Length = 0) Then
            msj_advert("No ha ingresado la cantidad de comite")
            txt_cant_comite.Focus()
            Return
        End If
        If (txtcant_buzon.Text.Length = 0) Then
            msj_advert("No ha ingresado la cantidad de buzon")
            txtcant_buzon.Focus()
            Return
        End If
        If (txtresponsable.Text.Length = 0) Then
            msj_advert("No ha ingresado el Responsable")
            txtcant_buzon.Focus()
            Return
        End If
        If CInt(txtcant_buzon.Text) = 0 AndAlso CInt(txt_cant_comite.Text) = 0 AndAlso CInt(txtcant_encuesta.Text) = 0 Then
            msj_advert("No ha ingresado ninguna cantidad")
            Return
        End If
        If (txtcant_personas.Text.Length = 0) Then
            msj_advert("Cantidad de Personas no Válida")
            txtcant_personas.Select()
            Return
        End If
        Guardar()
    End Sub


End Class