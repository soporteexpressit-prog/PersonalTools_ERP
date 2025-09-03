Imports CapaDatos
Imports CapaObjetos
Public Class CnFundos
    Private cls_fundos As New CdFundos
    Public Function Cn_Mantenimiento(ByRef obj As CoFundos) As String
        Return cls_fundos.Cd_Mantenimiento("pa_mant_fundos", obj)
    End Function

    Public Function Cn_MantenimientoAlcance1(ByRef obj As CoFundos) As String
        Return cls_fundos.Cd_MantenimientoAlcance1("v1_pa_mant_alcance1", obj)
    End Function
    Public Function Cn_Consultar(obj As CoFundos) As DataTable
        Return cls_fundos.Cd_Listar("pa_cons_fundos", obj)
    End Function
    Public Function Cn_ConsultarSeriesDocumentos(obj As CoFundos) As DataTable
        Return cls_fundos.Cd_Listar("[v1_pa_cons_series_documentos]", obj)
    End Function
    Public Function Cn_ConsultarAlcance1(obj As CoFundos) As DataTable
        Return cls_fundos.Cd_Listar("v1_pa_cons_alcance1", obj)
    End Function
    Public Function Cn_ListarUnidadesV1() As DataTable
        Return cls_fundos.Cd_ListarDatatable("v1_pa_lista_unidades")
    End Function
    Public Function Cn_ListarTiposReferenciasV1() As DataTable
        Return cls_fundos.Cd_ListarDatatable("v1_pa_lista_tipos_referencias")
    End Function

    Public Function Cn_ListarEmpresasV1() As DataTable
        Return cls_fundos.Cd_ListarDatatable("[v1_pa_list_empresas]")
    End Function

    Public Function Cn_ConsultarFundos_con_suministro(obj As CoFundos) As DataTable
        Return cls_fundos.Cd_Listar("pa_cons_fundos_con_suministro", obj)
    End Function

    Public Function Cn_v1_ConsultarAreas() As DataTable
        Return cls_fundos.Cd_ListarDatatable("[v1_pa_cons_areas_ppto]")
    End Function

    Public Function Cn_ConsultarLimiteV1(ruc As String) As DataTable
        Return cls_fundos.Cd_ListarLimitesV1("[v1_pa_cons_sedes_activas]", ruc)
    End Function

    Public Function Cn_v1_ConsultarPptoxAreasxUsuario(dni As String) As DataTable
        Return cls_fundos.Cd_v1_ListarxUsuario_Datatable("pa_v1_cons_ppto_x_areas_x_usuario", dni)
    End Function
    Public Function Cn_ConsultarInventarioCorporativo(rucempresa As String) As DataTable
        Return cls_fundos.Cd_ConsultarInventarioCorporativo("v1_pa_cons_inventario_corporativo_x_usuario", rucempresa)
    End Function
    Public Function Cn_ConsultarDetInventarioCorporativo(cod As Integer) As DataTable
        Return cls_fundos.Cd_ConsultarDetInventarioCorporativo("[v1_pa_cons_det_inventario_corporativo_x_usuario]", cod)
    End Function
    Public Function Cn_ConsultarDetInventarioCorporativo_FertilizantesAgroquimicos(cod As Integer) As DataTable
        Return cls_fundos.Cd_ConsultarDetInventarioCorporativo("[pa_cons_agroquimicos_fertilizantes_inventario_corporativo_x_codigo]", cod)
    End Function
    Public Function Cn_ConsultarAguasResiduales(f1 As Date, f2 As Date, rucempresa As String) As DataTable
        Return cls_fundos.Cd_ConsultarAguasResiduales("v1_pa_cons_aguas_residuales", f1, f2, rucempresa)
    End Function
    Public Function Cn_ConsultarDocumentos(f1 As Date, f2 As Date, rucempresa As String, dni As String, ftodos As Integer) As DataTable
        Return cls_fundos.Cd_v1ConsultarDocumentos("v1_pa_cons_documentos", f1, f2, rucempresa, dni, ftodos)
    End Function
    Public Function Cn_ConsultarProyeccionPptoxAreas(codigo As Integer) As DataTable
        Return cls_fundos.Cd_ListarProyeccionPptoxArea("pa_cons_proyeccion_pptos", codigo)
    End Function
    Public Function Cn_ActualizarPpto(codigo As Integer, cant As Decimal, fecha As Date, codprogram As Integer) As String
        Return cls_fundos.Cd_ActualizarPpto("pa_update_ppto", codigo, cant, fecha, codprogram)
    End Function
    Public Function Cn_EliminarItemPpto(codigo As Integer, codprogram As Integer) As String
        Return cls_fundos.Cd_EliminarItemPpto("[pa_eliminar_item_ppto]", codigo, codprogram)
    End Function

    Public Function Cn_ReiniciarPpto(codigo As Integer) As String
        Return cls_fundos.Cd_ReiniciarCantidadesPpto("pa_reiniciar_cantidades_ppto", codigo)
    End Function
    Public Function Cn_ConsultarAreasxUsuario(obj As CoFundos, dni As String) As DataTable
        Return cls_fundos.Cd_ListarxUsuario("v1_pa_cons_areas_ppto_x_usuario", obj, dni)
    End Function
    Public Function Cn_ConsultarProyeccionKilosxCultivoxUsuario(dni As String) As DataSet
        Return cls_fundos.Cd_ListarProyeccionKilosxCultivoxUsuario_Dataset("v1_pa_cons_proyeccion_kilos_x_cultivo_x_usuario", dni)
    End Function
    Public Function Cn_ReiniciarKilosProyectados(codigo As Integer, dniusuario As String) As String
        Return cls_fundos.Cd_ReiniciarKilosProyectados("[v1_pa_reiniciar_kilos_proyeccion]", codigo, dniusuario)
    End Function

    Public Function Cn_ActualizarKilosProyectados(codigo As Integer, cant As Decimal, fecha As Date, codv As Integer) As String
        Return cls_fundos.Cd_ActualizarKilosProyectados("[v1_pa_update_kilos_proyectados]", codigo, cant, fecha, codv)
    End Function
    Public Function Cn_ConsultarProyeccionKilosPptoxAreas(codigo As Integer) As DataTable
        Return cls_fundos.Cd_ListarProyeccionKilosPptoxArea("[v1_pa_cons_proyeccion_kilos_x_cultivo]", codigo)
    End Function
    Public Function Cn_EliminarItemProyeccionKilos(codigo As Integer, codvariedad As Integer) As String
        Return cls_fundos.Cd_EliminarItemProyeccionKilos("[v1_pa_eliminar_item_proyeccion_kilos]", codigo, codvariedad)
    End Function
End Class
