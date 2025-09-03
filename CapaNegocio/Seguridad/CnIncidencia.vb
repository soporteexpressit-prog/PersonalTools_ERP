Imports CapaDatos
Imports CapaObjetos

Public Class CnIncidencia
    Private cls_i As New CdIncidencia
    Public Function Cn_Mantenimiento(ByRef obj As CoIncidencia) As String
        Return cls_i.Cd_Mantenimiento("pa_mant_incidente", obj)
    End Function
    Public Function Cn_Anular(ByRef obj As CoIncidencia) As String
        Return cls_i.Cd_Anular("pa_anular_incidente", obj)
    End Function
    Public Function Cn_Consultar(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar("pa_cons_incidencia", obj)
    End Function
    Public Function Cn_ConsultarConsumoEnergia(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar_ConsumoEnergia("pa_cons_consumo_energia", obj)
    End Function
    Public Function Cn_ConsultarControlDream(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar_ControlDream("pa_cons_control_dream", obj)
    End Function
    Public Function Cn_ConsultarLotesProductos() As DataSet
        Return cls_i.Cd_Listar_DataSet("[pa_cons_control_lotes]")
    End Function
    Public Function Cn_ConsultarQRCosecha() As DataSet
        Return cls_i.Cd_Listar_DataSet("[v1_pa_cons_controlqr_cosecha]")
    End Function
    Public Function Cn_ConsultarMovimientoLotesProductos(codlote As Integer) As DataTable
        Return cls_i.Cd_Listar_Control_Movimiento_Lotes_Productos("[pa_cons_movimiento_lote]", codlote)
    End Function
    Public Function Cn_Consultar_Reporte_MovimientoLotes(fecha As Date, tipo As String, nrodoc As String, ubicacion As String) As DataTable
        Return cls_i.Cd_Listar_Reporte_Control_Movimiento_Lotes("[pa_cons_reporte_movimiento_lote]", fecha, tipo, nrodoc, ubicacion)
    End Function
    Public Function Cn_Cons_SinRotacion_ConsumovsProgramado() As DataTable
        Return cls_i.Cd_Listar_DataTable("[pa_cons_sin_rotacion_consumo_vs_programado]")
    End Function
    Public Function Cn_Cons_SobrantesPacking_AvanceConsumo() As DataTable
        Return cls_i.Cd_Listar_DataTable("[pa_cons_sobrantes_packing_avance_consumo]")
    End Function
    Public Function Cn_ConsultarConsumoCombustible(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar_Datatable_con_filtros("[pa_cons_consumo_combustible]", obj)
    End Function
    Public Function Cn_ConsultarConsumofertilizantes_agroquimicos(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar_Datatable_con_filtros("[pa_cons_consumo_fertilizantes_agroquimicos]", obj)
    End Function
    Public Function Cn_Consultar_x_codigo(obj As CoIncidencia) As DataTable
        Return cls_i.Cd_Listar_x_codigo("pa_cons_inidente_x_codigo", obj)
    End Function
    Public Function Cn_GuardarAjusteLote(tipo As String, codprod As String, codlote As Integer, cant As Decimal, undmedida As String, ubicacion As String, categoria As String, dni As String) As String
        Return cls_i.Cd_Guardar_Ajuste_Lote("[pa_regularizar_kardex_lotes]", tipo, codprod, codlote, cant, undmedida, ubicacion, dni, categoria)
    End Function
    Public Function Cn_GuardarNuevaFechaLote(codlote As Integer, fecha As Date) As String
        Return cls_i.Cd_Guardar_Fecha_Lote("[pa_guardar_nueva_fecha_lote]", codlote, fecha)
    End Function
    Public Function Cn_Guardar_QRCosecha(campaña As String, cultivo As String, dni As String, codigo As Integer, cantidad As Integer) As String
        Return cls_i.Cd_Guardar_QRCosecha("[v1_pa_guardar_qrcosecha]", campaña, cultivo, dni, codigo, cantidad)
    End Function
End Class
