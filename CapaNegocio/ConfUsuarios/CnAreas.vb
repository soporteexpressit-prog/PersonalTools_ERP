Imports CapaDatos
Imports CapaObjetos

Public Class CnAreas
    Private cls_areas As New CdAreas
    Public Function Cn_Mantenimiento(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_Mantenimiento("pa_mant_areas", obj)
    End Function
    Public Function Cn_v1_MantenimientoDistrito(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_v1_MantenimientoDistrito("v1_pa_mant_distritos", obj)
    End Function
    Public Function Cn_v1_MantenimientoSedes(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_v1_Mantenimiento("v1_pa_mant_sedes", obj)
    End Function
    Public Function Cn_v1_MantenimientoAlmacen(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_v1_Mantenimiento("[v1_pa_mant_almacenes]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoAreas) As DataTable
        Return cls_areas.Cd_Listar("pa_cons_areas", obj)
    End Function
    Public Function Cn_v1_ConsultarDistritos(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ListarDistritos("pa_v1_cons_distritos", obj)
    End Function
    Public Function Cn_v1_ConsultarMonedas(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ListarDistritos("[pa_v1_cons_moneda]", obj)
    End Function
    Public Function Cn_v1_ConsultarSedes(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ConsultarSedes("v1_pa_cons_sedes", obj)
    End Function
    Public Function Cn_v1_ConsultarTipoCambio() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("[v1_pa_cons_tipo_cambio]")
    End Function
    Public Function Cn_v1_ConsultarMoneda() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("[v1_pa_cons_moneda]")
    End Function
    Public Function Cn_v1_ConsultarFormaPago() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("[v1_pa_cons_forma_pago]")
    End Function
    Public Function Cn_v1_ConsultarBancosxMoneda(codmoneda As Integer) As DataTable
        Return cls_areas.Cd_v1_ConsultarBancosxMoneda("[v1_pa_cons_bancos_x_moneda]", codmoneda)
    End Function
    Public Function Cn_v1_ConsultarAlmacenes(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ConsultarSedes("[v1_pa_cons_almacenes]", obj)
    End Function

    Public Function Cn_v1_ObtenerCodigoInterno(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ConsultarCodigoInternoDocumento("v1_pa_cons_codigointerno_documento", obj)
    End Function
    Public Function Cn_v1_ConsultarTiposDocumentos() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("v1_pa_cons_tiposdocumentos")
    End Function
    Public Function Cn_v1_ConsultarSaldoCaja(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ConsultarSaldoCaja("[v1_pa_cons_obtener_saldo_caja]", obj)
    End Function
    Public Function Cn_v1_ConsultarTiposDoc() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("[v1_pa_cons_tiposdoc]")
    End Function
    Public Function Cn_v1_ConsultarCuentaContable(obj As CoAreas) As DataTable
        Return cls_areas.Cd_v1_ConsultarCuentasContablesxCodigo("[v1_pa_cons_cta_contable]", obj)
    End Function
    Public Function Cn_ConsultarCampañasNav(obj As CoAreas) As DataTable
        Return cls_areas.Cd_ListarCampañasxRuc("[v1_pa_cons_campañas_nav_activas]", obj)
    End Function
    Public Function Cn_ConsultarTiposExamenes() As DataTable
        Return cls_areas.Cd_v1_ConsultarDataTable("pa_cons_tipos_examenes_medicos")
    End Function
    Public Function Cn_v1_MantenimientPptoxarea(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_v1_MantenimientPptoxarea("pa_v1_mant_ppto_x_areas", obj)
    End Function
    Public Function Cn_MantenimientoInventarioCorporativo(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_MantenimientInventarioCorporativo("[v1_pa_generar_inventario_corporativo]", obj)
    End Function
    Public Function Cn_UpdateInventarioCorporativo(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_UpdateInventarioCorporativo("[v1_pa_update_inventario_corporativo]", obj)
    End Function
    Public Function Cn_MantenimientAguasResiduales(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_MantenimientAguasResiduales("v1_pa_mant_aguas_residuales", obj)
    End Function
    Public Function Cn_MantenimientoAprobaciones(ByRef obj As CoDocumentos) As String
        Return cls_areas.Cd_MantenimientAprobacion("[v1_pa_mant_aprobacion]", obj)
    End Function
    Public Function Cn_MantenimientoDocumentos(ByRef obj As CoDocumentos) As String
        Return cls_areas.Cd_MantenimientDocumentos("[v1_pa_mant_documentos]", obj)
    End Function
    Public Function Cn_Obtener_ultima_fecha_52_semanas(fecha As Date) As Date
        Return cls_areas.Cd_Obtener_ultima_fecha_52_semanas("obtener_ultima_fecha_52_semanas", fecha)
    End Function
    Public Function Cn_v1_ConsultarAprobacionPendiente(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_v1_ConsultarAprobacianesPendientes("pa_v1_consultaraprobacionpendiente", obj)
    End Function
    Public Function Cn_MtoProyeccionKilos(ByRef obj As CoAreas) As String
        Return cls_areas.Cd_MtoProyeccionKilos("[v1_pa_mant_proyeccionkilos_x_cultivo]", obj)
    End Function
    Public Function Cn_ObtenerSaldoCajaAnterior(ByRef obj As CoAreas) As Decimal
        Return cls_areas.Cd_ObtenerSaldoCajaAnterior("[v1_pa_cons_obtener_saldo_caja_anterior]", obj)
    End Function
End Class
