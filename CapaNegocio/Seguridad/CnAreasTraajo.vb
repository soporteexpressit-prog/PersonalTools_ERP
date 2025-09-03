Imports CapaDatos
Imports CapaObjetos
Public Class CnAreasTraajo
    Private cls_at As New CdAreasTrabajo
    Public Function Cn_Mantenimiento(ByRef obj As CoAreaTrabajo) As String
        Return cls_at.Cd_Mantenimiento("pa_mant_area_trabajo", obj)
    End Function
    Public Function Cn_MantenimientoReferenciaV1(ByRef obj As CoAreaTrabajo) As String
        Return cls_at.Cd_MantenimientoReferencia("v1_pa_mant_referencias", obj)
    End Function
    Public Function Cn_MantenimientoLimitacionesV1(ByRef obj As CoAreaTrabajo) As String
        Return cls_at.Cd_MantenimientoLimitacion("[v1_pa_mant_limitacion]", obj)
    End Function
    Public Function Cn_ConsultarReferencias() As DataTable
        Return cls_at.Cd_ConsultarReferencias("v1_pa_cons_referencias")
    End Function
    Public Function Cn_Consultar(obj As CoAreaTrabajo) As DataTable
        Return cls_at.Cd_Listar("pa_cons_areas_trabajo", obj)
    End Function
    Public Function Cn_ConsultarLimitacionesV1(obj As CoAreaTrabajo) As DataTable
        Return cls_at.Cd_ListarLimitaciones("v1_pa_cons_limitaciones", obj)
    End Function
End Class
