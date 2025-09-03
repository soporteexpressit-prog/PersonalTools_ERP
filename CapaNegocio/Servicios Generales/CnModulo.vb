Imports CapaDatos
Imports CapaObjetos
Public Class CnModulo
    Private cls_modulo As New CdModulo
    Public Function Cn_Mantenimiento(ByRef obj As CoModulo) As String
        Return cls_modulo.Cd_Mantenimiento("pa_mant_modulos", obj)
    End Function
    Public Function Cn_MantenimientoAlcance2(ByRef obj As CoModulo) As String
        Return cls_modulo.Cd_MantenimientoAlcance2("v1_pa_mant_alcance2", obj)
    End Function
    Public Function Cn_Consultar(obj As CoModulo) As DataTable
        Return cls_modulo.Cd_Listar("pa_cons_modulo", obj)
    End Function
    Public Function Cn_ConsultarAlcance2(obj As CoModulo) As DataTable
        Return cls_modulo.Cd_ListarAlcance2("v1_pa_cons_alcance2", obj)
    End Function
End Class
