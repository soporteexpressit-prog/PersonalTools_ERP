Imports CapaNegocio
Imports CapaObjetos

Public Class FrmNuevaCampañaPlataforma

    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        obj.Descripcion = txtcampaña.Text
        Dim MensajeBgWk As String = la.Cn_NuevaCampañaPlataforma(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            VP_NewRegist = True
            msj_ok(MensajeBgWk)
            Close()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private _dni_rp As String = ""

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If MsgBox("¿ Desea Guardar ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then

                If (txtcampaña.Text.Length = 0) Then
                    msj_advert("Descripción Incorrecta")
                    Return
                Else
                    Guardar()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

End Class