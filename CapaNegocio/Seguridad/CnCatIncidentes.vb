Imports CapaDatos
Imports CapaObjetos
Public Class CnCatIncidentes
    Private cls_ci As New CdCatIncidentes
    Public Function Cn_Mantenimiento(ByRef obj As CoCategoriaTiposIncidentes) As String
        Return cls_ci.Cd_Mantenimiento("pa_mant_cat_incidentes", obj)
    End Function
    Public Function Cn_MantenimientoUnidadesV1(ByRef obj As CoCategoriaTiposIncidentes) As String
        Return cls_ci.Cd_MantenimientoUnidades("v1_pa_mant_unidades", obj)
    End Function
    Public Function Cn_MantenimientoConceptoHCV1(ByRef obj As CoCategoriaTiposIncidentes) As String
        Return cls_ci.Cd_Mantenimiento("[v1_pa_mant_conceptos_hc]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoCategoriaTiposIncidentes) As DataTable
        Return cls_ci.Cd_Listar("pa_cons_cat_incidentes", obj)
    End Function
    Public Function Cn_ConsultarUnidadesV1() As DataTable
        Return cls_ci.Cd_ListarDatatable("[v1_pa_lista_unidades]")
    End Function
    Public Function Cn_ConsultarConceptosHCV1() As DataTable
        Return cls_ci.Cd_ListarDatatable("[v1_pa_lista_conceptoshc]")
    End Function
End Class
