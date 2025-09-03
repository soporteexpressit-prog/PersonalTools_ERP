Imports CapaDatos
Imports CapaObjetos

Public Class CnMovInventario
    Private cls_data As New CdMovInventario
    Public Function Cn_Registrar(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_Registrar("[v1_pa_reg_mov_inventario]", obj)
    End Function
    Public Function Cn_RegistrarMovimientoCta(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_RegistrarMovimientoCta("[v1_pa_reg_movimiento_cta]", obj)
    End Function
    Public Function Cn_RegistrarAbonoCaja(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_RegistrarAbonoCaja("[v1_pa_reg_abono]", obj)
    End Function
    Public Function Cn_RegistrarCerrarCaja(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_RegistrarCerrarCaja("[v1_pa_reg_cierre_cajas]", obj)
    End Function
    Public Function Cn_AprobacionTransferencia(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_MantTransferencia("[v1_pa_aprobar_transferencia]", obj)
    End Function
    Public Function Cn_ConsultarInventario(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_Consultar("[v1_pa_cons_movimientos_inventario]", obj)
    End Function
    Public Function Cn_ConsultarCaja(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarCaja("[v1_pa_cons_cajas]", obj)
    End Function
    Public Function Cn_ConsultarCajaPendientes() As DataSet
        Return cls_data.Cd_ConsultarCajaPendientes("[v1_pa_cons_cajas_pendientes]")
    End Function
    Public Function Cn_ReporteCaja(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarCaja("[v1_pa_cons_reporte_abonos]", obj)
    End Function
    Public Function Cn_ConsultarOrdenesServicios(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarOrdenesServicios("[v1_pa_cons_ordenes_servicios]", obj)
    End Function
    Public Function Cn_ConsultarOrdenesServiciosparaAnexar(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarOrdenesServicios("[v1_pa_cons_ordenes_servicios_anexar_gasto]", obj)
    End Function
    Public Function Cn_ConsultarCtasxCobrar(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarOrdenesServicios("[v1_pa_cons_ctas_x_cobrar]", obj)
    End Function
    Public Function Cn_ConsultarCtasxPagar(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarOrdenesServicios("[v1_pa_cons_ctas_x_pagar]", obj)
    End Function
    Public Function Cn_ConsultarCtasAnexadasxCodigo(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarCtasAnexadasxCodigo("[v1_pa_cons_ctas_anexadas_x_codigo]", obj)
    End Function
    Public Function Cn_ConsultarAbonos(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarAbonos("[v1_pa_cons_abonos]", obj)
    End Function
    Public Function Cn_ConsultarOrdenesMovimientoCtaxCodigo(obj As CoMovInventario) As DataSet
        Return cls_data.Cd_ConsultarMovimientoCtaxCodigo("[v1_pa_cons_movimientocta_x_codigo]", obj)
    End Function
    Public Function Cn_AperturaCaja(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_AperturaCaja("v1_proc_aperturar_caja", obj)
    End Function
    Public Function Cn_AnexarOrdenServicioyGasto(ByRef obj As CoMovInventario) As String
        Return cls_data.Cd_AnexarGastoOrdenesServicio("[v1_pa_anexar_gasto_a_ordenservicio]", obj)
    End Function
End Class
