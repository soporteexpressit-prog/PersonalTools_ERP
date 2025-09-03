Option Explicit On
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Application = System.Windows.Forms.Application

Public Class FrmLoginv2
    Private cn_user As New CnUsuarios

    Private Sub Login_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        'Preguntamos si queremos salir del sistema
        If MessageBox.Show("¿ Está Seguro de Cancelar el Ingreso ?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = MsgBoxResult.Yes Then
            Me.Hide()
            Dispose()
        End If
    End Sub

    Sub IngresarSistema()
        'Ingresamos al sistema
        Try
            Dim msm As String = ""
            Dim obj As New CoUsuarios
            obj.Dni = txtusuario.Text
            obj.Clave = txtclave.Text
            msm = cn_user.Cn_Login(obj)
            If (obj.Coderror = 0) Then
                Me.Visible = False
                FI_DniUsuario = txtusuario.Text
                FI_Usuario = obj.Nombre
                FI_Sede = obj.Sede
                Dim f As New FrmTipoConexionv2()
                f.ShowDialog()
                Application.ExitThread()
            Else
                msj_advert(msm)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnentrar_Click(sender As Object, e As EventArgs) Handles btnentrar.Click
        'Validamos primero todos los campos para poder entrar al sistema
        Try
            If (txtusuario.Text.Length < 8) Then
                msj_advert("Dni no Válido")
                Return
            End If
            If (txtusuario.Text = "") Then
                msj_advert("Ingrese Usuario")
                Return
            Else
                If (txtclave.Text = "") Then
                    msj_advert("Ingrese Clave")
                    Return
                Else
                    Try
                        IngresarSistema()
                    Catch ex As Exception
                        MsgBox(ex.Message.ToString)
                    End Try
                End If
            End If

        Catch ex As Exception
            msj_error("SIN CONEXIÓN CON EL SERVIDOR")
        End Try
    End Sub

    Private Sub txtusuario_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtusuario.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtusuario_MouseEnter(sender As Object, e As EventArgs) Handles txtusuario.GotFocus
        basicas.FormatoCampoActivo(txtusuario)
    End Sub
    Private Sub txtusuario_MouseLeave(sender As Object, e As EventArgs) Handles txtusuario.LostFocus
        basicas.FormatoCampoInactivo(txtusuario)
    End Sub

    Private Sub txtclave_MouseEnter(sender As Object, e As EventArgs) Handles txtclave.GotFocus
        basicas.FormatoCampoActivo(txtclave)
    End Sub
    Private Sub txtclave_MouseLeave(sender As Object, e As EventArgs) Handles txtclave.LostFocus
        basicas.FormatoCampoInactivo(txtclave)
    End Sub

    Private Sub txtclave_KeyDown(sender As Object, e As KeyEventArgs) Handles txtclave.KeyDown
        If (e.KeyData = Keys.Enter) Then
            btnentrar.PerformClick()
        End If
        If (e.KeyData = Keys.Escape) Then
            Application.Exit()
        End If
    End Sub
    Sub IngresarSistema_con_usuario_remoto()
        'Ingresamos al sistema
        Try
            Dim msm As String = ""
            Dim obj As New CoUsuarios
            obj.Usuarioremoto = System.Security.Principal.WindowsIdentity.GetCurrent().Name
            msm = cn_user.Cn_Login_Usuario_Remoto(obj)
            If obj.Coderror = 0 Then
                Me.Hide()
                FI_DniUsuario = obj.Dni
                FI_Usuario = obj.Nombre
                Dim f As New FrmTipoConexionv2()
                f.ShowDialog()
                Application.ExitThread()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblversion.Text = "Versión Actual :" & VersionSistema
        IngresarSistema_con_usuario_remoto()
    End Sub

End Class