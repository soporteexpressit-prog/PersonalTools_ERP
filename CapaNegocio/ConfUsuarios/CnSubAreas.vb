Imports CapaDatos
Imports CapaObjetos
Public Class CnSubAreas
    Private cls_subareas As New CdSubAreas
    Public Function Cn_Mantenimiento(ByRef obj As CoSubAreas) As String
        Return cls_subareas.Cd_Mantenimiento("pa_mant_subareas", obj)
    End Function
    Public Function Cn_v1_MantenimientoComunidades(ByRef obj As CoSubAreas) As String
        Return cls_subareas.Cd_v1_MantenimientoComunidades("pa_v1_mant_comunidades", obj)
    End Function
    Public Function Cn_v1_MantenimientoTipoCambio(ByRef obj As CoSubAreas) As String
        Return cls_subareas.Cd_v1_MantenimientoTipoCAmbio("[pa_v1_mant_tipo_cambio]", obj)
    End Function
    Public Function Cn_v1_MantenimientoAsignacionAreasPpto(ByRef obj As CoSubAreas) As String
        Return cls_subareas.Cd_v1_MantenimientoAsignacionAreasPpto("[v1_pa_mant_asignacion_area_ppto]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoSubAreas) As DataTable
        Return cls_subareas.Cd_Listar("pa_cons_subareas", obj)
    End Function
    Public Function Cn_v1_ConsultarComunidades(obj As CoSubAreas) As DataTable
        Return cls_subareas.Cd_v1_ListarComunidades("v1_pa_cons_comunidad", obj)
    End Function
    Public Function Cn_v1_ConsultarTiposCambio() As DataTable
        Return cls_subareas.Cd_v1_ListarTipoCambio("[pa_v1_cons_tipo_cambio]")
    End Function
    Public Function Cn_v1_ConsultarPptos(obj As CoSubAreas) As DataTable
        Return cls_subareas.Cd_v1_ListarPptos("v1_pa_cons_ppto", obj)
    End Function
    Public Function Cn_v1_ConsultarAsignacionAreasPpto(obj As CoSubAreas) As DataTable
        Return cls_subareas.Cd_ListarAsignacionAreasPpto("pa_v1_cons_asignaciones_areas_ppto", obj)
    End Function
End Class
