Imports System.Data
Imports System.Windows.Forms
Imports CapaDatos
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmTipoConexionv2
    Sub cambiar_tipo_conexion()
        Dim valor As String = ""
        'If (cbxtipo.SelectedIndex = 0) Then
        '    valor = ""
        'Else
        valor = "test2"
        'End If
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
        FI_RucEmpresa = cbxempresa.Value
        FI_Empresa = cbxempresa.Text
        Me.Visible = False
        Dim f As New FrmMenuPrincipalv4()
        f.ShowDialog()
        Application.ExitThread()
    End Sub
    Sub ConsultarEmpresas()
        Dim obj As New CoModelo
        Dim cn_modelo As New CnModelos
        obj.Dniuser = FI_DniUsuario

        Dim tb As New DataTable
        tb = cn_modelo.Cn_v1Consultar_AsignacionEmpresas(obj)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Ruc"
        With cbxempresa
            .DataSource = tb
            .DisplayMember = tb.Columns(2).ColumnName
            .ValueMember = tb.Columns(1).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(1)
            End If
        End With
    End Sub
    Private Sub FrmTipoConexion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConsultarEmpresas()
    End Sub
End Class