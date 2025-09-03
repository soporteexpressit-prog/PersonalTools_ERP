Imports CapaDatos
Imports CapaObjetos
Public Class CnItem
    Private cls_item As New CdItem
    Public Function Cn_Mantenimiento(ByRef obj As CoItem) As String
        Return cls_item.Cd_Mantenimiento("pa_mant_item", obj)
    End Function
    Public Function Cn_MantenimientoItemInventario(ByRef obj As CoItem) As String
        Return cls_item.Cd_MantenimientoInventario("[pa_mant_item_inventario]", obj)
    End Function
    Public Function Cn_ModificacionItem(codigo As Integer, codcondicion As Integer, codfundo As Integer, codubicacion As Integer, nombreequipo As String, fechaultmovimiento As Date) As String
        Return cls_item.Cd_ModificacionItem("pa_modificacion_item", codigo, codcondicion, codfundo, codubicacion, nombreequipo, fechaultmovimiento)
    End Function
    Public Function Cn_v1_ConsultarConceptos() As DataTable
        Return cls_item.Cd_Listar_DataTable("v1_pa_cons_conceptos")
    End Function
    Public Function Cn_v1_SeguimientoAprobaciones(coddoc As Integer) As DataTable
        Return cls_item.Cd_v1_Listar_SeguimientoAprobaciones("[v1_pa_cons_seguimientoaprobaciones]", coddoc)
    End Function
    Public Function Cn_v1_ConsultarConceptos_por_Ppto(codppto As Integer) As DataTable
        Return cls_item.Cd_v1_Listar_Conceptos_x_Ppto("[v1_pa_cons_conceptos_por_ppto]", codppto)
    End Function
    Public Function Cn_Mantenimiento_Adicional(ByRef obj As CoAdicional) As String
        Return cls_item.Cd_Mantenimiento_Adicional("pa_mant_adicionales", obj)
    End Function
    Public Function Cn_Consultar(obj As CoItem) As DataTable
        Return cls_item.Cd_ListarItem("pa_cons_item", obj)
    End Function
    Public Function Cn_ConsultarProductos(obj As CoItem) As DataSet
        Return cls_item.Cd_Listar("[v1_pa_cons_productos]", obj)
    End Function
    Public Function Cn_ConsultarKardex(obj As CoItem) As DataSet
        Return cls_item.Cd_ConsultarKardexProducto("[v1_pa_cons_kardex_mov_productos]", obj)
    End Function
    Public Function Cn_ConsultarProductosStock(obj As CoItem) As DataTable
        Return cls_item.Cd_ListarProductoStock("[v1_pa_cons_productos_stock]", obj)
    End Function
    Public Function Cn_ConsultarConveptosOrdenesServicios(obj As CoItem) As DataTable
        Return cls_item.Cd_ListarConceptosOrdenServicios("[v1_pa_cons_conceptos_orden_servicios]", obj)
    End Function
    Public Function Cn_ConsultarProyectosOrdenesServicios(obj As CoItem) As DataTable
        Return cls_item.Cd_ListarConceptosOrdenServicios("[v1_pa_cons_proyectos_orden_servicios]", obj)
    End Function
    Public Function Cn_ObtenerPresentacionProductos(obj As CoItem) As DataTable
        Return cls_item.Cd_ObtenerPresentacionProducto("[v1_pa_cons_presentacion_producto]", obj)
    End Function
    Public Function Cn_ConsultarControlIS(obj As CoItem) As DataTable
        Return cls_item.Cd_Listar_ControlIS("pa_cons_controlis_datacenter", obj)
    End Function
    Public Function Cn_Consultar_x_codigo(obj As CoItem) As DataTable
        Return cls_item.Cd_Listar_x_codigo("pa_cons_item_x_codigo", obj)
    End Function
    Public Function Cn_v1_Consultar_Queja_x_codigo(obj As CoItem) As DataSet
        Return cls_item.Cd_v1_Listar_DataSet("v1_pa_cons_queja_x_codigo", obj)
    End Function
    Public Function Cn_v1_Consultar_Documento_x_codigo(obj As CoItem) As DataSet
        Return cls_item.Cd_v1_Listar_DataSet("[v1_pa_cons_documento_x_codigo]", obj)
    End Function
    Public Function Cn_v1_Consultar_EjecucionPpto_x_codigo(obj As CoItem) As DataSet
        Return cls_item.Cd_v1_Listar_DataSet("[v1_pa_cons_ejecutado_ppto_x_codigo]", obj)
    End Function
    Public Function Cn_v1_Consultar_UserAprobaciones_x_codigo(obj As CoItem) As DataSet
        Return cls_item.Cd_v1_Listar_DataSet("[v1_pa_cons_useraprobacion_x_codigo]", obj)
    End Function
    Public Function Cn_ObtenerUltimoCodigoItem(obj As CoItem) As String
        Return cls_item.Cd_ObtenerUltimoCodigoItem("pa_obtener_ultmcodigo_item", obj)
    End Function
    Public Function Cn_Consultar_x_codigo_otrosdatos(obj As CoOtrosDatos) As DataTable
        Return cls_item.Cd_Listar_otros_datos_x_codigo("pa_cons_otros_datos", obj)
    End Function
    Public Function Cn_Mantenimiento_OtrosDatos(ByRef obj As CoOtrosDatos) As String
        Return cls_item.Cd_Mantenimiento_OtrosDatos("pa_mant_otros_datos", obj)
    End Function
    Public Function Cn_Mantenimiento_Trazabilidad(ByRef obj As CoItem) As String
        Return cls_item.Cd_Mantenimiento_Trazabilidad("pa_mant_trazabilidad", obj)
    End Function
    Public Function Cn_Ver_Trazabilidad(obj As CoItem) As DataSet
        Return cls_item.Cd_Ver_Dataset_x_codigo("pa_ver_trazabilidad", obj)
    End Function
    Public Function Cn_ReporteAsignacion(obj As CoItem) As DataSet
        Return cls_item.Cd_Ver_Dataset_x_codigo("pa_reporte_asignacion", obj)
    End Function
    Public Function Cn_ConsultarAdicionales(obj As CoItem) As DataSet
        Return cls_item.Cd_Ver_Dataset_x_codigo("pa_cons_adicionales", obj)
    End Function
    Public Function Cn_ConsultarItemsNav() As DataTable
        Return cls_item.Cd_Listar_DataTable("[pa_cons_items_nav_para_ppto]")
    End Function
    Public Function Cn_ConsultarMaestroExamenes() As DataTable
        Return cls_item.Cd_Listar_DataTable("pa_cons_maestro_exam_medicos")
    End Function
    Public Function Cn_ConsultarItemsInventario() As DataTable
        Return cls_item.Cd_Listar_DataTable("pa_cons_items_inventario")
    End Function
    Public Function Cn_ConsultarProveedoresNav(obj As CoItem) As DataTable
        Return cls_item.Cd_Listar_proveedores_nav("[pa_cons_proveedores_nav]", obj)
    End Function
End Class
