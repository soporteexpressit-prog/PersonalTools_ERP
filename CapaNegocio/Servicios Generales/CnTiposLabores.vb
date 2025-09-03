Imports CapaDatos
Imports CapaObjetos
Public Class CnTiposLabores
    Private cls_tl As New CdTiposLabores
    Public Function Cn_Mantenimiento(ByRef obj As CoTiposLabores) As String
        Return cls_tl.Cd_Mantenimiento("pa_mant_tipos_labores", obj)
    End Function

    Public Function Cn_ConsultarUbicacionSsGg(obj As CoTiposLabores) As DataTable
        Return cls_tl.Cd_ListarDataTable("pa_cons_ubicacion_ssgg", obj)
    End Function
End Class
