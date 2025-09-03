Imports System.Windows.Forms
Imports CapaDatos

Public Class FrmTipoConexion
    Sub cambiar_tipo_conexion()
        Dim valor As String = ""
        If (cbxtipo.SelectedIndex = 0) Then
            valor = ""
        Else
            valor = "test"
        End If
        Variable_Conf.v_tipoconexion = valor
        'Dim xmlDoc As XmlDocument = New XmlDocument()
        'xmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)

        'For Each elemnt As XmlElement In xmlDoc.DocumentElement
        '    If elemnt.Name.Equals("appSettings") Then
        '        For Each node As XmlNode In elemnt.ChildNodes
        '            node.Attributes(1).Value = valor
        '        Next
        '    End If
        'Next
        'xmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
        'ConfigurationManager.RefreshSection("appSettings")
    End Sub


    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        'Preguntamos si queremos salir del sistema
        If MessageBox.Show("¿ Está Seguro de Cancelar el Ingreso ?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = MsgBoxResult.Yes Then
            Me.Hide()
            Dispose()
        End If
    End Sub

    Private Sub btnentrar_Click(sender As Object, e As EventArgs) Handles btnentrar.Click
        cambiar_tipo_conexion()
        Me.Visible = False
        Dim f As New FrmMenuPrincipalv3()
        f.ShowDialog()
        Application.ExitThread()
    End Sub

    Private Sub FrmTipoConexion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbxtipo.SelectedIndex = 0
    End Sub
End Class