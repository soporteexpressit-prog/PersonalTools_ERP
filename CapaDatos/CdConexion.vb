Imports System.Data.SqlClient

Public Class CdConexion
    'Cadena de Conexion a la Base de Datos'

    Public con As New SqlConnection(String.Format("Data Source=VMI1787055;Initial Catalog=BDPERSONALTOOLS;User ID=irvin;Password=Joeldev23%", Variable_Conf.v_tipoconexion.ToString))
    'Public con As New SqlConnection(String.Format("Data Source=192.168.0.100;Initial Catalog=BDPERSONALTOOLS;User ID=irvin;Password=Joeldev23%", Variable_Conf.v_tipoconexion.ToString))
    'Public con As New SqlConnection(String.Format("Data Source=190.117.241.24,1434;Initial Catalog=BDPERSONALTOOLS;User ID=irvin;Password=Joeldev23%", Variable_Conf.v_tipoconexion.ToString))

    'Public con As New SqlConnection(String.Format("Data Source=PE-LTP-IRVINRAM;Initial Catalog=BDPERSONALTOOLS;User ID=irvin;Password=Joeldev23%", Variable_Conf.v_tipoconexion.ToString))
    'Public con As New SqlConnection(String.Format($"Data Source=PE-LTP-IRVINRAM;Initial Catalog=BDPERSONALTOOLS;Integrated Security=True", Variable_Conf.v_tipoconexion.ToString))
    'Public con As New SqlConnection("Data Source=LAPTOP-T2V8OC9C;Initial Catalog=BDAPPOPERATIONS;User ID=joel;Password=joel")

    Function variable() As String
        Dim v As String = Variable_Conf.v_tipoconexion
        ' Dim v As String = ConfigurationManager.AppSettings.Get("tipo_conexion")
        'Dim xmlDoc As XmlDocument = New XmlDocument()
        'xmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)

        'For Each elemnt As XmlElement In xmlDoc.DocumentElement
        '    If elemnt.Name.Equals("appSettings") Then
        '        For Each node As XmlNode In elemnt.ChildNodes
        '            v = node.Attributes(1).Value
        '        Next
        '    End If
        'Next
        Return v
    End Function
    Public Function Abrir()
        If con.State = 0 Then
            con.Open()
        End If
        Return con
    End Function
    Public Function Salir() As Boolean
        If con.State = 1 Then
            con.Close()
        End If
        Return Salir
    End Function

End Class
