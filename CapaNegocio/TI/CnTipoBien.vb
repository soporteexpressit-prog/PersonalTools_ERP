Imports CapaDatos
Imports CapaObjetos
Public Class CnTipoBien
    Private cls_tp As New CdTipoBien
    Public Function Cn_Mantenimiento(ByRef obj As CoTipoBien) As String
        Return cls_tp.Cd_Mantenimiento("pa_mant_tipobien", obj)
    End Function
    Public Function Cn_MantenimientoConceptosOS(ByRef obj As CoTipoBien) As String
        Return cls_tp.Cd_MantenimientoConceptosOS("[v1_pa_mant_conceptos_os]", obj)
    End Function
    Public Function Cn_MantenimientoProyectosOS(ByRef obj As CoTipoBien) As String
        Return cls_tp.Cd_MantenimientoConceptosOS("[v1_pa_mant_proyectos_os]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoTipoBien) As DataTable
        Return cls_tp.Cd_Listar("pa_cons_tipobien", obj)
    End Function
    Public Function Cn_v1_ListarEmpresasSucursales() As DataTable
        Return cls_tp.Cd_v1_ListarEmpresasSucursales("v1_pa_lista_empresas_sucursales")
    End Function
    Public Function Cn_ConsultarCholocalxVariedad(obj As CoTipoBien) As DataTable
        Return cls_tp.Cd_Listar("pa_cons_cholocal_x_variedad", obj)
    End Function
End Class
