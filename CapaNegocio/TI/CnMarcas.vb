Imports CapaDatos
Imports CapaObjetos
Public Class CnMarcas
    Private cls_marca As New CdMarcas
    Public Function Cn_Mantenimiento(ByRef obj As CoMarcas) As String
        Return cls_marca.Cd_Mantenimiento("pa_mant_marcas", obj)
    End Function
    Public Function Cn_Consultar(obj As CoMarcas) As DataTable
        Return cls_marca.Cd_Listar("pa_cons_marca", obj)
    End Function
End Class
