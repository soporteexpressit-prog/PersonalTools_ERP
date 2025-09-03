Imports CapaDatos
Imports CapaObjetos
Public Class CnCategorias
    Private cls_cat As New CdCategorias
    Public Function Cn_Mantenimiento(ByRef obj As CoCategorias) As String
        Return cls_cat.Cd_Mantenimiento("pa_mant_categoria", obj)
    End Function
    Public Function Cn_MantenimientoUnidadMedida(ByRef obj As CoCategorias) As String
        Return cls_cat.Cd_MantenimientoUnidadMedida("[v1_pa_mant_unidad_medida]", obj)
    End Function
    Public Function Cn_ConsultarTablaMaestraMovInventario(rucempresa As String) As DataSet
        Return cls_cat.Cd_ListarTablasMaestraMovInventario("[pa_v1_cons_tablas_mov_inventario]", rucempresa)
    End Function
    Public Function Cn_ListarTablasMaestraMovCta(rucempresa As String, tipo As String) As DataSet
        Return cls_cat.Cd_ListarTablasMaestraMovCta("[pa_v1_cons_tablas_reg_orden_servicio]", rucempresa, tipo)
    End Function
    Public Function Cn_Consultar(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("pa_cons_categoria", obj)
    End Function
    Public Function Cn_ConsultarPresentacion(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("[v1_pa_cons_unidad_medida]", obj)
    End Function
    Public Function Cn_ConsultarUbicacion(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("pa_cons_ubicacion", obj)
    End Function
    Public Function Cn_ConsultarSuministro(codfundo As Integer) As DataTable
        Return cls_cat.Cd_Listar_Suministro("pa_cons_sumnistro", codfundo)
    End Function
    Public Function Cn_ConsultarCampaña(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("pa_cons_campaña", obj)
    End Function
    Public Function Cn_ConsultarCondicion(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("pa_cons_condiciones", obj)
    End Function
    Public Function Cn_ConsultarGrupoCredc(obj As CoCategorias) As DataTable
        Return cls_cat.Cd_Listar_Datatable("pa_cons_grupocredc", obj)
    End Function
End Class
