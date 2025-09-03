Imports CapaDatos
Imports CapaObjetos
Public Class CnTipoIncidencia
    Private cls_ti As New CdTipoIncidencia
    Public Function Cn_Mantenimiento(ByRef obj As CoTipoIncidencia) As String
        Return cls_ti.Cd_Mantenimiento("pa_mant_tiposincidencias", obj)
    End Function
    Public Function Cn_Consultar(obj As CoTipoIncidencia) As DataTable
        Return cls_ti.Cd_Listar("pa_cons_tipo_incidente", obj)
    End Function
End Class
